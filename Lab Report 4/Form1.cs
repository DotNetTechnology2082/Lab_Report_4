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

        private void btnShow_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            string roll = txtRoll.Text;
            string course = txtCourse.Text;

            lblResult.Text = "Student Details:\n" +
                             "Name: " + name + "\n" +
                             "Roll No: " + roll + "\n" +
                             "Course: " + course;
        }
    }
}