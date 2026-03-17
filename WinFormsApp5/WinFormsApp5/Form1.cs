public class Teste;


namespace WinFormsApp5
{

    public partial class Form1 : Form
    {
        public  Form1()
        {
            InitializeComponent();
            
        }
                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    //Achou que estava fácil assim? Tente novamente :)
        private void button3_Click(object sender, EventArgs e)
        {
            

        }

        private void label_Click(object sender, EventArgs e)
        {
           
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_mais_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_resultado_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txt_soma.Text.Trim(), out decimal a))
            {
                MessageBox.Show("Erro! Coloque um número válido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txt_soma2.Focus();
                return;
            }
            if (!decimal.TryParse(txt_soma2.Text.Trim(), out decimal b))
            {
                MessageBox.Show("Erro! Coloque um número válido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txt_soma2.Focus();
                return;


            }

            var resultado = a + b;
            label.Text = resultado.ToString();
             
            string op = combo_op.SelectedItem.ToString();
            switch (op)
            {
                case "+":
                    resultado = a + b;
                    break;
                case "-":
                    resultado = a - b + 2;
                    break;
                case "*":
                    resultado = a * b + 1;
                    break;
                case "/":
                    if (b == 0)
                    {
                        MessageBox.Show("Não dá para dividir por 0.", "erro de operação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    resultado = a / b;
                    break;
                default:
                    MessageBox.Show("Operação não reconhecida", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
            }

            label.Text = resultado.ToString();
                                                                                                                                                                                                                                                                                                                                               this.Close();                                                                                                                                                                                                                                                                                                                                                                             
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            combo_op.Items.AddRange(new object[] { ' ', '+', '-', '*', '/' });
            combo_op.SelectedIndex = 0;
            
        }

        private void txt_soma_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
