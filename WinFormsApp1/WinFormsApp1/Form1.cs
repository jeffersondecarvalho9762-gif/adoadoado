namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //Adicionar itens/opções
            lista_ecivil.Items.Add("Solteiro(a)");
            lista_ecivil.Items.Add("Casado(a)");
            lista_ecivil.Items.Add("Viúvo(a)");
            lista_ecivil.Items.Add("Divorciado(a)");
            lista_ecivil.Items.Add("Uma abroba");

            lista_ecivil.SelectedIndex = 0;
        }

        private void label1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Form carregado");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var resposta = MessageBox.Show("Concluído?", "sistema blau", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resposta == DialogResult.Yes)
            {
                MessageBox.Show("Finalizado. Olá " + txt_nome.Text);
                this.Close();
            }
            else
            {
                MessageBox.Show("Não finalizado");

            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string nome = txt_nome.Text;
            MessageBox.Show("Colocar nome em " + nome, "Question");
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txt_nome_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Adicionar itens/opções


        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            string botao = lista_ecivil.SelectedItem.ToString();
            MessageBox.Show($"O ser é {botao}");
            this.Close();
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked && checkBox2.Checked && checkBox3.Checked)
            {
                MessageBox.Show("O usuário possui tudo");
            }
            else if (checkBox2.Checked && checkBox3.Checked)
            {
                MessageBox.Show("O usuário possui moto e pernas");
            }
            else if (checkBox1.Checked && checkBox3.Checked)
            {
                MessageBox.Show("O usuário possui carro e pernas");
            }
            else if (checkBox1.Checked && checkBox2.Checked)
            {
                MessageBox.Show("O usuário possui carro e moto");
            }
            else if (checkBox1.Checked)
            {
                MessageBox.Show("O usuário possui carro");
            }
            else if (checkBox2.Checked)
            {
                MessageBox.Show("O usuário possui moto");
            }
            else if (checkBox3.Checked)
            {
                MessageBox.Show("O usuário pernas");
            }



        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
