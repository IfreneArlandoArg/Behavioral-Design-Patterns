using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace State_Pract
{
    public class EnCurso : Estado
    {
        public override void ControlarEstado(Inscripcion inscripcion)
        {
            if(inscripcion.DescribirEstado() != Describir())
                throw new Exception("El estado actual no es En Curso");
            inscripcion.CambiarEstado(new EnBedelia());
        }

        public override string Describir()
        {
            return "En Curso";
        }
    }
}