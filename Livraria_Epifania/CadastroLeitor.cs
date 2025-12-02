using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.DirectoryServices.ActiveDirectory;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Livraria_Epifania
{
    public partial class CadastroLeitor : Form
    {
        public CadastroLeitor()
        {
            InitializeComponent();
        }
        OperacoesLeitor operacoesLeitor = new OperacoesLeitor();
        private void CadastroLeitor_Load(object sender, EventArgs e)
        {

        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            {
                CadastroLivro CadastroLivro = new CadastroLivro();
                CadastroLivro.Show(); // Abre o novo formulário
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

        private void button2_Click(object sender, EventArgs e)
        {
            {
                TelaCriar TelaCriar = new TelaCriar();
                TelaCriar.Show(); // Abre o novo formulário
                this.Hide();           // Oculta o formulário atual (Form1)
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

        private void button1_Click(object sender, EventArgs e)
        {
            operacoesLeitor.Nome = txtNome.Text;
            operacoesLeitor.Email = txtEmail.Text;
            operacoesLeitor.Senha = txtSenha.Text;
            operacoesLeitor.Telefone = txtTelefone.Text;
            operacoesLeitor.Cpf = txtCpf.Text;
            operacoesLeitor.Estado = cbxEstado.SelectedIndex;
            operacoesLeitor.Bairro = txtBairro.Text;
            operacoesLeitor.Cidade = txtCidade.Text;
            operacoesLeitor.Rua = txtRua.Text;
            operacoesLeitor.NumeroCasa = txtNumeroCasa.Text;
            operacoesLeitor.Complemento = txtComplemento.Text;

            operacoesLeitor.insert_Leitor();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            operacoesLeitor.Nome = txtNome.Text;
            operacoesLeitor.Email = txtEmail.Text;
            operacoesLeitor.Senha = txtSenha.Text;
            operacoesLeitor.Telefone = txtTelefone.Text;
            operacoesLeitor.Cpf = txtCpf.Text;
            operacoesLeitor.Estado = cbxEstado.SelectedIndex;
            operacoesLeitor.Bairro = txtBairro.Text;
            operacoesLeitor.Cidade = txtCidade.Text;
            operacoesLeitor.Rua = txtRua.Text;
            operacoesLeitor.NumeroCasa = txtNumeroCasa.Text;
            operacoesLeitor.Complemento = txtComplemento.Text;

            operacoesLeitor.Delete_Leitor();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            operacoesLeitor.Nome = txtNome.Text;
            operacoesLeitor.Email = txtEmail.Text;
            operacoesLeitor.Senha = txtSenha.Text;
            operacoesLeitor.Telefone = txtTelefone.Text;
            operacoesLeitor.Cpf = txtCpf.Text;
            operacoesLeitor.Estado = cbxEstado.SelectedIndex;
            operacoesLeitor.Bairro = txtBairro.Text;
            operacoesLeitor.Cidade = txtCidade.Text;
            operacoesLeitor.Rua = txtRua.Text;
            operacoesLeitor.NumeroCasa = txtNumeroCasa.Text;
            operacoesLeitor.Complemento = txtComplemento.Text;

            operacoesLeitor.limpar_campos();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            operacoesLeitor.Nome = txtNome.Text;
            operacoesLeitor.Email = txtEmail.Text;
            operacoesLeitor.Senha = txtSenha.Text;
            operacoesLeitor.Telefone = txtTelefone.Text;
            operacoesLeitor.Cpf = txtCpf.Text;
            operacoesLeitor.Estado = cbxEstado.SelectedIndex;
            operacoesLeitor.Bairro = txtBairro.Text;
            operacoesLeitor.Cidade = txtCidade.Text;
            operacoesLeitor.Rua = txtRua.Text;
            operacoesLeitor.NumeroCasa = txtNumeroCasa.Text;
            operacoesLeitor.Complemento = txtComplemento.Text;

            operacoesLeitor.c();
        }
    }
}
