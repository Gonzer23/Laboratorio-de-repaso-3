using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace Laboratorio_de_repaso__3
{
    public partial class Form1 : Form
    {
        List<Propietario> propietarios = new List<Propietario>();

        string ruta = "Propietarios.txt";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (File.Exists(ruta))
            {
                using (StreamReader sr = new StreamReader(ruta))
                {
                    while (!sr.EndOfStream)
                    {
                        string linea = sr.ReadLine();
                        string[] datos = linea.Split(',');

                        if (datos.Length == 3)
                        {
                            Propietario p = new Propietario();

                            p.DPI = datos[0];
                            p.Nombre = datos[1];
                            p.Apellido = datos[2];

                            propietarios.Add(p);
                        }
                    }
                }
            }

            ActualizarGrid();
        }

        private void ActualizarGrid()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = propietarios;
        }

        private void datosDeLaPropiedadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.ShowDialog();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                Propietario nuevo = new Propietario();

                nuevo.DPI = textBox1.Text;
                nuevo.Nombre = textBox2.Text;
                nuevo.Apellido = textBox3.Text;

                propietarios.Add(nuevo);

                using (StreamWriter sw = new StreamWriter(ruta, false))
                {
                    foreach (Propietario p in propietarios)
                    {
                        sw.WriteLine($"{p.DPI},{p.Nombre},{p.Apellido}");
                    }
                }

                ActualizarGrid();

                MessageBox.Show("Propietario guardado correctamente");

                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
            }
            catch
            {
                MessageBox.Show("Error en los datos");
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int indice = dataGridView1.CurrentRow.Index;

                propietarios.RemoveAt(indice);

                using (StreamWriter sw = new StreamWriter(ruta, false))
                {
                    foreach (Propietario p in propietarios)
                    {
                        sw.WriteLine($"{p.DPI},{p.Nombre},{p.Apellido}");
                    }
                }

                ActualizarGrid();

                MessageBox.Show("Propietario eliminado");
            }
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            ActualizarGrid();
        }

        private void vistaDeDatosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.ShowDialog();
        }
    }
}
