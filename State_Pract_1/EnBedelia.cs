using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace State_Pract_1
{
    public class EnBedelia : Estado
    {
        public override void ControlarEstado(Inscripcion inscripcion)
        {
            if (inscripcion.DescribirEstado() != Describir())
                throw new Exception($"Estado Tiene qué ser : {Describir()} para cambiar...");
            inscripcion.ControlarEstado(new Finalizada());

        }

        public override string Describir()
        {
            return "En Bedelia";
        }
    }
}