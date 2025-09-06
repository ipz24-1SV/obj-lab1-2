namespace WinFormsApp16
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBoxS_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxS1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxS2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string S = textBoxS.Text;   // основний рядок
            string S1 = textBoxS1.Text; // що шукаємо
            string S2 = textBoxS2.Text; // на що замінюємо

            int index = S.IndexOf(S1);
            if (index != -1)
            {
                string result = S.Substring(0, index) + S2 + S.Substring(index + S1.Length);
                labelResult.Text = "Результат: " + result;
            }
            else
            {
                labelResult.Text = "S1 не знайдено у рядку S.";
            }
        }
    }
}
