namespace Livraria_Epifania
{
    partial class Index
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Index));
            Home_Title = new PictureBox();
            href_Editora = new LinkLabel();
            href_Livros = new LinkLabel();
            href_Usuarios = new LinkLabel();
            header = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel_Acoes = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            labelId = new Label();
            InputId = new TextBox();
            label1 = new Label();
            Input1 = new TextBox();
            label2 = new Label();
            Input2 = new TextBox();
            label3 = new Label();
            Input3 = new TextBox();
            label4 = new Label();
            Input4 = new TextBox();
            label5 = new Label();
            Input5 = new TextBox();
            label10 = new Label();
            textBox1 = new TextBox();
            label7 = new Label();
            Input7 = new ComboBox();
            label11 = new Label();
            textBox2 = new TextBox();
            label12 = new Label();
            textBox3 = new TextBox();
            label6 = new Label();
            Input6 = new TextBox();
            label8 = new Label();
            Input8 = new ComboBox();
            label13 = new Label();
            textBox4 = new TextBox();
            label9 = new Label();
            comboBox1 = new ComboBox();
            Label_Title = new Label();
            btn_Confirmar = new Button();
            btn_Deletar = new Button();
            btn_Consultar = new Button();
            btn_Limpar = new Button();
            dataGridView = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)Home_Title).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            panel_Acoes.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // Home_Title
            // 
            Home_Title.BackColor = Color.White;
            Home_Title.BackgroundImage = (Image)resources.GetObject("Home_Title.BackgroundImage");
            Home_Title.BackgroundImageLayout = ImageLayout.Zoom;
            Home_Title.Location = new Point(16, 20);
            Home_Title.Name = "Home_Title";
            Home_Title.Size = new Size(161, 65);
            Home_Title.TabIndex = 0;
            Home_Title.TabStop = false;
            // 
            // href_Editora
            // 
            href_Editora.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            href_Editora.AutoSize = true;
            href_Editora.BackColor = Color.White;
            href_Editora.Font = new Font("Segoe UI", 9F);
            href_Editora.LinkColor = Color.Black;
            href_Editora.Location = new Point(889, 45);
            href_Editora.Name = "href_Editora";
            href_Editora.Size = new Size(44, 15);
            href_Editora.TabIndex = 1;
            href_Editora.TabStop = true;
            href_Editora.Text = "Editora";
            href_Editora.LinkClicked += href_Editora_Click;
            // 
            // href_Livros
            // 
            href_Livros.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            href_Livros.AutoSize = true;
            href_Livros.BackColor = Color.White;
            href_Livros.Font = new Font("Segoe UI", 9F);
            href_Livros.LinkColor = Color.Black;
            href_Livros.Location = new Point(939, 45);
            href_Livros.Name = "href_Livros";
            href_Livros.Size = new Size(38, 15);
            href_Livros.TabIndex = 2;
            href_Livros.TabStop = true;
            href_Livros.Text = "Livros";
            href_Livros.LinkClicked += href_Livros_Click;
            // 
            // href_Usuarios
            // 
            href_Usuarios.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            href_Usuarios.AutoSize = true;
            href_Usuarios.BackColor = Color.White;
            href_Usuarios.Font = new Font("Segoe UI", 9F);
            href_Usuarios.LinkColor = Color.Black;
            href_Usuarios.Location = new Point(982, 45);
            href_Usuarios.Margin = new Padding(3, 0, 19, 0);
            href_Usuarios.Name = "href_Usuarios";
            href_Usuarios.Size = new Size(52, 15);
            href_Usuarios.TabIndex = 3;
            href_Usuarios.TabStop = true;
            href_Usuarios.Text = "Usuários";
            href_Usuarios.LinkClicked += href_Usuarios_Click;
            // 
            // header
            // 
            header.AutoSize = true;
            header.BackColor = Color.White;
            header.BackgroundImageLayout = ImageLayout.Zoom;
            header.BorderStyle = BorderStyle.FixedSingle;
            header.Location = new Point(-1, -1);
            header.Name = "header";
            header.Size = new Size(1366, 108);
            header.TabIndex = 0;
            header.Paint += header_Paint;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.BackColor = Color.White;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 417F));
            tableLayoutPanel1.Controls.Add(panel_Acoes, 1, 0);
            tableLayoutPanel1.Controls.Add(dataGridView, 0, 0);
            tableLayoutPanel1.Location = new Point(16, 111);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1034, 670);
            tableLayoutPanel1.TabIndex = 5;
            // 
            // panel_Acoes
            // 
            panel_Acoes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel_Acoes.Controls.Add(flowLayoutPanel1);
            panel_Acoes.Controls.Add(Label_Title);
            panel_Acoes.Controls.Add(btn_Confirmar);
            panel_Acoes.Controls.Add(btn_Deletar);
            panel_Acoes.Controls.Add(btn_Consultar);
            panel_Acoes.Controls.Add(btn_Limpar);
            panel_Acoes.Location = new Point(620, 3);
            panel_Acoes.Name = "panel_Acoes";
            panel_Acoes.Size = new Size(411, 664);
            panel_Acoes.TabIndex = 1;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(labelId);
            flowLayoutPanel1.Controls.Add(InputId);
            flowLayoutPanel1.Controls.Add(label1);
            flowLayoutPanel1.Controls.Add(Input1);
            flowLayoutPanel1.Controls.Add(label2);
            flowLayoutPanel1.Controls.Add(Input2);
            flowLayoutPanel1.Controls.Add(label3);
            flowLayoutPanel1.Controls.Add(Input3);
            flowLayoutPanel1.Controls.Add(label4);
            flowLayoutPanel1.Controls.Add(Input4);
            flowLayoutPanel1.Controls.Add(label5);
            flowLayoutPanel1.Controls.Add(Input5);
            flowLayoutPanel1.Controls.Add(label10);
            flowLayoutPanel1.Controls.Add(textBox1);
            flowLayoutPanel1.Controls.Add(label7);
            flowLayoutPanel1.Controls.Add(Input7);
            flowLayoutPanel1.Controls.Add(label11);
            flowLayoutPanel1.Controls.Add(textBox2);
            flowLayoutPanel1.Controls.Add(label12);
            flowLayoutPanel1.Controls.Add(textBox3);
            flowLayoutPanel1.Controls.Add(label6);
            flowLayoutPanel1.Controls.Add(Input6);
            flowLayoutPanel1.Controls.Add(label8);
            flowLayoutPanel1.Controls.Add(Input8);
            flowLayoutPanel1.Controls.Add(label13);
            flowLayoutPanel1.Controls.Add(textBox4);
            flowLayoutPanel1.Controls.Add(label9);
            flowLayoutPanel1.Controls.Add(comboBox1);
            flowLayoutPanel1.Location = new Point(25, 49);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(365, 489);
            flowLayoutPanel1.TabIndex = 18;
            // 
            // labelId
            // 
            labelId.AutoSize = true;
            labelId.Location = new Point(3, 0);
            labelId.MaximumSize = new Size(59, 23);
            labelId.MinimumSize = new Size(59, 23);
            labelId.Name = "labelId";
            labelId.Size = new Size(59, 23);
            labelId.TabIndex = 15;
            labelId.Text = "Id:";
            labelId.TextAlign = ContentAlignment.MiddleRight;
            // 
            // InputId
            // 
            InputId.Location = new Point(68, 3);
            InputId.Multiline = true;
            InputId.Name = "InputId";
            InputId.ReadOnly = true;
            InputId.Size = new Size(283, 23);
            InputId.TabIndex = 14;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 29);
            label1.MaximumSize = new Size(59, 23);
            label1.MinimumSize = new Size(59, 23);
            label1.Name = "label1";
            label1.Size = new Size(59, 23);
            label1.TabIndex = 5;
            label1.Text = "Nome:";
            label1.TextAlign = ContentAlignment.MiddleRight;
            label1.Click += label1_Click;
            // 
            // Input1
            // 
            Input1.Location = new Point(68, 32);
            Input1.Name = "Input1";
            Input1.Size = new Size(283, 23);
            Input1.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(3, 58);
            label2.MaximumSize = new Size(59, 23);
            label2.MinimumSize = new Size(59, 23);
            label2.Name = "label2";
            label2.Size = new Size(59, 23);
            label2.TabIndex = 6;
            label2.Text = "Email:";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // Input2
            // 
            Input2.Location = new Point(68, 61);
            Input2.Name = "Input2";
            Input2.Size = new Size(283, 23);
            Input2.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(3, 87);
            label3.MaximumSize = new Size(59, 23);
            label3.MinimumSize = new Size(59, 23);
            label3.Name = "label3";
            label3.Size = new Size(59, 23);
            label3.TabIndex = 7;
            label3.Text = "Senha:";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // Input3
            // 
            Input3.Location = new Point(68, 90);
            Input3.Name = "Input3";
            Input3.Size = new Size(283, 23);
            Input3.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(3, 116);
            label4.MaximumSize = new Size(59, 23);
            label4.MinimumSize = new Size(59, 23);
            label4.Name = "label4";
            label4.Size = new Size(59, 23);
            label4.TabIndex = 9;
            label4.Text = "Data:";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // Input4
            // 
            Input4.Location = new Point(68, 119);
            Input4.Name = "Input4";
            Input4.Size = new Size(283, 23);
            Input4.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(3, 145);
            label5.MaximumSize = new Size(59, 23);
            label5.MinimumSize = new Size(59, 23);
            label5.Name = "label5";
            label5.Size = new Size(59, 23);
            label5.TabIndex = 11;
            label5.Text = "Telefone:";
            label5.TextAlign = ContentAlignment.MiddleRight;
            // 
            // Input5
            // 
            Input5.Location = new Point(68, 148);
            Input5.Name = "Input5";
            Input5.Size = new Size(283, 23);
            Input5.TabIndex = 10;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(3, 174);
            label10.MaximumSize = new Size(59, 23);
            label10.MinimumSize = new Size(59, 23);
            label10.Name = "label10";
            label10.Size = new Size(59, 23);
            label10.TabIndex = 23;
            label10.Text = "CPF:";
            label10.TextAlign = ContentAlignment.MiddleRight;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(68, 177);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(283, 23);
            textBox1.TabIndex = 22;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(3, 203);
            label7.MaximumSize = new Size(59, 23);
            label7.MinimumSize = new Size(59, 23);
            label7.Name = "label7";
            label7.Size = new Size(59, 23);
            label7.TabIndex = 17;
            label7.Text = "Estado:";
            label7.TextAlign = ContentAlignment.MiddleRight;
            label7.Click += label7_Click;
            // 
            // Input7
            // 
            Input7.FormattingEnabled = true;
            Input7.Location = new Point(68, 206);
            Input7.Name = "Input7";
            Input7.Size = new Size(283, 23);
            Input7.TabIndex = 16;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(3, 232);
            label11.MaximumSize = new Size(59, 23);
            label11.MinimumSize = new Size(59, 23);
            label11.Name = "label11";
            label11.Size = new Size(59, 23);
            label11.TabIndex = 25;
            label11.Text = "Cidade:";
            label11.TextAlign = ContentAlignment.MiddleRight;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(68, 235);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(283, 23);
            textBox2.TabIndex = 24;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(3, 261);
            label12.MaximumSize = new Size(59, 23);
            label12.MinimumSize = new Size(59, 23);
            label12.Name = "label12";
            label12.Size = new Size(59, 23);
            label12.TabIndex = 27;
            label12.Text = "Bairro:";
            label12.TextAlign = ContentAlignment.MiddleRight;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(68, 264);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(283, 23);
            textBox3.TabIndex = 26;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(3, 290);
            label6.MaximumSize = new Size(59, 23);
            label6.MinimumSize = new Size(59, 23);
            label6.Name = "label6";
            label6.Size = new Size(59, 23);
            label6.TabIndex = 13;
            label6.Text = "Rua:";
            label6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // Input6
            // 
            Input6.Location = new Point(68, 293);
            Input6.Multiline = true;
            Input6.Name = "Input6";
            Input6.Size = new Size(283, 20);
            Input6.TabIndex = 12;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(3, 316);
            label8.MaximumSize = new Size(59, 23);
            label8.MinimumSize = new Size(59, 23);
            label8.Name = "label8";
            label8.Size = new Size(59, 23);
            label8.TabIndex = 19;
            label8.Text = "Nº:";
            label8.TextAlign = ContentAlignment.MiddleRight;
            // 
            // Input8
            // 
            Input8.FormattingEnabled = true;
            Input8.Items.AddRange(new object[] { "Fantasia", "Mistério", "Terror" });
            Input8.Location = new Point(68, 319);
            Input8.Name = "Input8";
            Input8.Size = new Size(53, 23);
            Input8.Sorted = true;
            Input8.TabIndex = 18;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(127, 316);
            label13.MaximumSize = new Size(0, 23);
            label13.MinimumSize = new Size(59, 23);
            label13.Name = "label13";
            label13.Size = new Size(87, 23);
            label13.TabIndex = 29;
            label13.Text = "Complemento:";
            label13.TextAlign = ContentAlignment.MiddleRight;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(220, 319);
            textBox4.Multiline = true;
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(125, 20);
            textBox4.TabIndex = 28;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(3, 345);
            label9.MaximumSize = new Size(0, 23);
            label9.MinimumSize = new Size(59, 23);
            label9.Name = "label9";
            label9.Size = new Size(59, 23);
            label9.TabIndex = 21;
            label9.Text = "Invisivel:";
            label9.TextAlign = ContentAlignment.MiddleRight;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(68, 348);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(132, 23);
            comboBox1.TabIndex = 20;
            // 
            // Label_Title
            // 
            Label_Title.Anchor = AnchorStyles.Top;
            Label_Title.AutoSize = true;
            Label_Title.BackColor = Color.Transparent;
            Label_Title.Font = new Font("Segoe UI", 16F);
            Label_Title.Location = new Point(33, 16);
            Label_Title.Margin = new Padding(3, 16, 3, 0);
            Label_Title.Name = "Label_Title";
            Label_Title.Size = new Size(338, 30);
            Label_Title.TabIndex = 1;
            Label_Title.Text = "Visualização da tabela de Editoras";
            // 
            // btn_Confirmar
            // 
            btn_Confirmar.AllowDrop = true;
            btn_Confirmar.Anchor = AnchorStyles.Bottom;
            btn_Confirmar.Image = Properties.Resources.plus;
            btn_Confirmar.Location = new Point(34, 544);
            btn_Confirmar.Name = "btn_Confirmar";
            btn_Confirmar.RightToLeft = RightToLeft.No;
            btn_Confirmar.Size = new Size(112, 48);
            btn_Confirmar.TabIndex = 0;
            btn_Confirmar.Text = "Confirmar";
            btn_Confirmar.TextAlign = ContentAlignment.MiddleRight;
            btn_Confirmar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btn_Confirmar.UseVisualStyleBackColor = true;
            btn_Confirmar.Click += btn_Confirmar_Click;
            // 
            // btn_Deletar
            // 
            btn_Deletar.AllowDrop = true;
            btn_Deletar.Anchor = AnchorStyles.Bottom;
            btn_Deletar.Image = Properties.Resources.thrash;
            btn_Deletar.Location = new Point(152, 544);
            btn_Deletar.Name = "btn_Deletar";
            btn_Deletar.RightToLeft = RightToLeft.No;
            btn_Deletar.Size = new Size(112, 48);
            btn_Deletar.TabIndex = 1;
            btn_Deletar.Text = "Deletar";
            btn_Deletar.TextAlign = ContentAlignment.MiddleRight;
            btn_Deletar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btn_Deletar.UseVisualStyleBackColor = true;
            btn_Deletar.Click += btn_Deletar_Click;
            // 
            // btn_Consultar
            // 
            btn_Consultar.AllowDrop = true;
            btn_Consultar.Anchor = AnchorStyles.Bottom;
            btn_Consultar.Image = Properties.Resources.mag;
            btn_Consultar.Location = new Point(270, 544);
            btn_Consultar.Name = "btn_Consultar";
            btn_Consultar.RightToLeft = RightToLeft.No;
            btn_Consultar.Size = new Size(112, 48);
            btn_Consultar.TabIndex = 2;
            btn_Consultar.Text = "Consultar";
            btn_Consultar.TextAlign = ContentAlignment.MiddleRight;
            btn_Consultar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btn_Consultar.UseVisualStyleBackColor = true;
            btn_Consultar.Click += btn_Consultar_Click;
            // 
            // btn_Limpar
            // 
            btn_Limpar.AllowDrop = true;
            btn_Limpar.Anchor = AnchorStyles.Bottom;
            btn_Limpar.Image = Properties.Resources.broom;
            btn_Limpar.Location = new Point(34, 598);
            btn_Limpar.Name = "btn_Limpar";
            btn_Limpar.RightToLeft = RightToLeft.No;
            btn_Limpar.Size = new Size(112, 48);
            btn_Limpar.TabIndex = 3;
            btn_Limpar.Text = "Limpar";
            btn_Limpar.TextAlign = ContentAlignment.MiddleRight;
            btn_Limpar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btn_Limpar.UseVisualStyleBackColor = true;
            btn_Limpar.Click += btn_Limpar_Click;
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView.BackgroundColor = Color.FromArgb(217, 217, 217);
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Location = new Point(3, 3);
            dataGridView.Name = "dataGridView";
            dataGridView.ReadOnly = true;
            dataGridView.Size = new Size(611, 664);
            dataGridView.TabIndex = 0;
            dataGridView.Click += DataLink;
            // 
            // Index
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 232, 204);
            ClientSize = new Size(1062, 793);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(href_Usuarios);
            Controls.Add(href_Livros);
            Controls.Add(href_Editora);
            Controls.Add(Home_Title);
            Controls.Add(header);
            MinimumSize = new Size(512, 625);
            Name = "Index";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)Home_Title).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            panel_Acoes.ResumeLayout(false);
            panel_Acoes.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox Home_Title;
        private LinkLabel href_Editora;
        private LinkLabel href_Livros;
        private LinkLabel href_Usuarios;

        private Panel header;

            private TableLayoutPanel tableLayoutPanel1;
                private DataGridView dataGridView;

        private Panel panel_Acoes;

            private Label Label_Title;

            private Label labelId;  private TextBox InputId;
            private Label label1;   private TextBox Input1;
            private Label label2;   private TextBox Input2;
            private Label label3;   private TextBox Input3;
            private Label label4;   private TextBox Input4;
            private Label label5;   private TextBox Input5;
            private Label label6;   private TextBox Input6;
            private ComboBox Input7;

            private Button btn_Limpar;
            private Button btn_Consultar;
            private Button btn_Confirmar;
            private Button btn_Deletar;
        private Label label7;
        private FlowLayoutPanel flowLayoutPanel1;
        private Label label8;
        private ComboBox Input8;
        private Label label9;
        private ComboBox comboBox1;
        private Label label10;
        private TextBox textBox1;
        private Label label11;
        private TextBox textBox2;
        private Label label12;
        private TextBox textBox3;
        private Label label13;
        private TextBox textBox4;
    }
}
