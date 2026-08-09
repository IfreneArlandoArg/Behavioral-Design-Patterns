using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace State_Pract_1
{
    public class Inscripcion
    {
        Estado _estado;
        public Materia materia { get; set; }

        public Inscripcion(Materia pMateria)
        {
            materia = pMateria;
            _estado = new EnCurso();
        }

        public void ControlarEstado(Estado estado)
        {
            _estado = estado;
        }

        public void ControlarEstado()
        {
            _estado.ControlarEstado(this);
        }

        public string DescribirEstado()
        {
            return _estado.Describir();
        }
    }
}