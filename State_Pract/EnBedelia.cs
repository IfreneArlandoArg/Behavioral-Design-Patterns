using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace State_Pract
{
    public class EnBedelia : Estado
    {
        public override void ControlarEstado(Inscripcion inscripcion)
        {
            if(inscripcion.DescribirEstado() != Describir())
                throw new Exception("El estado actual no es En Bedelia");
            inscripcion.CambiarEstado(new Finalizada());
        }

        public override string Describir()
        {
            return "En Bedelia";
        }
    }
}