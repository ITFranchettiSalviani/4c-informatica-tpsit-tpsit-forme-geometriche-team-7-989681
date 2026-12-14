using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormeGeometriche
{
    internal class FormeGeometriche
    {
        private int lato;
        private int perimetro;
        private int area;

        public FormeGeometriche(int lato)
        {
            this.lato = lato;
            this.perimetro = 0;
            this.area = 0;
        }
    }
}
