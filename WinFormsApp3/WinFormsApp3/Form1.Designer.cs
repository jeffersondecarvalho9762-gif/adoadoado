namespace WinFormsApp3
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
            teste_txt = new Label();
            txt_1 = new TextBox();
            txt_2 = new TextBox();
            label2 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // teste_txt
            // 
            teste_txt.AutoSize = true;
            teste_txt.Location = new Point(345, 85);
            teste_txt.Name = "teste_txt";
            teste_txt.Size = new Size(59, 15);
            teste_txt.TabIndex = 0;
            teste_txt.Text = "Resultado";
            // 
            // txt_1
            // 
            txt_1.Location = new Point(66, 82);
            txt_1.Name = "txt_1";
            txt_1.Size = new Size(100, 23);
            txt_1.TabIndex = 1;
            // 
            // txt_2
            // 
            txt_2.Location = new Point(211, 82);
            txt_2.Name = "txt_2";
            txt_2.Size = new Size(100, 23);
            txt_2.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(180, 85);
            label2.Name = "label2";
            label2.Size = new Size(15, 15);
            label2.TabIndex = 3;
            label2.Text = "+";
            // 
            // button1
            // 
            button1.Location = new Point(317, 81);
            button1.Name = "button1";
            button1.Size = new Size(22, 23);
            button1.TabIndex = 4;
            button1.Text = "=";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(txt_2);
            Controls.Add(txt_1);
            Controls.Add(teste_txt);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label teste_txt;
        private TextBox txt_1;
        private TextBox txt_2;
        private Label label2;
        private Button button1;
    }
}
