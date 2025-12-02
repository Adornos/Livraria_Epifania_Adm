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
    public partial class TelaLogin : Form
    {
        public TelaLogin()
        {
            InitializeComponent();
        }

        private void TelaLogin_Load(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            {
                TelaCriar TelaCriar = new TelaCriar();
                TelaCriar.Show(); // Abre o novo formulário
                this.Hide();           // Oculta o formulário atual (Form1)
            }
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Um código de verificação foi enviado em seu email.", "Verificação de email", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
