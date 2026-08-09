using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace State_Pract_1
{
    public class Finalizada : Estado
    {
        public override void ControlarEstado(Inscripcion inscripcion)
        {
            throw new Exception("No se puede cambiar de estado, la inscripción ya está finalizada.");
        }

        public override string Describir()
        {
            return "Finalizada";
        }
    }
}