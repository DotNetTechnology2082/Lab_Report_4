using System;
using System.Windows.Forms;

namespace Lab_Report_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // This method handles the logic when the "Display Data" button is clicked
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            // 1. Get the values from the TextBoxes and ComboBox
            string name = txtName.Text;
            string roll = txtRoll.Text;
            string course = cmbCourse.SelectedItem?.ToString();

            // 2. Simple Validation: Check if the user left anything blank
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(roll) || string.IsNullOrWhiteSpace(course))
            {
                MessageBox.Show("Please enter all details (Name, Roll, and Course).", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                // 3. Create the formatted string
                string info = $"--- Student Information ---\n\n" +
                              $"Name: {name}\n" +
                              $"Roll Number: {roll}\n" +
                              $"Course: {course}";

                // 4. Display the result in a Popup Box
                MessageBox.Show(info, "Submission Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
