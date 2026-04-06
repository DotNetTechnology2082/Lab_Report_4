using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Lab_Report_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)

        {
            string name = txtName.Text;
            string roll = txtRoll.Text;
            string number = txtNumber.Text;
            string course = txtCourse.Text;

            MessageBox.Show(
                "Name: " + name + "\n" +
                "Roll No: " + roll + "\n" +
                "Number: " + number + "\n" +
                "Course: " + course
            );
        }
    }
}
