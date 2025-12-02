namespace Livraria_Epifania
{
    partial class TelaLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TelaLogin));
            linkLabel2 = new LinkLabel();
            label5 = new Label();
            label7 = new Label();
            label6 = new Label();
            textBox3 = new TextBox();
            label4 = new Label();
            label3 = new Label();
            textBox1 = new TextBox();
            label2 = new Label();
            linkLabel1 = new LinkLabel();
            label1 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // linkLabel2
            // 
            linkLabel2.AutoSize = true;
            linkLabel2.BackColor = Color.Transparent;
            linkLabel2.LinkColor = Color.SteelBlue;
            linkLabel2.Location = new Point(1121, 379);
            linkLabel2.Name = "linkLabel2";
            linkLabel2.Size = new Size(164, 15);
            linkLabel2.TabIndex = 40;
            linkLabel2.TabStop = true;
            linkLabel2.Text = "Mandar código de verificação";
            linkLabel2.LinkClicked += linkLabel2_LinkClicked;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(1021, 379);
            label5.Name = "label5";
            label5.Size = new Size(105, 15);
            label5.TabIndex = 39;
            label5.Text = "Esqueceu a senha?";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Segoe UI", 12F);
            label7.ForeColor = SystemColors.Control;
            label7.Location = new Point(481, 133);
            label7.Name = "label7";
            label7.Size = new Size(96, 21);
            label7.TabIndex = 38;
            label7.Text = "-Ruth Rocha";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 12F);
            label6.ForeColor = SystemColors.Control;
            label6.Location = new Point(109, 103);
            label6.Name = "label6";
            label6.Size = new Size(441, 21);
            label6.TabIndex = 37;
            label6.Text = " nos permite viajar para mundos diferentes sem sair do lugar.\"";
            // 
            // textBox3
            // 
            textBox3.BackColor = SystemColors.ControlLight;
            textBox3.Font = new Font("Times New Roman", 13F);
            textBox3.ForeColor = SystemColors.WindowText;
            textBox3.Location = new Point(858, 349);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(427, 27);
            textBox3.TabIndex = 36;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.ForeColor = SystemColors.Control;
            label4.Location = new Point(821, 331);
            label4.Name = "label4";
            label4.Size = new Size(96, 15);
            label4.TabIndex = 35;
            label4.Text = "Senha de acesso:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 12F);
            label3.ForeColor = SystemColors.Control;
            label3.Location = new Point(63, 82);
            label3.Name = "label3";
            label3.Size = new Size(594, 21);
            label3.TabIndex = 34;
            label3.Text = "\"A leitura é uma fonte inesgotável de prazer, mas, acima de tudo, é um estímulo que ";
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.ControlLight;
            textBox1.Font = new Font("Times New Roman", 13F);
            textBox1.ForeColor = SystemColors.WindowText;
            textBox1.Location = new Point(858, 260);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(427, 27);
            textBox1.TabIndex = 33;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.ForeColor = SystemColors.Control;
            label2.Location = new Point(821, 242);
            label2.Name = "label2";
            label2.Size = new Size(153, 15);
            label2.TabIndex = 32;
            label2.Text = "Digite seu usuário ou email:";
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.BackColor = Color.Transparent;
            linkLabel1.LinkColor = Color.SteelBlue;
            linkLabel1.Location = new Point(1132, 519);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(65, 15);
            linkLabel1.TabIndex = 31;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Criar conta";
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(973, 519);
            label1.Name = "label1";
            label1.Size = new Size(163, 15);
            label1.TabIndex = 30;
            label1.Text = "Ainda não possuí uma conta?";
            // 
            // button1
            // 
            button1.BackColor = Color.DarkRed;
            button1.ForeColor = SystemColors.ButtonHighlight;
            button1.Location = new Point(930, 479);
            button1.Name = "button1";
            button1.Size = new Size(267, 37);
            button1.TabIndex = 29;
            button1.Text = "Entrar na conta";
            button1.UseVisualStyleBackColor = false;
            // 
            // TelaLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1353, 718);
            Controls.Add(linkLabel2);
            Controls.Add(label5);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(textBox3);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(linkLabel1);
            Controls.Add(label1);
            Controls.Add(button1);
            Name = "TelaLogin";
            Text = "TelaLogin";
            Load += TelaLogin_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private LinkLabel linkLabel2;
        private Label label5;
        private Label label7;
        private Label label6;
        private TextBox textBox3;
        private Label label4;
        private Label label3;
        private TextBox textBox1;
        private Label label2;
        private LinkLabel linkLabel1;
        private Label label1;
        private Button button1;
    }
}