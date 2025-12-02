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
using MySql.Data.MySqlClient;

namespace Livraria_Epifania
{

    public partial class CadastroLivro : Form
    {
        public CadastroLivro()
        {
            InitializeComponent();

        }
        OperacoesLivro operacoesLivro = new OperacoesLivro();
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            {
                TelaCriar TelaCriar = new TelaCriar();
                TelaCriar.Show(); // Abre o novo formulário
                this.Hide();           // Oculta o formulário atual (Form1)
            }
        }

        private void CadastroLivro_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
            {
                CadastroLeitor CadastroLeitor = new CadastroLeitor();
                CadastroLeitor.Show(); // Abre o novo formulário
                this.Hide();           // Oculta o formulário atual (Form1)
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {
            {
                CadastroEditora CadastroEditora = new CadastroEditora();
                CadastroEditora.Show(); // Abre o novo formulário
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

        private void button1_Click(object sender, EventArgs e)
        {
            operacoesLivro.Titulo = txtTitulo.Text;
            operacoesLivro.Isbn = txtIsbn.Text;
            operacoesLivro.Data = txtData.Text;
            operacoesLivro.Autor = txtAutor.Text;
            operacoesLivro.Sinopse = txtSinopse.Text;
            operacoesLivro.Editora = cbxEditora.SelectedIndex;
            operacoesLivro.Tipo = cbxTipo.SelectedIndex;
            operacoesLivro.Preco = txtPreco.Text;
            operacoesLivro.Estoque = txtEstoque.Text;

            operacoesLivro.insert_Livro();

        }

        private void CbxEditora_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtTitulo_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAutor_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbxEditora_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            operacoesLivro.Id = txtId.Text;
            operacoesLivro.Titulo = txtTitulo.Text;
            operacoesLivro.Isbn = txtIsbn.Text;
            operacoesLivro.Data = txtData.Text;
            operacoesLivro.Autor = txtAutor.Text;
            operacoesLivro.Sinopse = txtSinopse.Text;
            operacoesLivro.Editora = cbxEditora.SelectedIndex;
            operacoesLivro.Tipo = cbxTipo.SelectedIndex;
            operacoesLivro.Preco = txtPreco.Text;
            operacoesLivro.Estoque = txtEstoque.Text;

            operacoesLivro.Consultar_Livro();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            operacoesLivro.limpar_campos();
            operacoesLivro.Id = txtId.Text;

            operacoesLivro.Deletar_Livro();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            operacoesLivro.Titulo = txtTitulo.Text;
            operacoesLivro.Isbn = txtIsbn.Text;
            operacoesLivro.Data = txtData.Text;
            operacoesLivro.Autor = txtAutor.Text;
            operacoesLivro.Sinopse = txtSinopse.Text;
            operacoesLivro.Editora = cbxEditora.SelectedIndex;
            operacoesLivro.Tipo = cbxTipo.SelectedIndex;
            operacoesLivro.Preco = txtPreco.Text;
            operacoesLivro.Estoque = txtEstoque.Text;

            operacoesLivro.limpar_campos();
        }
    }
}
