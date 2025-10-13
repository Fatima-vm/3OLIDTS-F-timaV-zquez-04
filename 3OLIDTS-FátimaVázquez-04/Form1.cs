using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using MySql.Data.MySqlClient;
using System.Runtime.Remoting.Channels; //Libreria de conexion a MySql-Base de datos-
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Diagnostics.Eventing.Reader;





namespace _3OLIDTS_FátimaVázquez_04
{
    public partial class Form1 : Form
    {
        string ConectionSQL = "Server=localhost;Port=3306;Database=formulario;Uid=root;Pwd=root;";

        public Form1()
        {
            InitializeComponent(); //creacion de manejadores de ventos
            tbNombre.TextChanged += validarNombre;
            tbApellidos.TextChanged += validarApellidos;
            tbEstatura.TextChanged += validarEstatura;
            tbEdad.TextChanged += validarEdad;
            tbTelefono.Leave += validarTelefono;
        }
        private void InsertarRegistro(string Nombre,string Apellidos,string Telefono,decimal Estatura,int Edad,string Genero)
        {
            using(MySqlConnection conection = new MySqlConnection(ConectionSQL))
            {
                conection.Open();
                String query = "INSERT INTO registro_usuarios(Nombre,Apellidos,Telefono,Estatura,Edad,Genero)"+
                    "VALUES(@nombre,@apellidos,@telefono,@estatura,@edad,@genero)";

                using (MySqlCommand command = new MySqlCommand(query, conection))
                {
                    command.Parameters.AddWithValue("@nombre", Nombre);
                    command.Parameters.AddWithValue("@apellidos", Apellidos);
                    command.Parameters.AddWithValue("@telefono", Telefono);
                    command.Parameters.AddWithValue("@estatura", Estatura);
                    command.Parameters.AddWithValue("@edad", Edad);
                    command.Parameters.AddWithValue("@genero", Genero);

                    command.ExecuteNonQuery();
                }
                conection.Close();
            }
            
        }
        private void validarNombre(object sender, EventArgs e)
        {
            System.Windows.Forms.TextBox textbox = (System.Windows.Forms.TextBox)sender;
             if (!EsTextoValido(textbox.Text))
                {
                MessageBox.Show("Por favor ingrese valores correctos para el nombre", "Error Nombre", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textbox.Clear();
                }
            
        }
        private bool EsTextoValido(string texto)
        {
            return Regex.IsMatch(texto, @"^[a-zA-Z\s]+$");
        }
        private void validarApellidos(object sender, EventArgs e)
        {
            System.Windows.Forms.TextBox textbox = (System.Windows.Forms.TextBox)sender;
            if(!EsTextoValido(textbox.Text))
            {
                MessageBox.Show("Por favor ingrese valores correctos para los apellidos", "Error Apellidos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textbox.Clear();
            }
        }
        private bool EstaturaValida(string valor)
        {
            decimal resultado;
            return decimal.TryParse(valor, out _);
        }

        private bool EdadValida(string valor)
        {
            int resultado;
            return int.TryParse(valor, out _);
        }
        private void validarEstatura(object sender, EventArgs e)
        {
            System.Windows.Forms.TextBox textbox = (System.Windows.Forms.TextBox)sender;
            if (!EstaturaValida(textbox.Text))
            {
                MessageBox.Show("Ingrese un valor decimal valido para la estatura", "ErrorEstatura", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
            }
        }
        private void validarEdad(object sender, EventArgs e)
        {
            System.Windows.Forms.TextBox textbox = (System.Windows.Forms.TextBox)sender;
            if(!EdadValida(textbox.Text))
            {
                MessageBox.Show("Ingrese un valor entero valido para la edad", "Error Edad", MessageBoxButtons.YesNo, MessageBoxIcon.Error);

            }
        }
        private void validarTelefono(object sender, EventArgs e)
        {
            System.Windows.Forms.TextBox textbox = (System.Windows.Forms.TextBox)sender;
            if(textbox.Text.Length == 10 && EsEnteroValido10Digitos(textbox.Text))
            {
                textbox.BackColor = Color.Green;
            }
            else
            {
                textbox.BackColor = Color.Red;
                MessageBox.Show("Ingrese un telefono de 10 digitos", "Error telefono", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
        private bool EsEnteroValido10Digitos(string valor)
        {
            
            return valor.Length == 10 == valor.All(char.IsDigit) && long.TryParse(valor, out _);
           
        }
         
        //AQUI ME QUEDEEEEEEEEEEEEEE


        private void btLimpiar_Click(object sender, EventArgs e)
        {
            tbApellidos.Clear();
            tbNombre.Clear();
            tbEstatura.Clear();
            tbTelefono.Clear();
            tbEdad.Clear();
            rbFemenino.Checked = false;
            rbMasculino.Checked = false;


        }

        private void btGuardar_Click(object sender, EventArgs e)
        {
            string apellidos = tbApellidos.Text;
            string nombre = tbNombre.Text;
            string telefono = tbTelefono.Text;
            string edad = tbEdad.Text;
            string estatura = tbEstatura.Text;
            string genero = "";

            if (rbFemenino.Checked)
            {
                genero = "Femenino";
            }
            else if (rbMasculino.Checked)
            {
                genero = "Masculino";
            }
            if (!string.IsNullOrEmpty(tbApellidos.Text) && !string.IsNullOrEmpty(tbEstatura.Text) && !string.IsNullOrEmpty(tbEdad.Text) && !string.IsNullOrEmpty(tbTelefono.Text))
            {
            
            
                string datos = $"Nombre : {nombre}\r\n " +
                    $"Apellidos : {apellidos}\r\n " +
                    $"Telefono : {telefono}\r\n" +
                    $"Estatura : {estatura}\r\n" +
                    $"Genero : {genero}\r\n";

                string ruta = "C:/Users/fatim/Downloads/3OLIDTS2025.txt";
                bool archivoExiste = File.Exists(ruta);
                using (StreamWriter writer = new StreamWriter(ruta, true))
                {
                    if (archivoExiste)
                    {

                        writer.WriteLine();
                        InsertarRegistro(nombre, apellidos, telefono, decimal.Parse(estatura), int.Parse(edad), genero);
                        MessageBox.Show("Datos ingresados correctamente a la base de datos");

                        writer.WriteLine(datos);

                    }
                    MessageBox.Show(datos, "Valores ingresados",
                       MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Ingrese valores a los textbox", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }
        private void label5_Click(object sender, EventArgs e)
        {
            // Si no vas a usar el click del label, puedes dejarlo vacío
        }

        private void rbMasculino_CheckedChanged(object sender, EventArgs e)
        {
            // Si no necesitas hacer nada al cambiar, déjalo vacío también
        }

    }
}
    

