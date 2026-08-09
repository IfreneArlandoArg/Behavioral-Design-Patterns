using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace State_Uniersidad_InscripcionMateria
{
    public class EnCurso : Estado
    {
        public override void ControlarEstado(Inscripcion inscripcion)
        {
          
            inscripcion.DefinirEstado(new EnBedelia());
        }

        public override string Describir()
        {
            return "En Curso";
        }
    }
}