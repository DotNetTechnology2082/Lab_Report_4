using System.Xml.Linq;

namespace Lab_Report_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text;
            string roll = textBox2.Text;
            string course = textBox3.Text;

            lblResult.Text = "Name:" + name +
                "\nRollNo:" + roll +
                "\nCourse:" + course;

        }
    }
}
