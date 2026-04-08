namespace Lab_Report_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text;
            string roll = textBox2.Text;
            string course = textBox3.Text;

            // Check if fields are empty
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(roll) ||
                string.IsNullOrWhiteSpace(course))
            {
                MessageBox.Show("Please fill all the fields!",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            // Success message
            MessageBox.Show("Successfully Sent!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

            // Optional: Clear fields after submission
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();

            // Optional: Focus back to first field
            textBox1.Focus();
        }
    }
}

    