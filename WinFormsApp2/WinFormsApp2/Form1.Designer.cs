namespace WinFormsApp2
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            txt_nome = new TextBox();
            button1 = new Button();
            text_digitar = new TextBox();
            text_digita2 = new TextBox();
            label2 = new Label();
            button2 = new Button();
            txt_result = new Label();
            comboOP = new ComboBox();
            txt_a = new TextBox();
            txt_b = new TextBox();
            button3 = new Button();
            folderBrowserDialog1 = new FolderBrowserDialog();
            result_txt = new Label();
            bindingSource1 = new BindingSource(components);
            label3 = new Label();
            label4 = new Label();
            textBox1 = new TextBox();
            button4 = new Button();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(101, 15);
            label1.TabIndex = 0;
            label1.Text = "Escreva seu nome";
            // 
            // txt_nome
            // 
            txt_nome.Location = new Point(12, 27);
            txt_nome.Name = "txt_nome";
            txt_nome.Size = new Size(282, 23);
            txt_nome.TabIndex = 1;
            txt_nome.TextChanged += textBox1_TextChanged;
            // 
            // button1
            // 
            button1.Location = new Point(300, 27);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 2;
            button1.Text = "Enviar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // text_digitar
            // 
            text_digitar.Location = new Point(436, 28);
            text_digitar.Name = "text_digitar";
            text_digitar.Size = new Size(100, 23);
            text_digitar.TabIndex = 3;
            text_digitar.TextChanged += text_digitar_TextChanged;
            // 
            // text_digita2
            // 
            text_digita2.Location = new Point(558, 28);
            text_digita2.Name = "text_digita2";
            text_digita2.Size = new Size(100, 23);
            text_digita2.TabIndex = 3;
            text_digita2.TextChanged += text_digita2_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(537, 32);
            label2.Name = "label2";
            label2.Size = new Size(15, 15);
            label2.TabIndex = 4;
            label2.Text = "+";
            // 
            // button2
            // 
            button2.Location = new Point(664, 28);
            button2.Name = "button2";
            button2.Size = new Size(29, 23);
            button2.TabIndex = 5;
            button2.Text = "=";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // txt_result
            // 
            txt_result.AutoSize = true;
            txt_result.Location = new Point(699, 31);
            txt_result.Name = "txt_result";
            txt_result.Size = new Size(59, 15);
            txt_result.TabIndex = 6;
            txt_result.Text = "Resultado";
            txt_result.Click += txt_result_Click;
            // 
            // comboOP
            // 
            comboOP.FormattingEnabled = true;
            comboOP.Location = new Point(224, 140);
            comboOP.Name = "comboOP";
            comboOP.Size = new Size(45, 23);
            comboOP.TabIndex = 7;
            comboOP.SelectedIndexChanged += comboOP_SelectedIndexChanged_1;
            // 
            // txt_a
            // 
            txt_a.Location = new Point(12, 140);
            txt_a.Name = "txt_a";
            txt_a.Size = new Size(100, 23);
            txt_a.TabIndex = 3;
            txt_a.TextChanged += txt_a_TextChanged;
            // 
            // txt_b
            // 
            txt_b.Location = new Point(118, 140);
            txt_b.Name = "txt_b";
            txt_b.Size = new Size(100, 23);
            txt_b.TabIndex = 3;
            // 
            // button3
            // 
            button3.Location = new Point(275, 140);
            button3.Name = "button3";
            button3.Size = new Size(31, 23);
            button3.TabIndex = 8;
            button3.Text = "=";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // result_txt
            // 
            result_txt.AutoSize = true;
            result_txt.Location = new Point(312, 144);
            result_txt.Name = "result_txt";
            result_txt.Size = new Size(59, 15);
            result_txt.TabIndex = 6;
            result_txt.Text = "Resultado";
            result_txt.Click += result_txt_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(436, 9);
            label3.Name = "label3";
            label3.Size = new Size(37, 15);
            label3.TabIndex = 9;
            label3.Text = "Soma";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 113);
            label4.Name = "label4";
            label4.Size = new Size(70, 15);
            label4.TabIndex = 9;
            label4.Text = "Calculadora";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(448, 146);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 10;
            // 
            // button4
            // 
            button4.Location = new Point(554, 145);
            button4.Name = "button4";
            button4.Size = new Size(75, 23);
            button4.TabIndex = 11;
            button4.Text = " ";
            button4.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1318, 639);
            Controls.Add(button4);
            Controls.Add(textBox1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(button3);
            Controls.Add(comboOP);
            Controls.Add(result_txt);
            Controls.Add(txt_result);
            Controls.Add(button2);
            Controls.Add(label2);
            Controls.Add(txt_b);
            Controls.Add(text_digita2);
            Controls.Add(txt_a);
            Controls.Add(text_digitar);
            Controls.Add(button1);
            Controls.Add(txt_nome);
            Controls.Add(label1);
            Name = "Form1";
            Text = "=";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txt_nome;
        private Button button1;
        private TextBox text_digitar;
        private TextBox text_digita2;
        private Label label2;
        private Button button2;
        private Label txt_result;
        private ComboBox comboOP;
        private TextBox txt_a;
        private TextBox txt_b;
        private Button button3;
        private FolderBrowserDialog folderBrowserDialog1;
        private Label result_txt;
        private BindingSource bindingSource1;
        private Label label3;
        private Label label4;
        private TextBox textBox1;
        private Button button4;
    }
}
