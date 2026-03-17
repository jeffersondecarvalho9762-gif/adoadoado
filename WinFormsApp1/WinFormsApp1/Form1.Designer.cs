namespace WinFormsApp1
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
            Label1 = new Label();
            txt_nome = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            groupBox1 = new GroupBox();
            button4 = new Button();
            label3 = new Label();
            checkBox3 = new CheckBox();
            checkBox2 = new CheckBox();
            checkBox1 = new CheckBox();
            btn_ecivil = new Button();
            label2 = new Label();
            lista_ecivil = new ComboBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // Label1
            // 
            Label1.AutoSize = true;
            Label1.BackColor = SystemColors.InactiveBorder;
            Label1.BorderStyle = BorderStyle.Fixed3D;
            Label1.Location = new Point(15, 19);
            Label1.Name = "Label1";
            Label1.Size = new Size(92, 17);
            Label1.TabIndex = 0;
            Label1.Text = "Insira seu nome";
            Label1.Click += label1_Click;
            // 
            // txt_nome
            // 
            txt_nome.BackColor = SystemColors.Info;
            txt_nome.Location = new Point(15, 39);
            txt_nome.Name = "txt_nome";
            txt_nome.Size = new Size(485, 23);
            txt_nome.TabIndex = 1;
            txt_nome.Text = "Nome:";
            txt_nome.TextChanged += txt_nome_TextChanged;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            button1.Location = new Point(96, 68);
            button1.Name = "button1";
            button1.Size = new Size(81, 23);
            button1.TabIndex = 2;
            button1.Text = "Enviar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(15, 68);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 3;
            button2.Text = "Fechar";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(255, 255, 128);
            button3.Location = new Point(520, 12);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 4;
            button3.Text = "Pergunta";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(checkBox3);
            groupBox1.Controls.Add(checkBox2);
            groupBox1.Controls.Add(checkBox1);
            groupBox1.Controls.Add(btn_ecivil);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(lista_ecivil);
            groupBox1.Controls.Add(txt_nome);
            groupBox1.Controls.Add(button3);
            groupBox1.Controls.Add(Label1);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(button2);
            groupBox1.Location = new Point(-3, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(647, 621);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // button4
            // 
            button4.Location = new Point(17, 389);
            button4.Name = "button4";
            button4.Size = new Size(75, 23);
            button4.TabIndex = 12;
            button4.Text = "Enviar";
            button4.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 280);
            label3.Name = "label3";
            label3.Size = new Size(160, 15);
            label3.TabIndex = 11;
            label3.Text = "Marque a opções necessárias";
            // 
            // checkBox3
            // 
            checkBox3.AutoSize = true;
            checkBox3.Location = new Point(15, 357);
            checkBox3.Name = "checkBox3";
            checkBox3.Size = new Size(98, 19);
            checkBox3.TabIndex = 10;
            checkBox3.Text = "Possui pernas";
            checkBox3.UseVisualStyleBackColor = true;
            checkBox3.CheckedChanged += checkBox3_CheckedChanged;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Location = new Point(15, 332);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(92, 19);
            checkBox2.TabIndex = 9;
            checkBox2.Text = "Possui moto";
            checkBox2.UseVisualStyleBackColor = true;
            checkBox2.CheckedChanged += checkBox2_CheckedChanged;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(15, 307);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(90, 19);
            checkBox1.TabIndex = 8;
            checkBox1.Text = "Possui carro";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // btn_ecivil
            // 
            btn_ecivil.Location = new Point(231, 216);
            btn_ecivil.Name = "btn_ecivil";
            btn_ecivil.Size = new Size(58, 22);
            btn_ecivil.TabIndex = 7;
            btn_ecivil.Text = "Enviar";
            btn_ecivil.UseVisualStyleBackColor = true;
            btn_ecivil.Click += button4_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.InactiveCaption;
            label2.Location = new Point(15, 186);
            label2.Name = "label2";
            label2.Size = new Size(66, 15);
            label2.TabIndex = 6;
            label2.Text = "Estado civil";
            label2.Click += label2_Click;
            // 
            // lista_ecivil
            // 
            lista_ecivil.FormattingEnabled = true;
            lista_ecivil.Location = new Point(15, 216);
            lista_ecivil.Name = "lista_ecivil";
            lista_ecivil.Size = new Size(210, 23);
            lista_ecivil.TabIndex = 5;
            lista_ecivil.Text = "Estado Civil";
            lista_ecivil.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(956, 650);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "naotemlegenda";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label Label1;
        private TextBox txt_nome;
        private Button button1;
        private Button button2;
        private Button button3;
        private GroupBox groupBox1;
        private ComboBox lista_ecivil;
        private Label label2;
        private Button btn_ecivil;
        private Label label3;
        private CheckBox checkBox3;
        private CheckBox checkBox2;
        private CheckBox checkBox1;
        private Button button4;
    }
}
