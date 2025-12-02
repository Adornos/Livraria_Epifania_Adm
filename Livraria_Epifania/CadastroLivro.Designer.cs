namespace Livraria_Epifania
{
    partial class CadastroLivro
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CadastroLivro));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            dataGridView1 = new DataGridView();
            label6 = new Label();
            txtTitulo = new TextBox();
            txtAutor = new TextBox();
            label7 = new Label();
            label8 = new Label();
            txtIsbn = new TextBox();
            lbl = new Label();
            txtPreco = new TextBox();
            label10 = new Label();
            label11 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            linkLabel1 = new LinkLabel();
            cbxCategoria = new ComboBox();
            cbxEditora = new ComboBox();
            label15 = new Label();
            cbxTipo = new ComboBox();
            label16 = new Label();
            label17 = new Label();
            txtData = new TextBox();
            label9 = new Label();
            label18 = new Label();
            txtSinopse = new TextBox();
            label19 = new Label();
            txtId = new TextBox();
            label20 = new Label();
            txtEstoque = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkRed;
            label1.Location = new Point(310, 43);
            label1.Name = "label1";
            label1.Size = new Size(91, 31);
            label1.TabIndex = 0;
            label1.Text = "Livros";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Palatino Linotype", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkRed;
            label2.Location = new Point(422, 34);
            label2.Name = "label2";
            label2.Size = new Size(28, 44);
            label2.TabIndex = 1;
            label2.Text = "/";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkRed;
            label3.Location = new Point(471, 43);
            label3.Name = "label3";
            label3.Size = new Size(110, 31);
            label3.TabIndex = 2;
            label3.Text = "Leitores";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Palatino Linotype", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DarkRed;
            label4.Location = new Point(609, 34);
            label4.Name = "label4";
            label4.Size = new Size(28, 44);
            label4.TabIndex = 3;
            label4.Text = "/";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DarkRed;
            label5.Location = new Point(664, 43);
            label5.Name = "label5";
            label5.Size = new Size(115, 31);
            label5.TabIndex = 4;
            label5.Text = "Editoras";
            label5.Click += label5_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.MenuBar;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(30, 131);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(637, 571);
            dataGridView1.TabIndex = 5;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ControlLightLight;
            label6.Location = new Point(738, 128);
            label6.Name = "label6";
            label6.Size = new Size(79, 15);
            label6.TabIndex = 6;
            label6.Text = "Nome do livro:";
            label6.Click += label6_Click;
            // 
            // txtTitulo
            // 
            txtTitulo.BackColor = SystemColors.MenuBar;
            txtTitulo.Location = new Point(710, 158);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(581, 23);
            txtTitulo.TabIndex = 7;
            txtTitulo.TextChanged += txtTitulo_TextChanged;
            // 
            // txtAutor
            // 
            txtAutor.BackColor = SystemColors.MenuBar;
            txtAutor.Location = new Point(710, 227);
            txtAutor.Name = "txtAutor";
            txtAutor.Size = new Size(581, 23);
            txtAutor.TabIndex = 9;
            txtAutor.TextChanged += txtAutor_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ControlLightLight;
            label7.Location = new Point(738, 197);
            label7.Name = "label7";
            label7.Size = new Size(82, 15);
            label7.TabIndex = 8;
            label7.Text = "Nome do autor:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.ControlLightLight;
            label8.Location = new Point(738, 275);
            label8.Name = "label8";
            label8.Size = new Size(89, 15);
            label8.TabIndex = 10;
            label8.Text = "Nome da editora:";
            // 
            // txtIsbn
            // 
            txtIsbn.BackColor = SystemColors.MenuBar;
            txtIsbn.Location = new Point(710, 523);
            txtIsbn.Name = "txtIsbn";
            txtIsbn.Size = new Size(581, 23);
            txtIsbn.TabIndex = 17;
            // 
            // lbl
            // 
            lbl.AutoSize = true;
            lbl.BackColor = Color.Transparent;
            lbl.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl.ForeColor = SystemColors.ControlLightLight;
            lbl.Location = new Point(738, 493);
            lbl.Name = "lbl";
            lbl.Size = new Size(77, 15);
            lbl.TabIndex = 16;
            lbl.Text = "ISBN do livro:";
            // 
            // txtPreco
            // 
            txtPreco.BackColor = SystemColors.MenuBar;
            txtPreco.Location = new Point(895, 445);
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(124, 23);
            txtPreco.TabIndex = 15;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.ForeColor = SystemColors.ControlLightLight;
            label10.Location = new Point(895, 415);
            label10.Name = "label10";
            label10.Size = new Size(77, 15);
            label10.TabIndex = 14;
            label10.Text = "Preço do livro:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.Transparent;
            label11.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.ForeColor = SystemColors.ControlLightLight;
            label11.Location = new Point(738, 346);
            label11.Name = "label11";
            label11.Size = new Size(60, 15);
            label11.TabIndex = 12;
            label11.Text = "Categorias:";
            // 
            // button1
            // 
            button1.BackColor = Color.DarkRed;
            button1.ForeColor = Color.Snow;
            button1.Location = new Point(710, 660);
            button1.Name = "button1";
            button1.Size = new Size(220, 42);
            button1.TabIndex = 18;
            button1.Text = "Salvar/Atualizar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.DarkRed;
            button2.BackgroundImage = (Image)resources.GetObject("button2.BackgroundImage");
            button2.BackgroundImageLayout = ImageLayout.Center;
            button2.ForeColor = Color.DarkRed;
            button2.Location = new Point(30, 25);
            button2.Name = "button2";
            button2.Size = new Size(61, 49);
            button2.TabIndex = 19;
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.DarkRed;
            button3.BackgroundImage = (Image)resources.GetObject("button3.BackgroundImage");
            button3.BackgroundImageLayout = ImageLayout.Center;
            button3.ForeColor = Color.DarkRed;
            button3.Location = new Point(960, 655);
            button3.Name = "button3";
            button3.Size = new Size(57, 53);
            button3.TabIndex = 20;
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.DarkRed;
            button4.BackgroundImage = (Image)resources.GetObject("button4.BackgroundImage");
            button4.ForeColor = Color.DarkRed;
            button4.Location = new Point(1032, 655);
            button4.Name = "button4";
            button4.Size = new Size(57, 53);
            button4.TabIndex = 21;
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.DarkRed;
            button5.BackgroundImage = (Image)resources.GetObject("button5.BackgroundImage");
            button5.ForeColor = Color.DarkRed;
            button5.Location = new Point(1105, 655);
            button5.Name = "button5";
            button5.Size = new Size(57, 53);
            button5.TabIndex = 22;
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.Transparent;
            label12.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.ForeColor = SystemColors.ControlLightLight;
            label12.Location = new Point(960, 711);
            label12.Name = "label12";
            label12.Size = new Size(39, 15);
            label12.TabIndex = 24;
            label12.Text = "deletar";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.BackColor = Color.Transparent;
            label13.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.ForeColor = SystemColors.ControlLightLight;
            label13.Location = new Point(1032, 711);
            label13.Name = "label13";
            label13.Size = new Size(42, 15);
            label13.TabIndex = 25;
            label13.Text = "Limpar";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.BackColor = Color.Transparent;
            label14.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label14.ForeColor = SystemColors.ControlLightLight;
            label14.Location = new Point(1105, 711);
            label14.Name = "label14";
            label14.Size = new Size(54, 15);
            label14.TabIndex = 26;
            label14.Text = "Consultar";
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.BackColor = Color.Transparent;
            linkLabel1.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            linkLabel1.LinkColor = Color.DarkRed;
            linkLabel1.Location = new Point(310, 43);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(91, 31);
            linkLabel1.TabIndex = 27;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Livros";
            // 
            // cbxCategoria
            // 
            cbxCategoria.FormattingEnabled = true;
            cbxCategoria.Items.AddRange(new object[] { "Desconhecida", "Editora Aurora", "Editora Solaris", "Editora Horizonte", "Editora Estelar", "Editora Mar Aberto", "Editora Atlas", "Editora Olimpo", "Editora Boreal", "Editora Prisma", "Editora Luminosa", "Companhia das Letras", "HarperCollins Brasil", "Editora Intrínseca", "Editora Rocco", "Editora Record", "Grupo Editorial Pensamento", "Editora Aleph", "DarkSide Books", "Editora Sextante", "Globo Livros", "Editora Zahar", "Novatec Editora", "Pearson Educação", "Oxford University Press", "Cambridge University Press", "Penguin Books", "Penguin Random House", "Scholastic Press", "Simon & Schuster", "Macmillan Publishers", "Editora História Viva", "Editora Memória Mundial", "Editora Horizonte Literário", "Editora Nova Contemporânea", "Editora Guerras & Vozes" });
            cbxCategoria.Location = new Point(710, 377);
            cbxCategoria.Name = "cbxCategoria";
            cbxCategoria.Size = new Size(581, 23);
            cbxCategoria.TabIndex = 28;
            // 
            // cbxEditora
            // 
            cbxEditora.FormattingEnabled = true;
            cbxEditora.Items.AddRange(new object[] { "Desconhecida", "Editora Aurora", "Editora Solaris", "Editora Horizonte", "Editora Estelar", "Editora Mar Aberto", "Editora Atlas", "Editora Olimpo", "Editora Boreal", "Editora Prisma", "Editora Luminosa", "Companhia das Letras", "HarperCollins Brasil", "Editora Intrínseca", "Editora Rocco", "Editora Record", "Grupo Editorial Pensamento", "Editora Aleph", "DarkSide Books", "Editora Sextante", "Globo Livros", "Editora Zahar", "Novatec Editora", "Pearson Educação", "Oxford University Press", "Cambridge University Press", "Penguin Books", "Penguin Random House", "Scholastic Press", "Simon & Schuster", "Macmillan Publishers", "Editora História Viva", "Editora Memória Mundial", "Editora Horizonte Literário", "Editora Nova Contemporânea", "Editora Guerras & Vozes" });
            cbxEditora.Location = new Point(710, 308);
            cbxEditora.Name = "cbxEditora";
            cbxEditora.Size = new Size(581, 23);
            cbxEditora.TabIndex = 29;
            cbxEditora.SelectedIndexChanged += cbxEditora_SelectedIndexChanged_1;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.BackColor = Color.Transparent;
            label15.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label15.ForeColor = SystemColors.ControlLightLight;
            label15.Location = new Point(724, 415);
            label15.Name = "label15";
            label15.Size = new Size(74, 15);
            label15.TabIndex = 30;
            label15.Text = "Tipo do livro:";
            // 
            // cbxTipo
            // 
            cbxTipo.FormattingEnabled = true;
            cbxTipo.Items.AddRange(new object[] { "Capa dura", "Brochura" });
            cbxTipo.Location = new Point(710, 445);
            cbxTipo.Name = "cbxTipo";
            cbxTipo.Size = new Size(160, 23);
            cbxTipo.TabIndex = 31;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.BackColor = Color.Transparent;
            label16.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.ForeColor = Color.DarkRed;
            label16.Location = new Point(861, 43);
            label16.Name = "label16";
            label16.Size = new Size(122, 31);
            label16.TabIndex = 33;
            label16.Text = "Compras";
            label16.Click += label16_Click;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.BackColor = Color.Transparent;
            label17.Font = new Font("Palatino Linotype", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label17.ForeColor = Color.DarkRed;
            label17.Location = new Point(806, 34);
            label17.Name = "label17";
            label17.Size = new Size(28, 44);
            label17.TabIndex = 32;
            label17.Text = "/";
            // 
            // txtData
            // 
            txtData.BackColor = SystemColors.MenuBar;
            txtData.Location = new Point(1178, 445);
            txtData.Name = "txtData";
            txtData.Size = new Size(113, 23);
            txtData.TabIndex = 34;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = SystemColors.ControlLightLight;
            label9.Location = new Point(1178, 415);
            label9.Name = "label9";
            label9.Size = new Size(101, 15);
            label9.TabIndex = 35;
            label9.Text = "Data de publicação:";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.BackColor = Color.Transparent;
            label18.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label18.ForeColor = SystemColors.ControlLightLight;
            label18.Location = new Point(738, 569);
            label18.Name = "label18";
            label18.Size = new Size(88, 15);
            label18.TabIndex = 36;
            label18.Text = "Sinópse do livro:";
            // 
            // txtSinopse
            // 
            txtSinopse.Location = new Point(710, 603);
            txtSinopse.Name = "txtSinopse";
            txtSinopse.Size = new Size(581, 23);
            txtSinopse.TabIndex = 37;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.BackColor = Color.Transparent;
            label19.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label19.ForeColor = SystemColors.ControlLightLight;
            label19.Location = new Point(1190, 649);
            label19.Name = "label19";
            label19.Size = new Size(23, 15);
            label19.TabIndex = 39;
            label19.Text = "ID:";
            // 
            // txtId
            // 
            txtId.BackColor = SystemColors.MenuBar;
            txtId.Location = new Point(1190, 679);
            txtId.Name = "txtId";
            txtId.Size = new Size(101, 23);
            txtId.TabIndex = 38;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.BackColor = Color.Transparent;
            label20.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label20.ForeColor = SystemColors.ControlLightLight;
            label20.Location = new Point(1024, 415);
            label20.Name = "label20";
            label20.Size = new Size(122, 15);
            label20.TabIndex = 41;
            label20.Text = "Quantidade em estoque:";
            // 
            // txtEstoque
            // 
            txtEstoque.BackColor = SystemColors.MenuBar;
            txtEstoque.Location = new Point(1046, 445);
            txtEstoque.Name = "txtEstoque";
            txtEstoque.Size = new Size(113, 23);
            txtEstoque.TabIndex = 40;
            // 
            // CadastroLivro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1396, 738);
            Controls.Add(label20);
            Controls.Add(txtEstoque);
            Controls.Add(label19);
            Controls.Add(txtId);
            Controls.Add(txtSinopse);
            Controls.Add(label18);
            Controls.Add(label9);
            Controls.Add(txtData);
            Controls.Add(label16);
            Controls.Add(label17);
            Controls.Add(cbxTipo);
            Controls.Add(label15);
            Controls.Add(cbxEditora);
            Controls.Add(cbxCategoria);
            Controls.Add(linkLabel1);
            Controls.Add(label14);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(txtIsbn);
            Controls.Add(lbl);
            Controls.Add(txtPreco);
            Controls.Add(label10);
            Controls.Add(label11);
            Controls.Add(label8);
            Controls.Add(txtAutor);
            Controls.Add(label7);
            Controls.Add(txtTitulo);
            Controls.Add(label6);
            Controls.Add(dataGridView1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "CadastroLivro";
            Text = "CadastroLivro";
            Load += CadastroLivro_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private DataGridView dataGridView1;
        private Label label6;
        private TextBox txtTitulo;
        private TextBox txtAutor;
        private Label label7;
        private Label label8;
        private TextBox txtIsbn;
        private Label lbl;
        private TextBox txtPreco;
        private Label label10;
        private Label label11;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Label label12;
        private Label label13;
        private Label label14;
        private LinkLabel linkLabel1;
        private ComboBox cbxCategoria;
        private ComboBox cbxEditora;
        private Label label15;
        private ComboBox cbxTipo;
        private Label label16;
        private Label label17;
        private TextBox txtData;
        private Label label9;
        private Label label18;
        private TextBox txtSinopse;
        private Label label19;
        private TextBox txtId;
        private Label label20;
        private TextBox txtEstoque;
    }
}