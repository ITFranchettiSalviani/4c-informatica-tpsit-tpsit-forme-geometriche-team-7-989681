namespace FormeGeometriche
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btncalcolaprimafigura_Click(object sender, EventArgs e)
        {
            if (cmbscegliformageometrica.SelectedItem == null)
            {
                MessageBox.Show("Seleziona una figura geometrica!");
                return;
            }

            if (txtlunghezzalatoprimo.Text == "")
            {
                MessageBox.Show("Inserisci un lato!");
                return;
            }

            string figuraScelta = cmbscegliformageometrica.SelectedItem.ToString();
            int lato = int.Parse(txtlunghezzalatoprimo.Text);
            if (figuraScelta == "Triangolo")
            {
                Triangolo t1 = new Triangolo(lato);
                txtrisultatoperimetro1.Text = t1.calcolaPerimetro().ToString();
                txtareaprimafigura.Text = t1.calcolaArea().ToString();
            }
            if (figuraScelta == "Quadrato")
            {
                Quadrato q1 = new Quadrato(lato);
                txtrisultatoperimetro1.Text = q1.calcolaPerimetro().ToString();
                txtareaprimafigura.Text = q1.calcolaArea().ToString();
            }
            if (figuraScelta == "Pentagono")
            {
                Pentagono p1 = new Pentagono(lato);
                txtrisultatoperimetro1.Text = p1.calcolaPerimetro().ToString();
                txtareaprimafigura.Text = p1.calcolaArea().ToString();
            }
            if (figuraScelta == "Ettagono")
            {
                Ettagono e1 = new Ettagono(lato);
                txtrisultatoperimetro1.Text = e1.calcolaPerimetro().ToString();
                txtareaprimafigura.Text = e1.calcolaArea().ToString();
            }
            if (figuraScelta == "Esagono")
            {
                Esagono es1 = new Esagono(lato);
                txtrisultatoperimetro1.Text = es1.calcolaPerimetro().ToString();
                txtareaprimafigura.Text = es1.calcolaArea().ToString();
            }



        }

        private void btncalcolasecondafigura_Click(object sender, EventArgs e)
        {
            if (cmbScegliFigura2.SelectedItem == null)
            {
                MessageBox.Show("Seleziona una figura geometrica!");
                return;
            }
            if (txtlunghezzalatosecondo.Text == "")
            {
                MessageBox.Show("Inserisci un lato!");
                return;
            }

            string figuraScelta = cmbScegliFigura2.SelectedItem.ToString();
            int lato = int.Parse(txtlunghezzalatosecondo.Text);
            if (figuraScelta == "Triangolo")
            {
                Triangolo t2 = new Triangolo(lato);
                txtrisultatoperimetro2.Text = t2.calcolaPerimetro().ToString();
                txtareasecondafigura.Text = t2.calcolaArea().ToString();
            }
            if (figuraScelta == "Quadrato")
            {
                Quadrato q2 = new Quadrato(lato);
                txtrisultatoperimetro2.Text = q2.calcolaPerimetro().ToString();
                txtareasecondafigura.Text = q2.calcolaArea().ToString();
            }

            if (figuraScelta == "Pentagono")
            {
                Pentagono p2 = new Pentagono(lato);
                txtrisultatoperimetro2.Text = p2.calcolaPerimetro().ToString();
                txtareasecondafigura.Text = p2.calcolaArea().ToString();
            }
           
            if (figuraScelta == "Ettagono")
            {
                Ettagono e2 = new Ettagono(lato);
                txtrisultatoperimetro2.Text = e2.calcolaPerimetro().ToString();
                txtareasecondafigura.Text = e2.calcolaArea().ToString();
            }
            if (figuraScelta == "Esagono")
            {
                Esagono es2 = new Esagono(lato);
                txtrisultatoperimetro2.Text = es2.calcolaPerimetro().ToString();
                txtareasecondafigura.Text = es2.calcolaArea().ToString();
            }

        }
    }
}
