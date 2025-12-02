using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Livraria_Epifania
{
    public partial class Compras : Form
    {
        public Compras()
        {
            InitializeComponent();
        }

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

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            {
                CadastroEditora CadastroEditora = new CadastroEditora();
                CadastroEditora.Show(); // Abre o novo formulário
                this.Hide();           // Oculta o formulário atual (Form1)
            }
        }

        private void label14_Click(object sender, EventArgs e)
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
    }
}
