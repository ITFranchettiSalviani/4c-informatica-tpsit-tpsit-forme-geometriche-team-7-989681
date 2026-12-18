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
            SuspendLayout();
            // 
            // lblfiguregeometriche
            // 
            lblfiguregeometriche.AutoSize = true;
            lblfiguregeometriche.Font = new Font("Showcard Gothic", 21.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblfiguregeometriche.Location = new Point(505, 69);
            lblfiguregeometriche.Name = "lblfiguregeometriche";
            lblfiguregeometriche.Size = new Size(348, 36);
            lblfiguregeometriche.TabIndex = 0;
            lblfiguregeometriche.Text = "Figure Geometriche";
            // 
            // lblTestoScelta
            // 
            lblTestoScelta.AutoSize = true;
            lblTestoScelta.Location = new Point(162, 139);
            lblTestoScelta.Name = "lblTestoScelta";
            lblTestoScelta.Size = new Size(288, 15);
            lblTestoScelta.TabIndex = 2;
            lblTestoScelta.Text = "Inserisci la prima forma geometria che vuoi calcolare:";
            // 
            // cmbScegliFigura2
            // 
            cmbScegliFigura2.FormattingEnabled = true;
            cmbScegliFigura2.Items.AddRange(new object[] { "Triangolo", "Quadrato", "Cerchio", "Rettangolo" });
            cmbScegliFigura2.Location = new Point(961, 168);
            cmbScegliFigura2.Name = "cmbScegliFigura2";
            cmbScegliFigura2.Size = new Size(229, 23);
            cmbScegliFigura2.TabIndex = 3;
            // 
            // lblTestoScelta2
            // 
            lblTestoScelta2.AutoSize = true;
            lblTestoScelta2.Font = new Font("Unispace", 9.749999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTestoScelta2.Location = new Point(867, 150);
            lblTestoScelta2.Name = "lblTestoScelta2";
            lblTestoScelta2.Size = new Size(455, 15);
            lblTestoScelta2.TabIndex = 4;
            lblTestoScelta2.Text = "Inserisci la seconda forma geometria che vuoi calcolare:";
            // 
            // lblperimetroprimafigura
            // 
            lblperimetroprimafigura.AutoSize = true;
            lblperimetroprimafigura.Location = new Point(162, 218);
            lblperimetroprimafigura.Name = "lblperimetroprimafigura";
            lblperimetroprimafigura.Size = new Size(158, 15);
            lblperimetroprimafigura.TabIndex = 5;
            lblperimetroprimafigura.Text = "Perimetro della prima figura:";
            // 
            // cmbscegliformageometrica
            // 
            cmbscegliformageometrica.FormattingEnabled = true;
            cmbscegliformageometrica.Items.AddRange(new object[] { "Rettangolo", "Quadrato", "Cerchio", "Triangolo" });
            cmbscegliformageometrica.Location = new Point(162, 168);
            cmbscegliformageometrica.Name = "cmbscegliformageometrica";
            cmbscegliformageometrica.Size = new Size(172, 23);
            cmbscegliformageometrica.TabIndex = 6;
            // 
            // lblperimetrosecondafigura
            // 
            lblperimetrosecondafigura.AutoSize = true;
            lblperimetrosecondafigura.Location = new Point(1022, 218);
            lblperimetrosecondafigura.Name = "lblperimetrosecondafigura";
            lblperimetrosecondafigura.Size = new Size(168, 15);
            lblperimetrosecondafigura.TabIndex = 7;
            lblperimetrosecondafigura.Text = "Perimetro della seconda figura";
            // 
            // txtrisultatoperimetro1
            // 
            txtrisultatoperimetro1.Location = new Point(162, 236);
            txtrisultatoperimetro1.Name = "txtrisultatoperimetro1";
            txtrisultatoperimetro1.ReadOnly = true;
            txtrisultatoperimetro1.Size = new Size(158, 23);
            txtrisultatoperimetro1.TabIndex = 8;
            // 
            // txtrisultatoperimetro2
            // 
            txtrisultatoperimetro2.Location = new Point(1022, 236);
            txtrisultatoperimetro2.Name = "txtrisultatoperimetro2";
            txtrisultatoperimetro2.ReadOnly = true;
            txtrisultatoperimetro2.Size = new Size(168, 23);
            txtrisultatoperimetro2.TabIndex = 9;
            // 
            // txtareaprimafigura
            // 
            txtareaprimafigura.Location = new Point(162, 318);
            txtareaprimafigura.Name = "txtareaprimafigura";
            txtareaprimafigura.ReadOnly = true;
            txtareaprimafigura.Size = new Size(158, 23);
            txtareaprimafigura.TabIndex = 10;
            // 
            // txtareasecondafigura
            // 
            txtareasecondafigura.Location = new Point(1022, 318);
            txtareasecondafigura.Name = "txtareasecondafigura";
            txtareasecondafigura.ReadOnly = true;
            txtareasecondafigura.Size = new Size(168, 23);
            txtareasecondafigura.TabIndex = 11;
            // 
            // lblareafigura
            // 
            lblareafigura.AutoSize = true;
            lblareafigura.Location = new Point(162, 300);
            lblareafigura.Name = "lblareafigura";
            lblareafigura.Size = new Size(127, 15);
            lblareafigura.TabIndex = 12;
            lblareafigura.Text = "Area della prima figura";
            // 
            // lblareasecondafigura
            // 
            lblareasecondafigura.AutoSize = true;
            lblareasecondafigura.Location = new Point(1050, 300);
            lblareasecondafigura.Name = "lblareasecondafigura";
            lblareasecondafigura.Size = new Size(140, 15);
            lblareasecondafigura.TabIndex = 13;
            lblareasecondafigura.Text = "Area della seconda figura";
            // 
            // btncalcolaprimafigura
            // 
            btncalcolaprimafigura.Location = new Point(358, 218);
            btncalcolaprimafigura.Name = "btncalcolaprimafigura";
            btncalcolaprimafigura.Size = new Size(75, 74);
            btncalcolaprimafigura.TabIndex = 14;
            btncalcolaprimafigura.Text = "Calcola ";
            btncalcolaprimafigura.UseVisualStyleBackColor = true;
            // 
            // btncalcolasecondafigura
            // 
            btncalcolasecondafigura.Location = new Point(914, 218);
            btncalcolasecondafigura.Name = "btncalcolasecondafigura";
            btncalcolasecondafigura.Size = new Size(75, 74);
            btncalcolasecondafigura.TabIndex = 15;
            btncalcolasecondafigura.Text = "Calcola";
            btncalcolasecondafigura.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1334, 641);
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
    }
}
