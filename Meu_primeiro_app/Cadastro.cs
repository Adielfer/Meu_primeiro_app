using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Meu_primeiro_app
{
    public partial class Cadastro : Form
    {
        public Cadastro()
        {
            InitializeComponent();

           // double altura = 1.75d;
            //MessageBox.Show("Altura: " + altura.ToString("F2") + " metros", "Informação de Altura");
            this.Load += Cadastro_Load;
        }

        private void Cadastro_Load(object sender, EventArgs e)
        {
            txtCreateUserName.Focus();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string creatUsario = txtCreateUserName.Text;
        }

        private void txtCreateUserEmail_TextChanged(object sender, EventArgs e)
        {
            string creatEmail = txtCreateUserEmail.Text;
        }

        private void txtCreateUserPass_TextChanged(object sender, EventArgs e)
        {
            string creatPass = txtCreateUserPass.Text;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Seus dados foram enviados!", "Sucesso");
            // Limpa os campos após o envio
            txtCreateUserName.Clear();
            txtCreateUserEmail.Clear();
            txtCreateUserPass.Clear();

            // Opcional: devolver o foco ao primeiro campo
            txtCreateUserName.Focus();
        }

     
    }
}
