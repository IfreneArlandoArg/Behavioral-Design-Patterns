using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace State_Uniersidad_InscripcionMateria
{
    public class EnBedelia : Estado
    {
        public override void ControlarEstado(Inscripcion inscripcion)
        {
            inscripcion.DefinirEstado(new Finalizada());
        }

        public override string Describir()
        {
            return "En Bedelia";
        }
    }
}