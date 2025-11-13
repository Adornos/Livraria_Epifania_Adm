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
            header = new Panel();
            hrefs_Panel = new FlowLayoutPanel();
            href_Livros = new LinkLabel();
            href_TipoLivro = new LinkLabel();
            href_Generos = new LinkLabel();
            href_Editora = new LinkLabel();
            href_Itens = new LinkLabel();
            href_Compras = new LinkLabel();
            href_Leitor = new LinkLabel();
            href_Estado = new LinkLabel();
            Home_Title = new PictureBox();
            main_Panel = new TableLayoutPanel();
            edit_Panel = new Panel();
            inputs_Panel = new FlowLayoutPanel();
            label_Title = new Label();
            btn_Confirmar = new Button();
            btn_Deletar = new Button();
            btn_Consultar = new Button();
            btn_Limpar = new Button();
            dataGridView = new DataGridView();
            header.SuspendLayout();
            hrefs_Panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Home_Title).BeginInit();
            main_Panel.SuspendLayout();
            edit_Panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // header
            // 
            header.AutoSize = true;
            header.BackColor = Color.White;
            header.BackgroundImageLayout = ImageLayout.Zoom;
            header.BorderStyle = BorderStyle.FixedSingle;
            header.Controls.Add(hrefs_Panel);
            header.Location = new Point(-1, -1);
            header.Name = "header";
            header.Size = new Size(1366, 110);
            header.TabIndex = 0;
            // 
            // hrefs_Panel
            // 
            hrefs_Panel.Controls.Add(href_Livros);
            hrefs_Panel.Controls.Add(href_TipoLivro);
            hrefs_Panel.Controls.Add(href_Generos);
            hrefs_Panel.Controls.Add(href_Editora);
            hrefs_Panel.Controls.Add(href_Itens);
            hrefs_Panel.Controls.Add(href_Compras);
            hrefs_Panel.Controls.Add(href_Leitor);
            hrefs_Panel.Controls.Add(href_Estado);
            hrefs_Panel.FlowDirection = FlowDirection.RightToLeft;
            hrefs_Panel.Location = new Point(636, 46);
            hrefs_Panel.Name = "hrefs_Panel";
            hrefs_Panel.Size = new Size(411, 17);
            hrefs_Panel.TabIndex = 13;
            // 
            // href_Livros
            // 
            href_Livros.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            href_Livros.AutoSize = true;
            href_Livros.BackColor = Color.White;
            href_Livros.Font = new Font("Segoe UI", 9F);
            href_Livros.LinkColor = Color.Black;
            href_Livros.Location = new Point(370, 0);
            href_Livros.Name = "href_Livros";
            href_Livros.Size = new Size(38, 15);
            href_Livros.TabIndex = 2;
            href_Livros.TabStop = true;
            href_Livros.Text = "Livros";
            // 
            // href_TipoLivro
            // 
            href_TipoLivro.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            href_TipoLivro.AutoSize = true;
            href_TipoLivro.BackColor = Color.White;
            href_TipoLivro.Font = new Font("Segoe UI", 9F);
            href_TipoLivro.LinkColor = Color.Black;
            href_TipoLivro.Location = new Point(304, 0);
            href_TipoLivro.Name = "href_TipoLivro";
            href_TipoLivro.Size = new Size(60, 15);
            href_TipoLivro.TabIndex = 1;
            href_TipoLivro.TabStop = true;
            href_TipoLivro.Text = "Tipo Livro";
            // 
            // href_Generos
            // 
            href_Generos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            href_Generos.AutoSize = true;
            href_Generos.BackColor = Color.White;
            href_Generos.Font = new Font("Segoe UI", 9F);
            href_Generos.LinkColor = Color.Black;
            href_Generos.Location = new Point(248, 0);
            href_Generos.Name = "href_Generos";
            href_Generos.Size = new Size(50, 15);
            href_Generos.TabIndex = 6;
            href_Generos.TabStop = true;
            href_Generos.Text = "Gêneros";
            // 
            // href_Editora
            // 
            href_Editora.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            href_Editora.AutoSize = true;
            href_Editora.BackColor = Color.White;
            href_Editora.Font = new Font("Segoe UI", 9F);
            href_Editora.LinkColor = Color.Black;
            href_Editora.Location = new Point(198, 0);
            href_Editora.Name = "href_Editora";
            href_Editora.Size = new Size(44, 15);
            href_Editora.TabIndex = 11;
            href_Editora.TabStop = true;
            href_Editora.Text = "Editora";
            // 
            // href_Itens
            // 
            href_Itens.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            href_Itens.AutoSize = true;
            href_Itens.BackColor = Color.White;
            href_Itens.Font = new Font("Segoe UI", 9F);
            href_Itens.LinkColor = Color.Black;
            href_Itens.Location = new Point(160, 0);
            href_Itens.Name = "href_Itens";
            href_Itens.Size = new Size(32, 15);
            href_Itens.TabIndex = 10;
            href_Itens.TabStop = true;
            href_Itens.Text = "Itens";
            // 
            // href_Compras
            // 
            href_Compras.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            href_Compras.AutoSize = true;
            href_Compras.BackColor = Color.White;
            href_Compras.Font = new Font("Segoe UI", 9F);
            href_Compras.LinkColor = Color.Black;
            href_Compras.Location = new Point(99, 0);
            href_Compras.Name = "href_Compras";
            href_Compras.Size = new Size(55, 15);
            href_Compras.TabIndex = 9;
            href_Compras.TabStop = true;
            href_Compras.Text = "Compras";
            // 
            // href_Leitor
            // 
            href_Leitor.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            href_Leitor.AutoSize = true;
            href_Leitor.BackColor = Color.White;
            href_Leitor.Font = new Font("Segoe UI", 9F);
            href_Leitor.LinkColor = Color.Black;
            href_Leitor.Location = new Point(56, 0);
            href_Leitor.Name = "href_Leitor";
            href_Leitor.Size = new Size(37, 15);
            href_Leitor.TabIndex = 7;
            href_Leitor.TabStop = true;
            href_Leitor.Text = "Leitor";
            // 
            // href_Estado
            // 
            href_Estado.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            href_Estado.AutoSize = true;
            href_Estado.BackColor = Color.White;
            href_Estado.Font = new Font("Segoe UI", 9F);
            href_Estado.LinkColor = Color.Black;
            href_Estado.Location = new Point(8, 0);
            href_Estado.Name = "href_Estado";
            href_Estado.Size = new Size(42, 15);
            href_Estado.TabIndex = 8;
            href_Estado.TabStop = true;
            href_Estado.Text = "Estado";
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
            // main_Panel
            // 
            main_Panel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            main_Panel.BackColor = Color.White;
            main_Panel.ColumnCount = 2;
            main_Panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            main_Panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 417F));
            main_Panel.Controls.Add(edit_Panel, 1, 0);
            main_Panel.Controls.Add(dataGridView, 0, 0);
            main_Panel.Location = new Point(16, 111);
            main_Panel.Name = "main_Panel";
            main_Panel.RowCount = 1;
            main_Panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            main_Panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            main_Panel.Size = new Size(1034, 626);
            main_Panel.TabIndex = 5;
            // 
            // edit_Panel
            // 
            edit_Panel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            edit_Panel.Controls.Add(inputs_Panel);
            edit_Panel.Controls.Add(label_Title);
            edit_Panel.Controls.Add(btn_Confirmar);
            edit_Panel.Controls.Add(btn_Deletar);
            edit_Panel.Controls.Add(btn_Consultar);
            edit_Panel.Controls.Add(btn_Limpar);
            edit_Panel.Location = new Point(620, 3);
            edit_Panel.Name = "edit_Panel";
            edit_Panel.Size = new Size(411, 620);
            edit_Panel.TabIndex = 1;
            // 
            // inputs_Panel
            // 
            inputs_Panel.Location = new Point(25, 49);
            inputs_Panel.Name = "inputs_Panel";
            inputs_Panel.Size = new Size(365, 445);
            inputs_Panel.TabIndex = 18;
            // 
            // label_Title
            // 
            label_Title.Anchor = AnchorStyles.Top;
            label_Title.AutoSize = true;
            label_Title.BackColor = Color.Transparent;
            label_Title.Font = new Font("Segoe UI", 16F);
            label_Title.Location = new Point(33, 16);
            label_Title.Margin = new Padding(3, 16, 3, 0);
            label_Title.Name = "label_Title";
            label_Title.Size = new Size(338, 30);
            label_Title.TabIndex = 1;
            label_Title.Text = "Visualização da tabela de Editoras";
            // 
            // btn_Confirmar
            // 
            btn_Confirmar.AllowDrop = true;
            btn_Confirmar.Anchor = AnchorStyles.Bottom;
            btn_Confirmar.Image = Properties.Resources.plus;
            btn_Confirmar.Location = new Point(34, 500);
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
            btn_Deletar.Location = new Point(152, 500);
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
            btn_Consultar.Location = new Point(270, 500);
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
            btn_Limpar.Location = new Point(34, 554);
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
            dataGridView.Size = new Size(611, 620);
            dataGridView.TabIndex = 0;
            dataGridView.Click += DataLink;
            // 
            // Index
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 232, 204);
            ClientSize = new Size(1062, 749);
            Controls.Add(main_Panel);
            Controls.Add(Home_Title);
            Controls.Add(header);
            MinimumSize = new Size(512, 625);
            Name = "Index";
            Text = "Form1";
            Load += Form1_Load;
            header.ResumeLayout(false);
            hrefs_Panel.ResumeLayout(false);
            hrefs_Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Home_Title).EndInit();
            main_Panel.ResumeLayout(false);
            edit_Panel.ResumeLayout(false);
            edit_Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel header;
            private PictureBox Home_Title;
            private FlowLayoutPanel hrefs_Panel;
            private LinkLabel href_Estado;
            private LinkLabel href_Leitor;
            private LinkLabel href_Compras;
            private LinkLabel href_Itens;
            private LinkLabel href_Editora;
            private LinkLabel href_Generos;
            private LinkLabel href_TipoLivro;
            private LinkLabel href_Livros;

        private TableLayoutPanel main_Panel;
            private DataGridView dataGridView;

        private Panel edit_Panel;

            private Label label_Title;

            private FlowLayoutPanel inputs_Panel;


            private Button btn_Limpar;
            private Button btn_Consultar;
            private Button btn_Confirmar;
            private Button btn_Deletar;
    }
}
