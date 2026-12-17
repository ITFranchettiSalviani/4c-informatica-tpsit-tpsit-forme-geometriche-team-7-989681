using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormeGeometriche
{
    internal class Esagono : FormeGeometriche
    {
        public Esagono(int lato) : base(lato)
        {
        }

        public override int calcolaArea()
        {
            return (int) ((3 * Math.Sqrt(3) * Math.Pow(lato, 2)) / 2);
        }

        public override int calcolaPerimetro()
        {
            return this.lato * 6;
        }
    }
}
