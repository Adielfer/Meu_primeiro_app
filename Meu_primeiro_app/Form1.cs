namespace Meu_primeiro_app
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnVerdade_Click(object sender, EventArgs e)
        {
           // if (txtNome.Text == nomeUsuario && txtSenha.Text == senhaUsuario)
            //{
                MessageBox.Show($"Boa escolha", "Já era!!!");
                Cadastro telaPrincipal = new();
                telaPrincipal.Show();
           // }
            //else
            //{
               // MessageBox.Show($"Usuario {nomeUsuario} não encontrado", "ERRO!!");
            //}


        }

        private void btnMatrix_Click(object sender, EventArgs e)
        {
           
            MessageBox.Show($"Froxo" ,"ERRO!!");

        }
    }
}
