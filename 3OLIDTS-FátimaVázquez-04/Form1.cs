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

namespace _3OLIDTS_FátimaVázquez_04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btLimpiar_Click(object sender, EventArgs e)
        {
            tbApellidos.Clear();
            tbNombre.Clear();
            tbEstatura.Clear();
            tbTeléfono.Clear();
            tbEdad.Clear();
            rbFemenino.Checked = false;
            rbMasculino.Checked = false;


        }

        private void btGuardar_Click(object sender, EventArgs e)
        {
            string apellidos = tbApellidos.Text;
            string nombre = tbNombre.Text;
            string teléfono = tbTeléfono.Text;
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
            string datos = $"Nombre : {nombre}\r\n " +
                $"Apellidos : {apellidos}\r\n " +
                $"Telefono : {teléfono}\r\n" +
                $"Estatura : {estatura}\r\n" +
                $"Genero : {genero}\r\n";
           
            string ruta = "C:/Users/fatim/Downloads/3OLIDTS2025.txt";
            bool archivoExiste = File.Exists(ruta);
            using (StreamWriter writer = new StreamWriter (ruta, true))
            {
                if (archivoExiste)
                {

                    writer.WriteLine();
                }
                writer.WriteLine(datos);

            }
            MessageBox.Show(datos, "Valores ingresados",
               MessageBoxButtons.OK, MessageBoxIcon.Information);


        }
                
            }
        }
    

