namespace examen
{
    partial class Form2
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
            this.button1 = new System.Windows.Forms.Button();
            this.Textnt1 = new System.Windows.Forms.TextBox();
            this.Textnt2 = new System.Windows.Forms.TextBox();
            this.Textnt3 = new System.Windows.Forms.TextBox();
            this.Textnt4 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(240, 134);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 0;
            this.button1.Text = "calcular";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Textnt1
            // 
            this.Textnt1.Location = new System.Drawing.Point(471, 83);
            this.Textnt1.Name = "Textnt1";
            this.Textnt1.Size = new System.Drawing.Size(100, 22);
            this.Textnt1.TabIndex = 1;
            // 
            // Textnt2
            // 
            this.Textnt2.Location = new System.Drawing.Point(503, 155);
            this.Textnt2.Name = "Textnt2";
            this.Textnt2.Size = new System.Drawing.Size(100, 22);
            this.Textnt2.TabIndex = 2;
            // 
            // Textnt3
            // 
            this.Textnt3.Location = new System.Drawing.Point(486, 253);
            this.Textnt3.Name = "Textnt3";
            this.Textnt3.Size = new System.Drawing.Size(100, 22);
            this.Textnt3.TabIndex = 3;
            // 
            // Textnt4
            // 
            this.Textnt4.Location = new System.Drawing.Point(530, 336);
            this.Textnt4.Name = "Textnt4";
            this.Textnt4.Size = new System.Drawing.Size(100, 22);
            this.Textnt4.TabIndex = 4;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Textnt4);
            this.Controls.Add(this.Textnt3);
            this.Controls.Add(this.Textnt2);
            this.Controls.Add(this.Textnt1);
            this.Controls.Add(this.button1);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox Textnt1;
        private System.Windows.Forms.TextBox Textnt2;
        private System.Windows.Forms.TextBox Textnt3;
        private System.Windows.Forms.TextBox Textnt4;
    }
}