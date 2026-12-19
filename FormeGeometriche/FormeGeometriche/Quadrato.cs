using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormeGeometriche
{
    internal class Quadrato : FormeGeometriche
    {
        //Metodo costruttore
        public Quadrato(int lato) : base(lato)
        {
        }

        //Implementazione del metodo CalcolaArea() della classe FormeGeometriche da parte della classe Quadrato
        public override int calcolaArea()
        {
            return (int) (Math.Pow(this.lato, 2));
        }

        //Implementazione del metodo CalcolaPerimetro() della classe FormeGeometriche da parte della classe Quadrato
        public override int calcolaPerimetro()
        {
            return this.lato * 4;
        }
    }
}
