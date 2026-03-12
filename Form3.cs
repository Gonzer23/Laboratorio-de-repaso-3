using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Laboratorio_de_repaso__3
{
    public partial class Form3 : Form
    {

        List<Propietario> propietarios = new List<Propietario>();
        List<Propiedad> propiedades = new List<Propiedad>();
        List<DatosMostrar> datos = new List<DatosMostrar>();

        string rutaPropietarios = "Propietarios.txt";
        string rutaPropiedades = "Propiedades.txt";

        public Form3()
        {
            InitializeComponent();
        }

        class DatosMostrar
        {
            public string Nombre { get; set; }
            public string Apellido { get; set; }
            public string NumeroCasa { get; set; }
            public double Cuota { get; set; }
        }

        private void CargarDatos()
        {
            propietarios.Clear();
            propiedades.Clear();
            datos.Clear();

            if (File.Exists(rutaPropietarios))
            {
                foreach (string linea in File.ReadAllLines(rutaPropietarios))
                {
                    string[] d = linea.Split(',');

                    Propietario p = new Propietario();
                    p.DPI = d[0];
                    p.Nombre = d[1];
                    p.Apellido = d[2];

                    propietarios.Add(p);
                }
            }

            if (File.Exists(rutaPropiedades))
            {
                foreach (string linea in File.ReadAllLines(rutaPropiedades))
                {
                    string[] d = linea.Split(',');

                    Propiedad p = new Propiedad();
                    p.NumeroCasa = d[0];
                    p.DPI_Dueno = d[1];
                    p.CuotaMantenimiento = double.Parse(d[2]);

                    propiedades.Add(p);
                }
            }

            foreach (Propiedad pr in propiedades)
            {
                Propietario dueno = propietarios.Find(x => x.DPI == pr.DPI_Dueno);

                if (dueno != null)
                {
                    DatosMostrar d = new DatosMostrar();

                    d.Nombre = dueno.Nombre;
                    d.Apellido = dueno.Apellido;
                    d.NumeroCasa = pr.NumeroCasa;
                    d.Cuota = pr.CuotaMantenimiento;

                    datos.Add(d);
                }
            }
        }
      
    


        private void datosDePropietarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.ShowDialog();
        }

        private void datosDeLaPropiedadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.ShowDialog();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            CargarDatos();

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = datos;
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            var ordenado = datos.OrderBy(x => x.Cuota).ToList();

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = ordenado;
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            var bajas = datos.OrderBy(x => x.Cuota).Take(3);
            var altas = datos.OrderByDescending(x => x.Cuota).Take(3);

            var resultado = bajas.Concat(altas).ToList();

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = resultado;
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            var mayor = datos.OrderByDescending(x => x.Cuota).First();

            MessageBox.Show(
                "Propietario: " + mayor.Nombre + " " + mayor.Apellido +
                "\nDebe pagar: Q" + mayor.Cuota
            );
        }
    }
}
