namespace Meu_primeiro_app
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
            btnVerdade = new Button();
            btnMatrix = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnVerdade
            // 
            btnVerdade.BackColor = SystemColors.InactiveCaption;
            btnVerdade.Font = new Font("Segoe UI", 50F, FontStyle.Bold);
            btnVerdade.ForeColor = Color.Blue;
            btnVerdade.Location = new Point(440, 209);
            btnVerdade.Name = "btnVerdade";
            btnVerdade.Size = new Size(316, 179);
            btnVerdade.TabIndex = 1;
            btnVerdade.Text = "Verdade";
            btnVerdade.UseVisualStyleBackColor = false;
            btnVerdade.Click += btnVerdade_Click;
            // 
            // btnMatrix
            // 
            btnMatrix.BackColor = SystemColors.InactiveCaption;
            btnMatrix.Font = new Font("Segoe UI", 50F, FontStyle.Bold);
            btnMatrix.ForeColor = Color.Red;
            btnMatrix.Location = new Point(47, 209);
            btnMatrix.Name = "btnMatrix";
            btnMatrix.Size = new Size(323, 179);
            btnMatrix.TabIndex = 2;
            btnMatrix.Text = "Matrix";
            btnMatrix.UseVisualStyleBackColor = false;
            btnMatrix.Click += btnMatrix_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(329, 9);
            label1.Name = "label1";
            label1.Size = new Size(117, 15);
            label1.TabIndex = 3;
            label1.Text = "Você aceita a Matrix?";
            label1.Click += label1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(btnMatrix);
            Controls.Add(btnVerdade);
            Name = "Form1";
            Text = "'";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnVerdade;
        private Button btnMatrix;
        private Label label1;
    }
}
