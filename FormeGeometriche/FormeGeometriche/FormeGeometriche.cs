using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormeGeometriche
{
    internal abstract class FormeGeometriche
    {
        protected int lato;
        protected int perimetro;
        protected int area;

        public FormeGeometriche(int lato)
        {
            this.lato = lato;
            this.perimetro = 0;
            this.area = 0;
        }

        public abstract int calcolaPerimetro();

        public abstract int calcolaArea();

        public int getLato()
        {
            return this.lato;
        }

        public int getPerimetro()
        {
            return this.perimetro;
        }

        public int getArea()
        {
            return this.area;
        }
    }
}
