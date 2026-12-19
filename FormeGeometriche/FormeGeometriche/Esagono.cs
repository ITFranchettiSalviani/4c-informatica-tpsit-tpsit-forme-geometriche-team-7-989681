using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormeGeometriche
{
    internal class Esagono : FormeGeometriche
    {
        //Metodo costruttore
        public Esagono(int lato) : base(lato)
        {
        }

        //Implementazione del metodo CalcolaArea() della classe FormeGeometriche da parte della classe Esagono
        public override int calcolaArea()
        {
            return (int) ((3 * Math.Sqrt(3) * Math.Pow(lato, 2)) / 2);
        }

        //Implementazione del metodo CalcolaPerimetro() della classe FormeGeometriche da parte della classe Esagono
        public override int calcolaPerimetro()
        {
            return this.lato * 6;
        }
    }
}
