namespace FormeGeometriche
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        //Metodo del bottone btncalcolaprimafigura_Click, quando verra premuto partiranno le istruzioni sotto
        private void btncalcolaprimafigura_Click(object sender, EventArgs e)
        {
            //Controllo parametri
            controlloInputAggiunti(cmbscegliformageometrica, txtlunghezzalatoprimo, txtrisultatoperimetro1, txtareaprimafigura);
        }

        //Metodo del bottone btncalcolasecondafigura_Click, quando verra premuto partiranno le istruzioni sotto
        private void btncalcolasecondafigura_Click(object sender, EventArgs e)
        {
            //Controllo parametri
            controlloInputAggiunti(cmbScegliFigura2, txtlunghezzalatosecondo, txtrisultatoperimetro2, txtareasecondafigura);
        }

        //Metodo che controlla il giusto inserimento dei dati
        public void controlloInputAggiunti(ComboBox cb, TextBox tb, TextBox tb2, TextBox tb3)
        {
            if (cb.SelectedItem == null)
            {
                //Messaggio mostrato se la figura di cui si vuole conoscere perimetro e area non è tra quelle elencate
                MessageBox.Show("Seleziona o scrivi una delle figure geometriche presenti!");
                return;
            }
            else if (tb.Text == "" || (!int.TryParse(tb.Text, out int numeroInserito) || numeroInserito <= 0))
            {
                //Messaggio mostrato se quando viene premuto il bottone btncalcolasecondafigura_Click non c'è un lato o scritto in modo errato
                MessageBox.Show("Inserisci un numero che rappresenti la lunghezza del lato!");
                return;
            }
            else
            {
                //I parametri analizzati sono corretti e si va avanti
                svolgiCalcoli(cb, tb, tb2, tb3);
                return;
            }
        }

        //Metodo che svolge i calcoli dopo aver confermato la validità dei parametri che erano stati inseriti 
        public void svolgiCalcoli(ComboBox cb, TextBox tb, TextBox tb2, TextBox tb3)
        {
            //Salvataggio della figura scelta
            string figuraScelta = cb.SelectedItem.ToString();
            //Salvataggio del lato inserito
            int lato = int.Parse(tb.Text);
            //Scelta di quale implementazione dei metodi CalcolaPerimetro() e CalcolaArea() utilizzare
            switch (figuraScelta)
            {
                case "Triangolo":
                    Triangolo t1 = new Triangolo(lato);
                    tb2.Text = t1.calcolaPerimetro().ToString();
                    tb3.Text = t1.calcolaArea().ToString();
                    break;

                case "Quadrato":
                    Quadrato q1 = new Quadrato(lato);
                    tb2.Text = q1.calcolaPerimetro().ToString();
                    tb3.Text = q1.calcolaArea().ToString();
                    break;

                case "Pentagono":
                    Pentagono p1 = new Pentagono(lato);
                    tb2.Text = p1.calcolaPerimetro().ToString();
                    tb3.Text = p1.calcolaArea().ToString();
                    break;

                case "Esagono":
                    Esagono es1 = new Esagono(lato);
                    tb2.Text = es1.calcolaPerimetro().ToString();
                    tb3.Text = es1.calcolaArea().ToString();
                    break;

                case "Ettagono":
                    Ettagono e1 = new Ettagono(lato);
                    tb2.Text = e1.calcolaPerimetro().ToString();
                    tb3.Text = e1.calcolaArea().ToString();
                    break;
            }
        }
    }
}
