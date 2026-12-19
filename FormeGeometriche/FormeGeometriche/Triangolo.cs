using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormeGeometriche
{
    internal class Triangolo : FormeGeometriche
    {
        //Metodo costruttore
        public Triangolo(int lato) : base(lato)
        {
        }

        //Implementazione del metodo CalcolaArea() della classe FormeGeometriche da parte della classe Triangolo
        public override int calcolaArea()
        {
            double altezza = Math.Sqrt(Math.Pow(this.lato, 2) - Math.Pow(this.lato / 2, 2));
            double area = (this.lato * altezza) / 2;
            return (int) (area);
        }

        //Implementazione del metodo CalcolaPerimetro() della classe FormeGeometriche da parte della classe Triangolo
        public override int calcolaPerimetro()
        {
            return this.lato * 3;
        }
    }
}