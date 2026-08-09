using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace State_Pract_1
{
    public abstract class Estado
    {
        public abstract void ControlarEstado(Inscripcion inscripcion);

        public abstract string Describir();
        
    }
}