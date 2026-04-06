namespace Lab_Report_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string Name = textBox1.Text;
            string RollNo = textBox2.Text;
            string Course = maskedTextBox1.Text;

            label4.Text= $"Name: {Name}\nRoll No.: {RollNo}\nCourse: {Course}";

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
