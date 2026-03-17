namespace WinFormsApp4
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
            txt_nome = new TextBox();
            btn_add = new Button();
            lista_nomes = new ListBox();
            btn_remover = new Button();
            SuspendLayout();
            // 
            // txt_nome
            // 
            txt_nome.Location = new Point(294, 87);
            txt_nome.Name = "txt_nome";
            txt_nome.Size = new Size(120, 23);
            txt_nome.TabIndex = 0;
            txt_nome.TextChanged += textBox1_TextChanged;
            // 
            // btn_add
            // 
            btn_add.Location = new Point(294, 116);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(120, 23);
            btn_add.TabIndex = 1;
            btn_add.Text = "Adicionar nome";
            btn_add.UseVisualStyleBackColor = true;
            btn_add.Click += btn_add_Click;
            // 
            // lista_nomes
            // 
            lista_nomes.FormattingEnabled = true;
            lista_nomes.ItemHeight = 15;
            lista_nomes.Location = new Point(294, 145);
            lista_nomes.Name = "lista_nomes";
            lista_nomes.Size = new Size(120, 94);
            lista_nomes.TabIndex = 2;
            // 
            // btn_remover
            // 
            btn_remover.Location = new Point(294, 245);
            btn_remover.Name = "btn_remover";
            btn_remover.Size = new Size(120, 23);
            btn_remover.TabIndex = 3;
            btn_remover.Text = "Remover nome";
            btn_remover.UseVisualStyleBackColor = true;
            btn_remover.Click += btn_remover_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_remover);
            Controls.Add(lista_nomes);
            Controls.Add(btn_add);
            Controls.Add(txt_nome);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txt_nome;
        private Button btn_add;
        private ListBox lista_nomes;
        private Button btn_remover;
    }
}
