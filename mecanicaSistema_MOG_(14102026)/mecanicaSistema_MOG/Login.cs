namespace mecanicaSistema_MOG
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnLogar_Click(object sender, EventArgs e)
        {
            //Verificação se os campos combinam para autenticação
            if(txtLogin.Text == "Jailson" && txtSenha.Text == "Mendes")
            {
                TelaInicial menu = new TelaInicial();

                //Ocultar a tela de login
                this.Hide();

                //Abrir a tela principal, o menu
                menu.ShowDialog();
            }
        }
    }
}
