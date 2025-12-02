namespace Livraria_Epifania
{
    public partial class TelaCriar : Form
    {
        public TelaCriar()
        {
            InitializeComponent();


        }

        private void btn_TelaLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            {
                TelaLogin TelaLogin = new TelaLogin();
                TelaLogin.Show(); // Abre o novo formulário
                this.Hide();           // Oculta o formulário atual (Form1)
            }
        }
    }
}
