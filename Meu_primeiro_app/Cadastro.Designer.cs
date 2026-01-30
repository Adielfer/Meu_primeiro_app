namespace Meu_primeiro_app
{
    partial class Cadastro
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
            txtCreateUserName = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtCreateUserEmail = new TextBox();
            txtCreateUserPass = new TextBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // txtCreateUserName
            // 
            txtCreateUserName.Location = new Point(121, 68);
            txtCreateUserName.Name = "txtCreateUserName";
            txtCreateUserName.Size = new Size(100, 23);
            txtCreateUserName.TabIndex = 0;
            txtCreateUserName.TextChanged += textBox1_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(69, 33);
            label1.Name = "label1";
            label1.Size = new Size(113, 15);
            label1.TabIndex = 1;
            label1.Text = "Cadastro de Usuario";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(43, 76);
            label2.Name = "label2";
            label2.Size = new Size(40, 15);
            label2.TabIndex = 2;
            label2.Text = "Nome";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(43, 118);
            label3.Name = "label3";
            label3.Size = new Size(36, 15);
            label3.TabIndex = 2;
            label3.Text = "Email";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(43, 160);
            label4.Name = "label4";
            label4.Size = new Size(39, 15);
            label4.TabIndex = 2;
            label4.Text = "Senha";
            // 
            // txtCreateUserEmail
            // 
            txtCreateUserEmail.Location = new Point(121, 110);
            txtCreateUserEmail.Name = "txtCreateUserEmail";
            txtCreateUserEmail.Size = new Size(100, 23);
            txtCreateUserEmail.TabIndex = 0;
            txtCreateUserEmail.TextChanged += txtCreateUserEmail_TextChanged;
            // 
            // txtCreateUserPass
            // 
            txtCreateUserPass.Location = new Point(121, 152);
            txtCreateUserPass.Name = "txtCreateUserPass";
            txtCreateUserPass.Size = new Size(100, 23);
            txtCreateUserPass.TabIndex = 0;
            txtCreateUserPass.TextChanged += txtCreateUserPass_TextChanged;
            // 
            // button1
            // 
            button1.BackColor = Color.Silver;
            button1.ForeColor = Color.Blue;
            button1.Location = new Point(43, 194);
            button1.Name = "button1";
            button1.Size = new Size(178, 23);
            button1.TabIndex = 0;
            button1.Text = "ENVIAR";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Cadastro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(769, 411);
            Controls.Add(button1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtCreateUserPass);
            Controls.Add(txtCreateUserEmail);
            Controls.Add(txtCreateUserName);
            Name = "Cadastro";
            Text = "Cadastro";
            Load += Cadastro_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCreateUserName;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtCreateUserEmail;
        private TextBox txtCreateUserPass;
        private Button button1;
    }
}