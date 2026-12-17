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
            this.cmbScegliFigura = new ComboBox();
            lblTestoScelta = new Label();
            cmbScegliFigura2 = new ComboBox();
            lblTestoScelta2 = new Label();
            lblperimetroprimafigura = new Label();
            SuspendLayout();
            // 
            // lblfiguregeometriche
            // 
            lblfiguregeometriche.AutoSize = true;
            lblfiguregeometriche.Font = new Font("Segoe UI", 22F);
            lblfiguregeometriche.Location = new Point(514, 36);
            lblfiguregeometriche.Name = "lblfiguregeometriche";
            lblfiguregeometriche.Size = new Size(280, 41);
            lblfiguregeometriche.TabIndex = 0;
            lblfiguregeometriche.Text = "Figure Geometriche";
            // 
            // cmbScegliFigura
            // 
            this.cmbScegliFigura.FormattingEnabled = true;
            this.cmbScegliFigura.Items.AddRange(new object[] { "Triangolo", "Quadrato", "Cerchio", "Rettangolo" });
            this.cmbScegliFigura.Location = new Point(91, 168);
            this.cmbScegliFigura.Name = "cmbScegliFigura";
            this.cmbScegliFigura.Size = new Size(145, 23);
            this.cmbScegliFigura.TabIndex = 1;
            // 
            // lblTestoScelta
            // 
            lblTestoScelta.AutoSize = true;
            lblTestoScelta.Location = new Point(32, 139);
            lblTestoScelta.Name = "lblTestoScelta";
            lblTestoScelta.Size = new Size(288, 15);
            lblTestoScelta.TabIndex = 2;
            lblTestoScelta.Text = "Inserisci la prima forma geometria che vuoi calcolare:";
            // 
            // cmbScegliFigura2
            // 
            cmbScegliFigura2.FormattingEnabled = true;
            cmbScegliFigura2.Items.AddRange(new object[] { "Triangolo", "Quadrato", "Cerchio", "Rettangolo" });
            cmbScegliFigura2.Location = new Point(468, 168);
            cmbScegliFigura2.Name = "cmbScegliFigura2";
            cmbScegliFigura2.Size = new Size(145, 23);
            cmbScegliFigura2.TabIndex = 3;
            // 
            // lblTestoScelta2
            // 
            lblTestoScelta2.AutoSize = true;
            lblTestoScelta2.Location = new Point(405, 139);
            lblTestoScelta2.Name = "lblTestoScelta2";
            lblTestoScelta2.Size = new Size(301, 15);
            lblTestoScelta2.TabIndex = 4;
            lblTestoScelta2.Text = "Inserisci la seconda forma geometria che vuoi calcolare:";
            // 
            // lblperimetroprimafigura
            // 
            lblperimetroprimafigura.AutoSize = true;
            lblperimetroprimafigura.Location = new Point(32, 219);
            lblperimetroprimafigura.Name = "lblperimetroprimafigura";
            lblperimetroprimafigura.Size = new Size(158, 15);
            lblperimetroprimafigura.TabIndex = 5;
            lblperimetroprimafigura.Text = "Perimetro della prima figura:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1334, 622);
            Controls.Add(lblperimetroprimafigura);
            Controls.Add(lblTestoScelta2);
            Controls.Add(cmbScegliFigura2);
            Controls.Add(lblTestoScelta);
            Controls.Add(this.cmbScegliFigura);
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
    }
}
