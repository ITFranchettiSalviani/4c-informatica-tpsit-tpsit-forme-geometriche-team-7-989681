using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormeGeometriche
{
    internal abstract class FormeGeometriche
    {
        //Attributi (la scelta della sostituzione della visibilità delle variabili (private --> protected) serve affinche possano essere visualizzate dalle sottoclassi
        protected int lato;
        protected int perimetro;
        protected int area;

        //Metodo costruttore
        public FormeGeometriche(int lato)
        {
            this.lato = lato;
            this.perimetro = 0;
            this.area = 0;
        }

        //Metodi astratti (senza essi una classe non può essere definita astratta)
        public abstract int calcolaPerimetro();

        public abstract int calcolaArea();

        //Metodi getter degli attributi
        public int getLato()
        {
            return this.lato;
        }

        public int getPerimetro()
        {
            return this.perimetro;
        }

        public int getArea()
        {
            return this.area;
        }
    }
}
