using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace State_Pract
{
    public abstract class Estado
    {
        public abstract void ControlarEstado(Inscripcion inscripcion);

        public abstract string Describir();
        
    }
}