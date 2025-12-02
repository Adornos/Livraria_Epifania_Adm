using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Livraria_Epifania
{
    public partial class CadastroEditora : Form
    {
        public CadastroEditora()
        {
            InitializeComponent();
        }
        OperacoesEditora operacoesEditora = new OperacoesEditora();
        private void label3_Click(object sender, EventArgs e)
        {
            {
                CadastroLeitor CadastroLeitor = new CadastroLeitor();
                CadastroLeitor.Show(); // Abre o novo formulário
                this.Hide();           // Oculta o formulário atual (Form1)
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            {
                CadastroLivro CadastroLivro = new CadastroLivro();
                CadastroLivro.Show(); // Abre o novo formulário
                this.Hide();           // Oculta o formulário atual (Form1)
            }
        }

        private void label16_Click(object sender, EventArgs e)
        {
            {
                Compras Compras = new Compras();
                Compras.Show(); // Abre o novo formulário
                this.Hide();           // Oculta o formulário atual (Form1)
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            {
                TelaCriar TelaCriar = new TelaCriar();
                TelaCriar.Show(); // Abre o novo formulário
                this.Hide();           // Oculta o formulário atual (Form1)
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            definirCampos();

            operacoesEditora.insert_Editora();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCnpj_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            definirCampos();

            operacoesEditora.deletar_Editora();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            definirCampos();

            operacoesEditora.limpar_Campos();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            definirCampos();

            operacoesEditora.consultar_Editora();
        }

        private void CadastroEditora_Load(object sender, EventArgs e)
        {

        }

        private void definirCampos()
        {
            operacoesEditora.Id = int.Parse(txtIdEditora.Text);
            operacoesEditora.Nome = txtNome.Text;
            operacoesEditora.Email = txtEditoraMail.Text;
            operacoesEditora.Telefone = txtTelefoneEditora.Text;
        }
    }
}
