using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace State_Pract
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        List<Inscripcion> inscripciones = new List<Inscripcion>();

        List<Materia> materias = new List<Materia>() 
        {
            new Materia() { Name = "Trabajo Diploma" },
            new Materia() { Name = "Ing. Software" },
            new Materia() { Name = "Fisica 1" }
        };

        void mostrarDTGV(DataGridView dtgv, Object pO)
        {
            dtgv.DataSource = null;
            dtgv.DataSource = pO;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            mostrarDTGV(dataGridView2, materias);
        }

        private void btnNuevaInscripcion_Click(object sender, EventArgs e)
        {
            try
            {
                Inscripcion inscripcion = new Inscripcion((Materia)dataGridView2.CurrentRow.DataBoundItem);

                inscripciones.Add(inscripcion);

                mostrarDTGV(dataGridView1, inscripciones);
            }
            catch (Exception Ex)
            {

                MessageBox.Show(Ex.Message);
            }
        }

        private void btnCambiarEstado_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count <= 0)
                    throw new Exception("Debe seleccionar una inscripcion para cambiar su estado");

                var inscripcion = (Inscripcion)dataGridView1.CurrentRow.DataBoundItem;
                inscripcion.CambiarEstado();

                listBox1.Items.Clear();
                listBox1.Items.Add(inscripcion.DescribirEstado());
            }
            catch (Exception Ex)
            {

                MessageBox.Show(Ex.Message);
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if(dataGridView1.SelectedRows.Count > 0)
                {
                    Inscripcion inscripcion = (Inscripcion)dataGridView1.CurrentRow.DataBoundItem;
                    listBox1.Items.Clear();
                    listBox1.Items.Add(inscripcion.DescribirEstado());
                }
                else
                {
                    listBox1.Items.Clear();
                }
            }
            catch (Exception Ex)
            {

                MessageBox.Show(Ex.Message);
            }
        }
    }
}
