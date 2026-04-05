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

        private void submitBtn_Click(object sender, EventArgs e)
        {
            string Name = name.Text;
            string Roll = rollno.Text;
            string Course = course.Text;

            lblOutput.Text = $"Name: {Name}\nRoll No: {Roll}\nCourse: {Course}";
        }

        
    }
}
