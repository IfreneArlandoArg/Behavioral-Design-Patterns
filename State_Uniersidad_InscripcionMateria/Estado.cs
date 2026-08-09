using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace State_Uniersidad_InscripcionMateria
{
    public abstract class Estado
    {
        public abstract string Describir();

        public abstract void ControlarEstado(Inscripcion inscripcion);
        
    }
}