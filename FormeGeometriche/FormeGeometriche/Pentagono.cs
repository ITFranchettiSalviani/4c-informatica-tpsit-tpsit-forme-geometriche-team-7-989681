using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormeGeometriche
{
    internal class Pentagono : FormeGeometriche
    {
        //Metodo costruttore
        public Pentagono(int lato) : base(lato)
        {
        }

        //Implementazione del metodo CalcolaArea() della classe FormeGeometriche da parte della classe Pentagono
        public override int calcolaArea()
        {
            double area = Math.Pow(this.lato, 2) * 1.720;
            return (int) (area);
        }

        //Implementazione del metodo CalcolaPerimetro() della classe FormeGeometriche da parte della classe Pentagono
        public override int calcolaPerimetro()
        {
            return this.lato * 5;
        }
    }
}
