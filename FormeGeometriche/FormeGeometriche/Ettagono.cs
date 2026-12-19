using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormeGeometriche
{
    internal class Ettagono : FormeGeometriche
    {
        //Metodo costruttore
        public Ettagono(int lato) : base(lato)
        {
        }

        //Implementazione del metodo CalcolaArea() della classe FormeGeometriche da parte della classe Ettagono
        public override int calcolaArea()
        {
            double area = Math.Pow(this.lato, 2) * 3.633912;
            return (int)(area);
        }

        //Implementazione del metodo CalcolaPerimetro() della classe FormeGeometriche da parte della classe Ettagono
        public override int calcolaPerimetro()
        {
            return this.lato * 7;
        }
    }
}
