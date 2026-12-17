using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormeGeometriche
{
    internal class Triangolo : FormeGeometriche
    {
        public Triangolo(int lato) : base(lato)
        {
        }

        public override int calcolaArea()
        {
            double altezza = Math.Sqrt(Math.Pow(this.lato, 2) - Math.Pow(this.lato / 2, 2));
            double area = (this.lato * altezza) / 2;
            return (int) (area);
        }

        public override int calcolaPerimetro()
        {
            return this.lato * 3;
        }
    }
}