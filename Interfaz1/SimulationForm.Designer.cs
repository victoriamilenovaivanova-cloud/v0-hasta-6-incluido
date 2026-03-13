namespace Interfaz1
{
    partial class SimulationForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnAvanzar = new Button();
            SuspendLayout();
            // 
            // btnAvanzar
            // 
            btnAvanzar.BackColor = SystemColors.Desktop;
            btnAvanzar.Font = new Font("Segoe UI Black", 10.875F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnAvanzar.ForeColor = Color.MistyRose;
            btnAvanzar.Location = new Point(604, 153);
            btnAvanzar.Name = "btnAvanzar";
            btnAvanzar.Size = new Size(150, 142);
            btnAvanzar.TabIndex = 0;
            btnAvanzar.Text = "avanzar ciclo";
            btnAvanzar.UseVisualStyleBackColor = false;
            btnAvanzar.Click += btnAvanzar_Click;
            // 
            // SimulationForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAvanzar);
            Name = "SimulationForm";
            Text = "Form1";
            Load += SimulationForm_Load;
            MouseClick += SimulationForm_MouseClick;
            ResumeLayout(false);
        }

        #endregion

        private Button btnAvanzar;
    }
}