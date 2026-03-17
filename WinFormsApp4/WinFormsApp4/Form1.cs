namespace WinFormsApp4
{
    public partial class Form1 : Form
    {
        List<string> nomes = new List<string>();
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            string nome = txt_nome.Text;
            if (!string.IsNullOrEmpty(nome))
            {
                nomes.Add(nome);
                lista_nomes.Items.Add(nome);
                txt_nome.Clear();
                txt_nome.Focus ();
            }


        }

        private void btn_remover_Click(object sender, EventArgs e)
        {
            if(lista_nomes.SelectedItem  != null)
            {
                string nomeAdd = lista_nomes.SelectedItem.ToString();

                nomes.Remove(nomeAdd);
                lista_nomes.Items.Remove(nomeAdd);
            }
        }
    }
}
