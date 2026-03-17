namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboOP.Items.AddRange(new object[] { ' ', '+', '-', '*', '/' });
            comboOP.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nome = txt_nome.Text;

            if (nome == "")
            {
                MessageBox.Show("Por favor, preencha o campo nome", "Campo Vazio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_nome.Focus();

            }
            else
            {
                MessageBox.Show($"Bem vindo, {nome}", "Sistema");
                this.Close();
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

            if (!int.TryParse(text_digitar.Text.Trim(), out int n1))
            {

                MessageBox.Show("Por favor, digite um número inteiro válido no primeiro campo.", "Valor inválido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                text_digitar.Focus();
                text_digitar.SelectAll();
                return;

            }
            if (!int.TryParse(text_digita2.Text.Trim(), out int n2))
            {
                MessageBox.Show("Por favor, digite um número inteiro válido no primeiro campo.", "Valor inválido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                text_digita2.Focus();
                text_digita2.SelectAll();
                return;
            }

            var resultado = n1 + n2;
            txt_result.Text = resultado.ToString();
        }

        private void txt_a_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txt_a.Text.Trim(), out decimal a))
            {

                MessageBox.Show("Digite um número válido no primeiro campo.", "Valor inválido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txt_a.Focus();
                txt_a.SelectAll();
                return;
            }
            if (!decimal.TryParse(txt_b.Text.Trim(), out decimal b))
            {

                MessageBox.Show("Digite um número válido no segundo campo.", "Valor inválido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txt_b.Focus();
                txt_b.SelectAll();
                return;

            }


            string op = comboOP.SelectedItem.ToString();
            if (string.IsNullOrWhiteSpace(op))
            {

                MessageBox.Show("Selecione uma operação.", "Operação inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;

            }

            decimal resultado;
            switch (op)
            {
                case "+":
                    resultado = a + b;
                    break;

                case "-":
                    resultado = a - b;
                    break;

                case "*":
                    resultado = a * b;
                    break;

                case "/":
                    if (b == 0)
                    {
                        MessageBox.Show("Não é possível dividir por zero.", "Erro de operação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txt_b.Focus();
                        txt_b.SelectAll();
                        return;
                    }
                    resultado = a / b;
                    break;

                default:
                    MessageBox.Show("Operação não reconhecida.",
                                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
            }

            result_txt.Text = resultado.ToString();

        }

        private void comboOP_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void result_txt_Click(object sender, EventArgs e)
        {

        }

        private void text_digitar_TextChanged(object sender, EventArgs e)
        {

        }

        private void text_digita2_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_result_Click(object sender, EventArgs e)
        {

        }

        private void comboOP_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
    }
}
