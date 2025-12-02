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
            href_Editora_Click(sender, e);
        }



        private void href_Editora_Click(object sender, EventArgs e)
        {
            // Apagar conteúdo dos TextBoxes
            op.PageIndex = 0;
            LimparCampos();
            dataGridView.DataSource = op.Read();

            Label_Title.Text = "Visualização da tabela de Editoras";

            // Tornar visíveis os três primeiros campos
            Input1.Visible = true;
            Input2.Visible = true;
            Input3.Visible = true;

            // Tornar invisíveis os demais
            Input4.Visible = false;
            Input5.Visible = false;
            Input6.Visible = false;
            label4.Visible = false;
            label5.Visible = false;
            label6.Visible = false;

            // Atualizar textos
            label1.Text = "Nome:";
            label2.Text = "Email:";
            label3.Text = "Telefone:";

            //MessageBox.Show("Página: Editoras carregada.");
        }

        private void href_Livros_Click(object sender, EventArgs e)
        {
            op.PageIndex = 1;
            LimparCampos();
            dataGridView.DataSource = op.Read();

            Label_Title.Text = "Visualização da tabela de Livros";

            // Tornar todos visíveis
            Input1.Visible = true;
            Input2.Visible = true;
            Input3.Visible = true;
            Input4.Visible = true;
            Input5.Visible = true;
            Input6.Visible = true;

            label1.Visible = true;
            label2.Visible = true;
            label3.Visible = true;
            label4.Visible = true;
            label5.Visible = true;
            label6.Visible = true;

            // Atualizar textos
            label1.Text = "ISBN:";
            label2.Text = "Título:";
            label3.Text = "Data:";
            label4.Text = "Autor:";
            label5.Text = "Editora:";
            label6.Text = "Sinopse:";

            //MessageBox.Show("Página: Livros carregada.");
        }

        private void href_Usuarios_Click(object sender, EventArgs e)
        {
            op.PageIndex = 2;
            LimparCampos();
            dataGridView.DataSource = op.Read();

            Label_Title.Text = "Visualização da tabela de Usuários";

            // Tornar visíveis os cinco primeiros
            Input1.Visible = true;
            Input2.Visible = true;
            Input3.Visible = true;
            Input4.Visible = true;
            Input5.Visible = true;

            // Tornar invisível o último
            Input6.Visible = false;
            label6.Visible = false;

            // Garantir que os cinco primeiros labels estão visíveis
            label1.Visible = true;
            label2.Visible = true;
            label3.Visible = true;
            label4.Visible = true;
            label5.Visible = true;

            // Atualizar textos
            label1.Text = "Nome:";
            label2.Text = "Email:";
            label3.Text = "Data:";
            label4.Text = "Telefone:";
            label5.Text = "Endereço:";

            //MessageBox.Show("Página: Usuários carregada.");
        }

        // BOTÕES

        private void btn_Confirmar_Click(object sender, EventArgs e)
        {
            CadastrarDados();

            if (!string.IsNullOrWhiteSpace(InputId.Text))
            {
                op.Update();
            }
            else
            {
                op.Insert();
            }

            dataGridView.DataSource = op.Read();
            //MessageBox.Show("Operação concluída com sucesso!");
        }

        private void btn_Deletar_Click(object sender, EventArgs e)
        {
            CadastrarDados();

            if (!string.IsNullOrWhiteSpace(InputId.Text))
            {
                op.Delete();
            }
            else
            {
                MessageBox.Show("Informe o ID para realizar a exclusão.");
            }

            dataGridView.DataSource = op.Read();
            //MessageBox.Show("Operação concluída com sucesso!");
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
            InputId.Clear();
            Input1.Clear();
            Input2.Clear();
            Input3.Clear();
            Input4.Clear();
            Input5.Clear();
            Input6.Clear();
        }

        private void CadastrarDados()
        {
            op.id = InputId.Text;
            op.d1 = Input1.Text;
            op.d2 = Input2.Text;
            op.d3 = Input3.Text;
            op.d4 = Input4.Text;
            op.d5 = Input5.Text;
            op.d6 = Input6.Text;
        }

        // DataGrid
        private void DataLink(object sender, EventArgs e)
        {
            int curretRow = dataGridView.CurrentRow.Index;
            ref int i = ref curretRow;

            InputId.Text = dataGridView[0, i].Value.ToString();
            Input1.Text = dataGridView[1, i].Value.ToString();
            Input2.Text = dataGridView[2, i].Value.ToString();
            Input3.Text = dataGridView[3, i].Value.ToString();

            if (op.PageIndex >= 1)
            {
                Input4.Text = dataGridView[4, i].Value.ToString();
                Input5.Text = dataGridView[5, i].Value.ToString();

                if (op.PageIndex == 1)
                {
                    Input6.Text = dataGridView[6, i].Value.ToString();
                }
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void header_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
