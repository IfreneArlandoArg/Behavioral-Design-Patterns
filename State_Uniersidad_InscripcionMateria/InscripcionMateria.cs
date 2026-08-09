using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace State_Uniersidad_InscripcionMateria
{
    public partial class InscripcionMateria : Form
    {
        public InscripcionMateria()
        {
            InitializeComponent();
        }

        List<Materia> materias = new List<Materia>() 
        { 
           new Materia() { Name = "Trabajo Diploma" },
           new Materia() { Name = "Programacion I" },
           new Materia() { Name = "Programacion II" },
           new Materia() { Name = "Ing. Software" }
        };

        List<Inscripcion> inscripciones = new List<Inscripcion>();

        private void btnNuevaInscripcion_Click(object sender, EventArgs e)
        {
            try
            {
                if(dtgvMaterias.SelectedRows.Count == 0)
                    throw new Exception("Debe seleccionar una materia para inscribirse.");

                var inscripcion = new Inscripcion((Materia)dtgvMaterias.CurrentRow.DataBoundItem);
                inscripciones.Add(inscripcion);

                MostrarDTGV(dtgvInscripciones, inscripciones);
            }
            catch (Exception Ex)
            {

                MessageBox.Show(Ex.Message);
            }
        }

        void MostrarDTGV(DataGridView dtgv, Object obj) 
        { 
          dtgv.DataSource = null;
          dtgv.DataSource = obj;
        }

        private void InscripcionMateria_Load(object sender, EventArgs e)
        {
            MostrarDTGV(dtgvMaterias, materias);
            MostrarDTGV(dtgvInscripciones, inscripciones);

            cbEstados.Items.Add(new EnCurso());
            cbEstados.Items.Add(new EnBedelia());
            cbEstados.Items.Add(new Finalizada());
            cbEstados.SelectedIndex = 0;
        }

        private void dtgvInscripciones_SelectionChanged(object sender, EventArgs e)
        {
            if (dtgvInscripciones.SelectedRows.Count <= 0 || dtgvInscripciones.TabIndex == -1)
            {
                
                lstEstado.Items.Clear();
            }
            else
            {
                lstEstado.Items.Clear();
                var inscripcion = dtgvInscripciones.CurrentRow.DataBoundItem as Inscripcion;
                lstEstado.Items.Add($"Estado: {inscripcion.DescribirEstado()}");
            }
        }

        private void btnCambiarEstado_Click(object sender, EventArgs e)
        {
            try
            {
                if(dtgvInscripciones.SelectedRows.Count == 0)
                    throw new Exception("Debe seleccionar una inscripcion para cambiar su estado.");

                var estado = (Estado)cbEstados.SelectedItem;
                var inscripcion = dtgvInscripciones.CurrentRow.DataBoundItem as Inscripcion;
                inscripcion.CambiarEstado();

            }
            catch (Exception Ex)
            {

                MessageBox.Show(Ex.Message);
            }
        }

        private void dtgvInscripciones_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
