namespace VideoGiochi
{
    partial class Form1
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
            comboScelta = new ComboBox();
            btnMostra = new Button();
            listClassifica = new ListBox();
            comboGiochi = new ComboBox();
            VideoGiochiLabel = new Label();
            btnScegli = new Button();
            NicknameLabel = new Label();
            NomeLabel = new Label();
            CognomeLabel = new Label();
            textNickname = new TextBox();
            textNome = new TextBox();
            textCognome = new TextBox();
            btnAggiungi = new Button();
            btnGioca = new Button();
            Attenzione = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            btnRivincita = new Button();
            btnEsci = new Button();
            btnSalva = new Button();
            label11 = new Label();
            comboInserisci = new ComboBox();
            list = new ListBox();
            btnVai = new Button();
            SuspendLayout();
            // 
            // comboScelta
            // 
            comboScelta.FormattingEnabled = true;
            comboScelta.Location = new Point(8, 7);
            comboScelta.Margin = new Padding(2);
            comboScelta.Name = "comboScelta";
            comboScelta.Size = new Size(129, 23);
            comboScelta.TabIndex = 0;
            // 
            // btnMostra
            // 
            btnMostra.Location = new Point(140, 7);
            btnMostra.Margin = new Padding(2);
            btnMostra.Name = "btnMostra";
            btnMostra.Size = new Size(78, 20);
            btnMostra.TabIndex = 1;
            btnMostra.Text = "Mostra";
            btnMostra.UseVisualStyleBackColor = true;
            btnMostra.Click += btnMostra_Click;
            // 
            // listClassifica
            // 
            listClassifica.FormattingEnabled = true;
            listClassifica.Location = new Point(8, 31);
            listClassifica.Margin = new Padding(2);
            listClassifica.Name = "listClassifica";
            listClassifica.Size = new Size(211, 109);
            listClassifica.TabIndex = 2;
            listClassifica.Visible = false;
            // 
            // comboGiochi
            // 
            comboGiochi.FormattingEnabled = true;
            comboGiochi.Location = new Point(311, 11);
            comboGiochi.Margin = new Padding(2);
            comboGiochi.Name = "comboGiochi";
            comboGiochi.Size = new Size(129, 23);
            comboGiochi.TabIndex = 3;
            // 
            // VideoGiochiLabel
            // 
            VideoGiochiLabel.AutoSize = true;
            VideoGiochiLabel.Location = new Point(232, 13);
            VideoGiochiLabel.Margin = new Padding(2, 0, 2, 0);
            VideoGiochiLabel.Name = "VideoGiochiLabel";
            VideoGiochiLabel.Size = new Size(71, 15);
            VideoGiochiLabel.TabIndex = 4;
            VideoGiochiLabel.Text = "VideoGiochi";
            // 
            // btnScegli
            // 
            btnScegli.Location = new Point(431, 74);
            btnScegli.Margin = new Padding(2);
            btnScegli.Name = "btnScegli";
            btnScegli.Size = new Size(78, 20);
            btnScegli.TabIndex = 5;
            btnScegli.Text = "Scegli";
            btnScegli.UseVisualStyleBackColor = true;
            btnScegli.Click += btnScegli_Click;
            // 
            // NicknameLabel
            // 
            NicknameLabel.AutoSize = true;
            NicknameLabel.Location = new Point(232, 44);
            NicknameLabel.Margin = new Padding(2, 0, 2, 0);
            NicknameLabel.Name = "NicknameLabel";
            NicknameLabel.Size = new Size(61, 15);
            NicknameLabel.TabIndex = 6;
            NicknameLabel.Text = "Nickname";
            NicknameLabel.Visible = false;
            // 
            // NomeLabel
            // 
            NomeLabel.AutoSize = true;
            NomeLabel.Location = new Point(232, 71);
            NomeLabel.Margin = new Padding(2, 0, 2, 0);
            NomeLabel.Name = "NomeLabel";
            NomeLabel.Size = new Size(40, 15);
            NomeLabel.TabIndex = 7;
            NomeLabel.Text = "Nome";
            NomeLabel.Visible = false;
            // 
            // CognomeLabel
            // 
            CognomeLabel.AutoSize = true;
            CognomeLabel.Location = new Point(231, 98);
            CognomeLabel.Margin = new Padding(2, 0, 2, 0);
            CognomeLabel.Name = "CognomeLabel";
            CognomeLabel.Size = new Size(60, 15);
            CognomeLabel.TabIndex = 8;
            CognomeLabel.Text = "Cognome";
            CognomeLabel.Visible = false;
            // 
            // textNickname
            // 
            textNickname.Location = new Point(311, 43);
            textNickname.Margin = new Padding(2);
            textNickname.Name = "textNickname";
            textNickname.Size = new Size(106, 23);
            textNickname.TabIndex = 9;
            textNickname.Visible = false;
            // 
            // textNome
            // 
            textNome.Location = new Point(311, 69);
            textNome.Margin = new Padding(2);
            textNome.Name = "textNome";
            textNome.Size = new Size(106, 23);
            textNome.TabIndex = 10;
            textNome.Visible = false;
            // 
            // textCognome
            // 
            textCognome.Location = new Point(311, 95);
            textCognome.Margin = new Padding(2);
            textCognome.Name = "textCognome";
            textCognome.Size = new Size(106, 23);
            textCognome.TabIndex = 11;
            textCognome.Visible = false;
            // 
            // btnAggiungi
            // 
            btnAggiungi.Location = new Point(431, 98);
            btnAggiungi.Margin = new Padding(2);
            btnAggiungi.Name = "btnAggiungi";
            btnAggiungi.Size = new Size(78, 20);
            btnAggiungi.TabIndex = 12;
            btnAggiungi.Text = "Aggiungi";
            btnAggiungi.UseVisualStyleBackColor = true;
            btnAggiungi.Visible = false;
            btnAggiungi.Click += btnAggiungi_Click;
            // 
            // btnGioca
            // 
            btnGioca.Enabled = false;
            btnGioca.Location = new Point(431, 120);
            btnGioca.Margin = new Padding(2);
            btnGioca.Name = "btnGioca";
            btnGioca.Size = new Size(78, 20);
            btnGioca.TabIndex = 13;
            btnGioca.Text = "Gioca";
            btnGioca.UseVisualStyleBackColor = true;
            btnGioca.Visible = false;
            btnGioca.Click += btnGioca_Click;
            // 
            // Attenzione
            // 
            Attenzione.AutoSize = true;
            Attenzione.Location = new Point(232, 123);
            Attenzione.Margin = new Padding(2, 0, 2, 0);
            Attenzione.Name = "Attenzione";
            Attenzione.Size = new Size(0, 15);
            Attenzione.TabIndex = 14;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(8, 145);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 15;
            label1.Visible = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(8, 167);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(0, 15);
            label2.TabIndex = 16;
            label2.Visible = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(8, 188);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(0, 15);
            label3.TabIndex = 17;
            label3.Visible = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(8, 209);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(0, 15);
            label4.TabIndex = 18;
            label4.Visible = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(8, 229);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(0, 15);
            label5.TabIndex = 19;
            label5.Visible = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(231, 145);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(0, 15);
            label6.TabIndex = 20;
            label6.Visible = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(231, 167);
            label7.Margin = new Padding(2, 0, 2, 0);
            label7.Name = "label7";
            label7.Size = new Size(0, 15);
            label7.TabIndex = 21;
            label7.Visible = false;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(231, 188);
            label8.Margin = new Padding(2, 0, 2, 0);
            label8.Name = "label8";
            label8.Size = new Size(0, 15);
            label8.TabIndex = 22;
            label8.Visible = false;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(231, 209);
            label9.Margin = new Padding(2, 0, 2, 0);
            label9.Name = "label9";
            label9.Size = new Size(0, 15);
            label9.TabIndex = 23;
            label9.Visible = false;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(232, 229);
            label10.Margin = new Padding(2, 0, 2, 0);
            label10.Name = "label10";
            label10.Size = new Size(0, 15);
            label10.TabIndex = 24;
            label10.Visible = false;
            // 
            // btnRivincita
            // 
            btnRivincita.Location = new Point(431, 164);
            btnRivincita.Margin = new Padding(2);
            btnRivincita.Name = "btnRivincita";
            btnRivincita.Size = new Size(78, 20);
            btnRivincita.TabIndex = 25;
            btnRivincita.Text = "Rivincita";
            btnRivincita.UseVisualStyleBackColor = true;
            btnRivincita.Visible = false;
            btnRivincita.Click += btnRivincita_Click;
            // 
            // btnEsci
            // 
            btnEsci.Location = new Point(431, 188);
            btnEsci.Margin = new Padding(2);
            btnEsci.Name = "btnEsci";
            btnEsci.Size = new Size(78, 20);
            btnEsci.TabIndex = 26;
            btnEsci.Text = "Esci";
            btnEsci.UseVisualStyleBackColor = true;
            btnEsci.Visible = false;
            btnEsci.Click += btnEsci_Click;
            // 
            // btnSalva
            // 
            btnSalva.Location = new Point(431, 213);
            btnSalva.Name = "btnSalva";
            btnSalva.Size = new Size(78, 23);
            btnSalva.TabIndex = 27;
            btnSalva.Text = "Salva su file";
            btnSalva.UseVisualStyleBackColor = true;
            btnSalva.Click += btnSalva_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(442, 239);
            label11.Name = "label11";
            label11.Size = new Size(0, 15);
            label11.TabIndex = 28;
            // 
            // comboInserisci
            // 
            comboInserisci.FormattingEnabled = true;
            comboInserisci.Location = new Point(442, 11);
            comboInserisci.Name = "comboInserisci";
            comboInserisci.Size = new Size(114, 23);
            comboInserisci.TabIndex = 29;
            // 
            // list
            // 
            list.FormattingEnabled = true;
            list.Location = new Point(442, 40);
            list.Name = "list";
            list.Size = new Size(114, 19);
            list.TabIndex = 30;
            // 
            // btnVai
            // 
            btnVai.Location = new Point(514, 63);
            btnVai.Name = "btnVai";
            btnVai.Size = new Size(42, 23);
            btnVai.TabIndex = 31;
            btnVai.Text = "Vai";
            btnVai.UseVisualStyleBackColor = true;
            btnVai.Click += btnVai_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(560, 270);
            Controls.Add(btnVai);
            Controls.Add(list);
            Controls.Add(comboInserisci);
            Controls.Add(label11);
            Controls.Add(btnSalva);
            Controls.Add(btnEsci);
            Controls.Add(btnRivincita);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Attenzione);
            Controls.Add(btnGioca);
            Controls.Add(btnAggiungi);
            Controls.Add(textCognome);
            Controls.Add(textNome);
            Controls.Add(textNickname);
            Controls.Add(CognomeLabel);
            Controls.Add(NomeLabel);
            Controls.Add(NicknameLabel);
            Controls.Add(btnScegli);
            Controls.Add(VideoGiochiLabel);
            Controls.Add(comboGiochi);
            Controls.Add(listClassifica);
            Controls.Add(btnMostra);
            Controls.Add(comboScelta);
            Margin = new Padding(2);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboScelta;
        private Button btnMostra;
        private ListBox listClassifica;
        private ComboBox comboGiochi;
        private Label VideoGiochiLabel;
        private Button btnScegli;
        private Label NicknameLabel;
        private Label NomeLabel;
        private Label CognomeLabel;
        private TextBox textNickname;
        private TextBox textNome;
        private TextBox textCognome;
        private Button btnAggiungi;
        private Button btnGioca;
        private Label Attenzione;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Button btnRivincita;
        private Button btnEsci;
        private Button btnSalva;
        private Label label11;
        private ComboBox comboInserisci;
        private ListBox list;
        private Button btnVai;
    }
}
