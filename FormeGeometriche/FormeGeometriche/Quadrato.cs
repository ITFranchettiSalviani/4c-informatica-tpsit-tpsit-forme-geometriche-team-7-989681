using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormeGeometriche
{
    internal class Quadrato : FormeGeometriche
    {
        public Quadrato(int lato) : base(lato)
        {
        }

        public override int calcolaArea()
        {
            return (int) (this.lato * 2);
        }

        public override int calcolaPerimetro()
        {
            return this.lato * 4;
        }
    }
}
