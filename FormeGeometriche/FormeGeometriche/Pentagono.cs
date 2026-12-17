using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormeGeometriche
{
    internal class Pentagono : FormeGeometriche
    {
        public Pentagono(int lato) : base(lato)
        {
        }

        public override int calcolaArea()
        {
            double area = Math.Pow(this.lato, 2) * 1.720;
            return (int) (area);
        }

        public override int calcolaPerimetro()
        {
            return this.lato * 5;
        }
    }
}
