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
            SuspendLayout();
            // 
            // lblfiguregeometriche
            // 
            lblfiguregeometriche.AutoSize = true;
            lblfiguregeometriche.Font = new Font("Segoe UI", 22F);
            lblfiguregeometriche.Location = new Point(261, 26);
            lblfiguregeometriche.Name = "lblfiguregeometriche";
            lblfiguregeometriche.Size = new Size(280, 41);
            lblfiguregeometriche.TabIndex = 0;
            lblfiguregeometriche.Text = "Figure Geometriche";
            lblfiguregeometriche.Click += lblfiguregeometriche_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblfiguregeometriche);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblfiguregeometriche;
    }
}
