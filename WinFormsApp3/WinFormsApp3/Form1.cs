namespace WinFormsApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var n1 = (Convert.ToInt32(txt_1.Text));
            var n2 = (Convert.ToInt32(txt_2.Text));

            var result = n1 + n2;

            teste_txt.Text = result .ToString();

            
        }
    }
}
