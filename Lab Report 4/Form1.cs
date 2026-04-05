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

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text;
            string roll = textBox2.Text;
            string course = textBox3.Text;

            label4.Text = "Name: " + name + "\n" +
                          "Roll: " + roll + "\n" +
                          "Course: " + course;
        }

        // Optional (can keep empty)
        private void btnShow_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
    }
}