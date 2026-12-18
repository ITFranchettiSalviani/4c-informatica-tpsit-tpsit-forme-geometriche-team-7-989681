namespace FormeGeometriche
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblfiguregeometriche = new Label();
            lblTestoScelta = new Label();
            cmbScegliFigura2 = new ComboBox();
            lblTestoScelta2 = new Label();
            lblperimetroprimafigura = new Label();
            cmbscegliformageometrica = new ComboBox();
            lblperimetrosecondafigura = new Label();
            txtrisultatoperimetro1 = new TextBox();
            txtrisultatoperimetro2 = new TextBox();
            txtareaprimafigura = new TextBox();
            txtareasecondafigura = new TextBox();
            lblareafigura = new Label();
            lblareasecondafigura = new Label();
            btncalcolaprimafigura = new Button();
            btncalcolasecondafigura = new Button();
            lbllatofig = new Label();
            lbllunghezzalato2 = new Label();
            txtlunghezzalatoprimo = new TextBox();
            txtlunghezzalatosecondo = new TextBox();
            SuspendLayout();
            // 
            // lblfiguregeometriche
            // 
            lblfiguregeometriche.AutoSize = true;
            lblfiguregeometriche.Font = new Font("Showcard Gothic", 21.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblfiguregeometriche.ForeColor = Color.BlanchedAlmond;
            lblfiguregeometriche.Location = new Point(329, 108);
            lblfiguregeometriche.Name = "lblfiguregeometriche";
            lblfiguregeometriche.Size = new Size(348, 36);
            lblfiguregeometriche.TabIndex = 0;
            lblfiguregeometriche.Text = "Figure Geometriche";
            // 
            // lblTestoScelta
            // 
            lblTestoScelta.AutoSize = true;
            lblTestoScelta.Font = new Font("Unispace", 9F, FontStyle.Bold);
            lblTestoScelta.ForeColor = Color.GreenYellow;
            lblTestoScelta.Location = new Point(75, 168);
            lblTestoScelta.Name = "lblTestoScelta";
            lblTestoScelta.Size = new Size(385, 14);
            lblTestoScelta.TabIndex = 2;
            lblTestoScelta.Text = "Inserisci la prima forma geometria che vuoi calcolare:";
            // 
            // cmbScegliFigura2
            // 
            cmbScegliFigura2.FormattingEnabled = true;
            cmbScegliFigura2.Items.AddRange(new object[] { "Pentagono", "Quadrato", "Ettagono", "Triangolo", "Esagono" });
            cmbScegliFigura2.Location = new Point(645, 185);
            cmbScegliFigura2.Name = "cmbScegliFigura2";
            cmbScegliFigura2.Size = new Size(260, 23);
            cmbScegliFigura2.TabIndex = 3;
            // 
            // lblTestoScelta2
            // 
            lblTestoScelta2.AutoSize = true;
            lblTestoScelta2.Font = new Font("Unispace", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTestoScelta2.ForeColor = Color.GreenYellow;
            lblTestoScelta2.Location = new Point(566, 168);
            lblTestoScelta2.Name = "lblTestoScelta2";
            lblTestoScelta2.Size = new Size(399, 14);
            lblTestoScelta2.TabIndex = 4;
            lblTestoScelta2.Text = "Inserisci la seconda forma geometria che vuoi calcolare:";
            // 
            // lblperimetroprimafigura
            // 
            lblperimetroprimafigura.AutoSize = true;
            lblperimetroprimafigura.Font = new Font("Eras Medium ITC", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblperimetroprimafigura.ForeColor = Color.Aquamarine;
            lblperimetroprimafigura.Location = new Point(125, 294);
            lblperimetroprimafigura.Name = "lblperimetroprimafigura";
            lblperimetroprimafigura.Size = new Size(173, 15);
            lblperimetroprimafigura.TabIndex = 5;
            lblperimetroprimafigura.Text = "Perimetro della prima figura:";
            // 
            // cmbscegliformageometrica
            // 
            cmbscegliformageometrica.FormattingEnabled = true;
            cmbscegliformageometrica.Items.AddRange(new object[] { "Pentagono", "Quadrato", "Ettagono", "Triangolo", "Esagono" });
            cmbscegliformageometrica.Location = new Point(104, 185);
            cmbscegliformageometrica.Name = "cmbscegliformageometrica";
            cmbscegliformageometrica.Size = new Size(237, 23);
            cmbscegliformageometrica.TabIndex = 6;
            // 
            // lblperimetrosecondafigura
            // 
            lblperimetrosecondafigura.AutoSize = true;
            lblperimetrosecondafigura.Font = new Font("Eras Medium ITC", 9.75F);
            lblperimetrosecondafigura.ForeColor = Color.Aquamarine;
            lblperimetrosecondafigura.Location = new Point(698, 294);
            lblperimetrosecondafigura.Name = "lblperimetrosecondafigura";
            lblperimetrosecondafigura.Size = new Size(185, 15);
            lblperimetrosecondafigura.TabIndex = 7;
            lblperimetrosecondafigura.Text = "Perimetro della seconda figura";
            // 
            // txtrisultatoperimetro1
            // 
            txtrisultatoperimetro1.Location = new Point(130, 315);
            txtrisultatoperimetro1.Name = "txtrisultatoperimetro1";
            txtrisultatoperimetro1.ReadOnly = true;
            txtrisultatoperimetro1.Size = new Size(158, 23);
            txtrisultatoperimetro1.TabIndex = 8;
            // 
            // txtrisultatoperimetro2
            // 
            txtrisultatoperimetro2.Location = new Point(715, 315);
            txtrisultatoperimetro2.Name = "txtrisultatoperimetro2";
            txtrisultatoperimetro2.ReadOnly = true;
            txtrisultatoperimetro2.Size = new Size(168, 23);
            txtrisultatoperimetro2.TabIndex = 9;
            // 
            // txtareaprimafigura
            // 
            txtareaprimafigura.Location = new Point(130, 397);
            txtareaprimafigura.Name = "txtareaprimafigura";
            txtareaprimafigura.ReadOnly = true;
            txtareaprimafigura.Size = new Size(158, 23);
            txtareaprimafigura.TabIndex = 10;
            // 
            // txtareasecondafigura
            // 
            txtareasecondafigura.Location = new Point(715, 397);
            txtareasecondafigura.Name = "txtareasecondafigura";
            txtareasecondafigura.ReadOnly = true;
            txtareasecondafigura.Size = new Size(168, 23);
            txtareasecondafigura.TabIndex = 11;
            // 
            // lblareafigura
            // 
            lblareafigura.AutoSize = true;
            lblareafigura.Font = new Font("Eras Medium ITC", 9.75F);
            lblareafigura.ForeColor = Color.Aquamarine;
            lblareafigura.Location = new Point(130, 379);
            lblareafigura.Name = "lblareafigura";
            lblareafigura.Size = new Size(141, 15);
            lblareafigura.TabIndex = 12;
            lblareafigura.Text = "Area della prima figura";
            // 
            // lblareasecondafigura
            // 
            lblareasecondafigura.AutoSize = true;
            lblareasecondafigura.Font = new Font("Eras Medium ITC", 9.75F);
            lblareasecondafigura.ForeColor = Color.Aquamarine;
            lblareasecondafigura.Location = new Point(727, 379);
            lblareasecondafigura.Name = "lblareasecondafigura";
            lblareasecondafigura.Size = new Size(156, 15);
            lblareasecondafigura.TabIndex = 13;
            lblareasecondafigura.Text = "Area della seconda figura";
            // 
            // btncalcolaprimafigura
            // 
            btncalcolaprimafigura.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btncalcolaprimafigura.ForeColor = SystemColors.ControlText;
            btncalcolaprimafigura.Location = new Point(304, 231);
            btncalcolaprimafigura.Name = "btncalcolaprimafigura";
            btncalcolaprimafigura.Size = new Size(84, 46);
            btncalcolaprimafigura.TabIndex = 14;
            btncalcolaprimafigura.Text = "Calcola ";
            btncalcolaprimafigura.UseVisualStyleBackColor = true;
            btncalcolaprimafigura.Click += btncalcolaprimafigura_Click;
            // 
            // btncalcolasecondafigura
            // 
            btncalcolasecondafigura.Font = new Font("Stencil", 12F);
            btncalcolasecondafigura.ForeColor = SystemColors.ControlText;
            btncalcolasecondafigura.Location = new Point(607, 231);
            btncalcolasecondafigura.Name = "btncalcolasecondafigura";
            btncalcolasecondafigura.Size = new Size(92, 46);
            btncalcolasecondafigura.TabIndex = 15;
            btncalcolasecondafigura.Text = "Calcola";
            btncalcolasecondafigura.UseVisualStyleBackColor = true;
            btncalcolasecondafigura.Click += btncalcolasecondafigura_Click;
            // 
            // lbllatofig
            // 
            lbllatofig.AutoSize = true;
            lbllatofig.Font = new Font("Eras Medium ITC", 9.75F);
            lbllatofig.Location = new Point(120, 223);
            lbllatofig.Name = "lbllatofig";
            lbllatofig.Size = new Size(178, 15);
            lbllatofig.TabIndex = 16;
            lbllatofig.Text = "Inserisci la lunghezza del lato:";
            // 
            // lbllunghezzalato2
            // 
            lbllunghezzalato2.AutoSize = true;
            lbllunghezzalato2.Font = new Font("Eras Medium ITC", 9.75F);
            lbllunghezzalato2.Location = new Point(705, 223);
            lbllunghezzalato2.Name = "lbllunghezzalato2";
            lbllunghezzalato2.Size = new Size(178, 15);
            lbllunghezzalato2.TabIndex = 17;
            lbllunghezzalato2.Text = "Inserisci la lunghezza del lato:";
            // 
            // txtlunghezzalatoprimo
            // 
            txtlunghezzalatoprimo.Location = new Point(150, 245);
            txtlunghezzalatoprimo.Name = "txtlunghezzalatoprimo";
            txtlunghezzalatoprimo.Size = new Size(100, 23);
            txtlunghezzalatoprimo.TabIndex = 18;
            // 
            // txtlunghezzalatosecondo
            // 
            txtlunghezzalatosecondo.Location = new Point(739, 245);
            txtlunghezzalatosecondo.Name = "txtlunghezzalatosecondo";
            txtlunghezzalatosecondo.Size = new Size(100, 23);
            txtlunghezzalatosecondo.TabIndex = 19;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(1029, 516);
            Controls.Add(txtlunghezzalatosecondo);
            Controls.Add(txtlunghezzalatoprimo);
            Controls.Add(lbllunghezzalato2);
            Controls.Add(lbllatofig);
            Controls.Add(btncalcolasecondafigura);
            Controls.Add(btncalcolaprimafigura);
            Controls.Add(lblareasecondafigura);
            Controls.Add(lblareafigura);
            Controls.Add(txtareasecondafigura);
            Controls.Add(txtareaprimafigura);
            Controls.Add(txtrisultatoperimetro2);
            Controls.Add(txtrisultatoperimetro1);
            Controls.Add(lblperimetrosecondafigura);
            Controls.Add(cmbscegliformageometrica);
            Controls.Add(lblperimetroprimafigura);
            Controls.Add(lblTestoScelta2);
            Controls.Add(cmbScegliFigura2);
            Controls.Add(lblTestoScelta);
            Controls.Add(lblfiguregeometriche);
            ForeColor = SystemColors.ControlLightLight;
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblfiguregeometriche;
        private ComboBox comboBox1;
        private Label lblTestoScelta;
        private ComboBox cmbScegliFigura2;
        private Label lblTestoScelta2;
        private Label lblperimetroprimafigura;
        private ComboBox cmbscegliformageometrica;
        private Label lblperimetrosecondafigura;
        private TextBox txtrisultatoperimetro1;
        private TextBox txtrisultatoperimetro2;
        private TextBox txtareaprimafigura;
        private TextBox txtareasecondafigura;
        private Label lblareafigura;
        private Label lblareasecondafigura;
        private Button btncalcolaprimafigura;
        private Button btncalcolasecondafigura;
        private Label lbllatofig;
        private Label lbllunghezzalato2;
        private TextBox txtlunghezzalatoprimo;
        private TextBox txtlunghezzalatosecondo;
    }
}
