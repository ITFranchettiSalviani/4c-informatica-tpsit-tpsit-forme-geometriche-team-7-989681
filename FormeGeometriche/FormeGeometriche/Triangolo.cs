using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormeGeometriche
{
    internal class Triangolo : FormeGeometriche
    {
        public Triangolo(int lato) : base()
        {
            this.lato = lato;
            this.area = CalcolaArea();
            this.perimetro = CalcolaPerimetro();
        }

        public override int CalcolaArea()
        {
            return (int)((lato * lato * Math.Sqrt(3)) / 4);
        }

        // Calcolo perimetro triangolo equilatero
        public override int CalcolaPerimetro()
        {
            return lato * 3;
        }

    }
}
