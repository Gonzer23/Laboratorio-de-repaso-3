using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace Laboratorio_de_repaso__3
{
    public partial class Form2 : Form
    {
        List<Propiedad> propiedades = new List<Propiedad>();
        List<Propietario> propietarios = new List<Propietario>();

        string ruta = "Propiedades.txt";
        string rutaPropietarios = "Propietarios.txt";

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            
            if (File.Exists(rutaPropietarios))
            {
                using (StreamReader sr = new StreamReader(rutaPropietarios))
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

                            comboBox1.Items.Add(p.DPI);
                        }
                    }
                }
            }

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
                            Propiedad p = new Propiedad();

                            p.NumeroCasa = datos[0];
                            p.DPI_Dueno = datos[1];
                            p.CuotaMantenimiento = double.Parse(datos[2]);

                            propiedades.Add(p);
                        }
                    }
                }
            }

            ActualizarGrid();
        }



        private void ActualizarGrid()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = propiedades;
        }

        private void datosDePropietarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox1.SelectedItem == null)
                {
                    MessageBox.Show("Seleccione un propietario");
                    return;
                }

                Propiedad nueva = new Propiedad();

                nueva.NumeroCasa = textBox1.Text;
                nueva.DPI_Dueno = comboBox1.SelectedItem.ToString();
                nueva.CuotaMantenimiento = double.Parse(textBox2.Text);

                propiedades.Add(nueva);

                using (StreamWriter sw = new StreamWriter(ruta, false))
                {
                    foreach (Propiedad p in propiedades)
                    {
                        sw.WriteLine($"{p.NumeroCasa},{p.DPI_Dueno},{p.CuotaMantenimiento}");
                    }
                }

                ActualizarGrid();

                MessageBox.Show("Propiedad guardada");

                textBox1.Clear();
                textBox2.Clear();
                comboBox1.SelectedIndex = -1;
            }
            catch
            {
                MessageBox.Show("Error en los datos");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

            if (dataGridView1.CurrentRow != null)
            {
                int indice = dataGridView1.CurrentRow.Index;

                propiedades.RemoveAt(indice);

                using (StreamWriter sw = new StreamWriter(ruta, false))
                {
                    foreach (Propiedad p in propiedades)
                    {
                        sw.WriteLine($"{p.NumeroCasa},{p.DPI_Dueno},{p.CuotaMantenimiento}");
                    }
                }

                ActualizarGrid();

                MessageBox.Show("Propiedad eliminada");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ActualizarGrid();
        }
    }
}