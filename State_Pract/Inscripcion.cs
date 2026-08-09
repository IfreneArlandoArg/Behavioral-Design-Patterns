using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace State_Pract
{
    public class Inscripcion
    {
        public Materia materia { get; set; }
        
        Estado _estado;

        public Inscripcion(Materia pMateria)
        {
            materia = pMateria;
            _estado = new EnCurso();
        }

        public void CambiarEstado()
        {
            _estado.ControlarEstado(this);
        }

        public void CambiarEstado(Estado pEstado)
        {
            _estado = pEstado;
        }

        public string DescribirEstado()
        {
            return _estado.Describir();
        }
    }
}