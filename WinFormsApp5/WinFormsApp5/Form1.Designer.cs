namespace WinFormsApp5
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
            txt_soma = new TextBox();
            txt_soma2 = new TextBox();
            btn_resultado = new Button();
            label = new Label();
            groupBox1 = new GroupBox();
            combo_op = new ComboBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // txt_soma
            // 
            txt_soma.Location = new Point(28, 78);
            txt_soma.Name = "txt_soma";
            txt_soma.Size = new Size(100, 23);
            txt_soma.TabIndex = 0;
            txt_soma.TextChanged += txt_soma_TextChanged;
            // 
            // txt_soma2
            // 
            txt_soma2.Location = new Point(134, 78);
            txt_soma2.Name = "txt_soma2";
            txt_soma2.Size = new Size(100, 23);
            txt_soma2.TabIndex = 1;
            // 
            // btn_resultado
            // 
            btn_resultado.Location = new Point(240, 77);
            btn_resultado.Name = "btn_resultado";
            btn_resultado.Size = new Size(75, 23);
            btn_resultado.TabIndex = 7;
            btn_resultado.Text = "=";
            btn_resultado.UseVisualStyleBackColor = true;
            btn_resultado.Click += btn_resultado_Click;
            // 
            // label
            // 
            label.AutoSize = true;
            label.Location = new Point(321, 81);
            label.Name = "label";
            label.Size = new Size(56, 15);
            label.TabIndex = 8;
            label.Text = "resultado";
            label.Click += label_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(combo_op);
            groupBox1.Controls.Add(label);
            groupBox1.Controls.Add(txt_soma);
            groupBox1.Controls.Add(btn_resultado);
            groupBox1.Controls.Add(txt_soma2);
            groupBox1.Location = new Point(145, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(458, 364);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "Calculadora";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // combo_op
            // 
            combo_op.FormattingEnabled = true;
            combo_op.Location = new Point(82, 107);
            combo_op.Name = "combo_op";
            combo_op.Size = new Size(121, 23);
            combo_op.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txt_soma;
        private TextBox txt_soma2;
        private Button btn_resultado;
        private Label label;
        private GroupBox groupBox1;
        private ComboBox combo_op;
    }
}
