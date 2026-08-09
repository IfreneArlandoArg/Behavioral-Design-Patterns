using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace State_Uniersidad_InscripcionMateria
{
    public class Inscripcion
    {
        Estado _Estado;
        public Materia Materia { get; set; }

        public Inscripcion(Materia pMateria)
        {
            _Estado = new EnCurso();
            Materia = pMateria;
        }
        public void DefinirEstado(Estado pEstado)
        {
           _Estado = pEstado;
        }

        public void CambiarEstado()
        {
            
            _Estado.ControlarEstado(this);
        }

        public string DescribirEstado()
        {
            return _Estado.Describir();
        }
    }
}