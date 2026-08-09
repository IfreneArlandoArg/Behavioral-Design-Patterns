using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace State_Uniersidad_InscripcionMateria
{
    public class Materia
    {
        public string Name { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }
}