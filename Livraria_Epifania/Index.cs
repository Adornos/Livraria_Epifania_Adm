using Org.BouncyCastle.Crypto.Encodings;

namespace Livraria_Epifania
{
    public partial class Index : Form
    {
        Operacoes op = new Operacoes();
        public Index()
        {
            InitializeComponent();
            op.Read();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //href_Editora_Click(sender, e);
        }


        private void btn_Confirmar_Click(object sender, EventArgs e)
        {
            //CadastrarDados();

            //if (!string.IsNullOrWhiteSpace(InputId.Text))
            //{
            //    op.Update();
            //}
            //else
            //{
            //    op.Insert();
            //}

            dataGridView.DataSource = op.Read();
            //MessageBox.Show("Operação concluída com sucesso!");
        }

        private void btn_Deletar_Click(object sender, EventArgs e)
        {
            //CadastrarDados();

            //if (!string.IsNullOrWhiteSpace(InputId.Text))
            //{
            //    op.Delete();
            //}
            //else
            //{
            //    MessageBox.Show("Informe o ID para realizar a exclusão.");
            //}

            //dataGridView.DataSource = op.Read();
            ////MessageBox.Show("Operação concluída com sucesso!");
        }

        private void btn_Consultar_Click(object sender, EventArgs e)
        {
            dataGridView.DataSource = op.Read();
        }

        private void btn_Limpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
            MessageBox.Show("Campos limpos com sucesso!");
        }

        // Extras

        private void LimparCampos()
        {
            //InputId.Clear();
        }

        private void CadastrarDados()
        {
            //op.id = InputId.Text;
        }

        // DataGrid
        private void DataLink(object sender, EventArgs e)
        {
            int curretRow = dataGridView.CurrentRow.Index;
            ref int i = ref curretRow;

            //InputId.Text = dataGridView[0, i].Value.ToString();

        }



    }
}
