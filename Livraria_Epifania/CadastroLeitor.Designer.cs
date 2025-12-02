namespace Livraria_Epifania
{
    partial class CadastroLeitor
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CadastroLeitor));
            label16 = new Label();
            label17 = new Label();
            cbxEstado = new ComboBox();
            linkLabel1 = new LinkLabel();
            label14 = new Label();
            label13 = new Label();
            label12 = new Label();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            txtTelefone = new TextBox();
            label9 = new Label();
            txtCpf = new TextBox();
            label10 = new Label();
            label11 = new Label();
            label8 = new Label();
            txtEmail = new TextBox();
            label7 = new Label();
            txtNome = new TextBox();
            label6 = new Label();
            dataGridView1 = new DataGridView();
            label5 = new Label();
            label4 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtNumeroCasa = new TextBox();
            txtBairro = new TextBox();
            label3 = new Label();
            txtRua = new TextBox();
            label18 = new Label();
            txtComplemento = new TextBox();
            label19 = new Label();
            txtSenha = new TextBox();
            label15 = new Label();
            txtCidade = new TextBox();
            label20 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.BackColor = Color.Transparent;
            label16.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.ForeColor = Color.DarkRed;
            label16.Location = new Point(880, 47);
            label16.Name = "label16";
            label16.Size = new Size(122, 31);
            label16.TabIndex = 64;
            label16.Text = "Compras";
            label16.Click += label16_Click;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.BackColor = Color.Transparent;
            label17.Font = new Font("Palatino Linotype", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label17.ForeColor = Color.DarkRed;
            label17.Location = new Point(825, 38);
            label17.Name = "label17";
            label17.Size = new Size(28, 44);
            label17.TabIndex = 63;
            label17.Text = "/";
            // 
            // cbxEstado
            // 
            cbxEstado.FormattingEnabled = true;
            cbxEstado.Items.AddRange(new object[] { "Acre", "Alagoas", "Amapá", "Amazonas", "Bahia", "Ceará", "Distrito Federal", "Espírito Santo", "Goiás", "Maranhão", "Mato Grosso", "Mato Grosso do Sul", "Minas Gerais", "Pará", "Paraíba", "Paraná", "Pernambuco", "Piauí", "Rio de Janeiro", "Rio Grande do Norte", "Rio Grande do Sul", "Rondônia", "Roraima", "Santa Catarina", "São Paulo", "Sergipe", "Tocantins" });
            cbxEstado.Location = new Point(729, 307);
            cbxEstado.Name = "cbxEstado";
            cbxEstado.Size = new Size(170, 23);
            cbxEstado.TabIndex = 60;
            cbxEstado.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.BackColor = Color.Transparent;
            linkLabel1.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            linkLabel1.LinkColor = Color.DarkRed;
            linkLabel1.Location = new Point(484, 47);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(110, 31);
            linkLabel1.TabIndex = 58;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Leitores";
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.BackColor = Color.Transparent;
            label14.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label14.ForeColor = SystemColors.ControlLightLight;
            label14.Location = new Point(1124, 679);
            label14.Name = "label14";
            label14.Size = new Size(54, 15);
            label14.TabIndex = 57;
            label14.Text = "Consultar";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.BackColor = Color.Transparent;
            label13.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.ForeColor = SystemColors.ControlLightLight;
            label13.Location = new Point(1051, 682);
            label13.Name = "label13";
            label13.Size = new Size(42, 15);
            label13.TabIndex = 56;
            label13.Text = "Limpar";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.Transparent;
            label12.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.ForeColor = SystemColors.ControlLightLight;
            label12.Location = new Point(979, 679);
            label12.Name = "label12";
            label12.Size = new Size(42, 15);
            label12.TabIndex = 55;
            label12.Text = "Deletar";
            // 
            // button5
            // 
            button5.BackColor = Color.DarkRed;
            button5.BackgroundImage = (Image)resources.GetObject("button5.BackgroundImage");
            button5.ForeColor = Color.DarkRed;
            button5.Location = new Point(1124, 626);
            button5.Name = "button5";
            button5.Size = new Size(57, 53);
            button5.TabIndex = 54;
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.DarkRed;
            button4.BackgroundImage = (Image)resources.GetObject("button4.BackgroundImage");
            button4.ForeColor = Color.DarkRed;
            button4.Location = new Point(1051, 626);
            button4.Name = "button4";
            button4.Size = new Size(57, 53);
            button4.TabIndex = 53;
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.DarkRed;
            button3.BackgroundImage = (Image)resources.GetObject("button3.BackgroundImage");
            button3.BackgroundImageLayout = ImageLayout.Center;
            button3.ForeColor = Color.DarkRed;
            button3.Location = new Point(979, 626);
            button3.Name = "button3";
            button3.Size = new Size(57, 53);
            button3.TabIndex = 52;
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.DarkRed;
            button2.BackgroundImage = (Image)resources.GetObject("button2.BackgroundImage");
            button2.BackgroundImageLayout = ImageLayout.Center;
            button2.ForeColor = Color.DarkRed;
            button2.Location = new Point(49, 29);
            button2.Name = "button2";
            button2.Size = new Size(61, 49);
            button2.TabIndex = 51;
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.DarkRed;
            button1.ForeColor = Color.Snow;
            button1.Location = new Point(729, 631);
            button1.Name = "button1";
            button1.Size = new Size(220, 42);
            button1.TabIndex = 50;
            button1.Text = "Salvar/Atualizar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // txtTelefone
            // 
            txtTelefone.BackColor = SystemColors.MenuBar;
            txtTelefone.Location = new Point(729, 522);
            txtTelefone.Name = "txtTelefone";
            txtTelefone.Size = new Size(581, 23);
            txtTelefone.TabIndex = 49;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = SystemColors.ControlLightLight;
            label9.Location = new Point(757, 492);
            label9.Name = "label9";
            label9.Size = new Size(104, 15);
            label9.TabIndex = 48;
            label9.Text = "Número de telefone:";
            // 
            // txtCpf
            // 
            txtCpf.BackColor = SystemColors.MenuBar;
            txtCpf.Location = new Point(729, 444);
            txtCpf.Name = "txtCpf";
            txtCpf.Size = new Size(581, 23);
            txtCpf.TabIndex = 47;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.ForeColor = SystemColors.ControlLightLight;
            label10.Location = new Point(757, 414);
            label10.Name = "label10";
            label10.Size = new Size(29, 15);
            label10.TabIndex = 46;
            label10.Text = "Cpf:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.Transparent;
            label11.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.ForeColor = SystemColors.ControlLightLight;
            label11.Location = new Point(941, 355);
            label11.Name = "label11";
            label11.Size = new Size(86, 15);
            label11.TabIndex = 45;
            label11.Text = "Número da casa:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.ControlLightLight;
            label8.Location = new Point(757, 274);
            label8.Name = "label8";
            label8.Size = new Size(115, 15);
            label8.TabIndex = 44;
            label8.Text = "Endereço para entrega:";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = SystemColors.MenuBar;
            txtEmail.Location = new Point(729, 226);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(581, 23);
            txtEmail.TabIndex = 43;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ControlLightLight;
            label7.Location = new Point(757, 196);
            label7.Name = "label7";
            label7.Size = new Size(37, 15);
            label7.TabIndex = 42;
            label7.Text = "Email:";
            // 
            // txtNome
            // 
            txtNome.BackColor = SystemColors.MenuBar;
            txtNome.Location = new Point(729, 157);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(581, 23);
            txtNome.TabIndex = 41;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ControlLightLight;
            label6.Location = new Point(757, 127);
            label6.Name = "label6";
            label6.Size = new Size(92, 15);
            label6.TabIndex = 40;
            label6.Text = "Nome do usuário:";
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.MenuBar;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(49, 135);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(584, 559);
            dataGridView1.TabIndex = 39;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DarkRed;
            label5.Location = new Point(683, 47);
            label5.Name = "label5";
            label5.Size = new Size(115, 31);
            label5.TabIndex = 38;
            label5.Text = "Editoras";
            label5.Click += label5_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Palatino Linotype", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DarkRed;
            label4.Location = new Point(628, 38);
            label4.Name = "label4";
            label4.Size = new Size(28, 44);
            label4.TabIndex = 37;
            label4.Text = "/";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Palatino Linotype", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkRed;
            label2.Location = new Point(441, 38);
            label2.Name = "label2";
            label2.Size = new Size(28, 44);
            label2.TabIndex = 35;
            label2.Text = "/";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkRed;
            label1.Location = new Point(329, 47);
            label1.Name = "label1";
            label1.Size = new Size(91, 31);
            label1.TabIndex = 34;
            label1.Text = "Livros";
            label1.Click += label1_Click;
            // 
            // txtNumeroCasa
            // 
            txtNumeroCasa.BackColor = SystemColors.MenuBar;
            txtNumeroCasa.Location = new Point(941, 373);
            txtNumeroCasa.Name = "txtNumeroCasa";
            txtNumeroCasa.Size = new Size(124, 23);
            txtNumeroCasa.TabIndex = 67;
            // 
            // txtBairro
            // 
            txtBairro.BackColor = SystemColors.MenuBar;
            txtBairro.Location = new Point(913, 307);
            txtBairro.Name = "txtBairro";
            txtBairro.Size = new Size(195, 23);
            txtBairro.TabIndex = 69;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlLightLight;
            label3.Location = new Point(941, 279);
            label3.Name = "label3";
            label3.Size = new Size(40, 15);
            label3.TabIndex = 68;
            label3.Text = "Bairro:";
            // 
            // txtRua
            // 
            txtRua.BackColor = SystemColors.MenuBar;
            txtRua.Location = new Point(1124, 307);
            txtRua.Name = "txtRua";
            txtRua.Size = new Size(186, 23);
            txtRua.TabIndex = 71;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.BackColor = Color.Transparent;
            label18.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label18.ForeColor = SystemColors.ControlLightLight;
            label18.Location = new Point(1143, 279);
            label18.Name = "label18";
            label18.Size = new Size(29, 15);
            label18.TabIndex = 70;
            label18.Text = "Rua:";
            // 
            // txtComplemento
            // 
            txtComplemento.BackColor = SystemColors.MenuBar;
            txtComplemento.Location = new Point(1086, 373);
            txtComplemento.Name = "txtComplemento";
            txtComplemento.Size = new Size(224, 23);
            txtComplemento.TabIndex = 73;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.BackColor = Color.Transparent;
            label19.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label19.ForeColor = SystemColors.ControlLightLight;
            label19.Location = new Point(1107, 355);
            label19.Name = "label19";
            label19.Size = new Size(197, 15);
            label19.TabIndex = 72;
            label19.Text = "Informação adicional (ponto d ref,etc...)";
            label19.Click += label19_Click;
            // 
            // txtSenha
            // 
            txtSenha.BackColor = SystemColors.MenuBar;
            txtSenha.Location = new Point(729, 588);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(581, 23);
            txtSenha.TabIndex = 75;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.BackColor = Color.Transparent;
            label15.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label15.ForeColor = SystemColors.ControlLightLight;
            label15.Location = new Point(757, 558);
            label15.Name = "label15";
            label15.Size = new Size(38, 15);
            label15.TabIndex = 74;
            label15.Text = "Senha:";
            // 
            // txtCidade
            // 
            txtCidade.BackColor = SystemColors.MenuBar;
            txtCidade.Location = new Point(729, 373);
            txtCidade.Name = "txtCidade";
            txtCidade.Size = new Size(192, 23);
            txtCidade.TabIndex = 77;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.BackColor = Color.Transparent;
            label20.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label20.ForeColor = SystemColors.ControlLightLight;
            label20.Location = new Point(729, 355);
            label20.Name = "label20";
            label20.Size = new Size(43, 15);
            label20.TabIndex = 76;
            label20.Text = "Cidade:";
            // 
            // CadastroLeitor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1394, 737);
            Controls.Add(txtCidade);
            Controls.Add(label20);
            Controls.Add(txtSenha);
            Controls.Add(label15);
            Controls.Add(txtComplemento);
            Controls.Add(label19);
            Controls.Add(txtRua);
            Controls.Add(label18);
            Controls.Add(txtBairro);
            Controls.Add(label3);
            Controls.Add(txtNumeroCasa);
            Controls.Add(label16);
            Controls.Add(label17);
            Controls.Add(cbxEstado);
            Controls.Add(linkLabel1);
            Controls.Add(label14);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(txtTelefone);
            Controls.Add(label9);
            Controls.Add(txtCpf);
            Controls.Add(label10);
            Controls.Add(label11);
            Controls.Add(label8);
            Controls.Add(txtEmail);
            Controls.Add(label7);
            Controls.Add(txtNome);
            Controls.Add(label6);
            Controls.Add(dataGridView1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "CadastroLeitor";
            Text = "CadastroLeitor";
            Load += CadastroLeitor_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label16;
        private Label label17;
        private ComboBox cbxEstado;
        private LinkLabel linkLabel1;
        private Label label14;
        private Label label13;
        private Label label12;
        private Button button5;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button button1;
        private TextBox txtTelefone;
        private Label label9;
        private TextBox txtCpf;
        private Label label10;
        private Label label11;
        private Label label8;
        private TextBox txtEmail;
        private Label label7;
        private TextBox txtNome;
        private Label label6;
        private DataGridView dataGridView1;
        private Label label5;
        private Label label4;
        private Label label2;
        private Label label1;
        private TextBox txtNumeroCasa;
        private TextBox txtBairro;
        private Label label3;
        private TextBox txtRua;
        private Label label18;
        private TextBox txtComplemento;
        private Label label19;
        private TextBox txtSenha;
        private Label label15;
        private TextBox txtCidade;
        private Label label20;
    }
}