using static System.Net.Mime.MediaTypeNames;

namespace Lab_Report_4
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblName;
        private Label lblRoll;
        private Label lblNumber;
        private Label lblCourse;
        private TextBox txtName;
        private TextBox txtRoll;
        private TextBox txtNumber;
        private TextBox txtCourse;
        private Button btnSubmit;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblName = new Label();
            lblRoll = new Label();
            lblNumber = new Label();
            lblCourse = new Label();
            txtName = new TextBox();
            txtRoll = new TextBox();
            txtNumber = new TextBox();
            txtCourse = new TextBox();
            btnSubmit = new Button();

            SuspendLayout();

            // Name Label
            lblName.AutoSize = true;
            lblName.Location = new Point(180, 80);
            lblName.Text = "Name";

            // Name TextBox
            txtName.Location = new Point(300, 80);
            txtName.Size = new Size(150, 27);

            // Roll Label
            lblRoll.AutoSize = true;
            lblRoll.Location = new Point(180, 130);
            lblRoll.Text = "Roll No";

            // Roll TextBox
            txtRoll.Location = new Point(300, 130);
            txtRoll.Size = new Size(150, 27);

            // Number Label
            lblNumber.AutoSize = true;
            lblNumber.Location = new Point(180, 180);
            lblNumber.Text = "Number";

            // Number TextBox
            txtNumber.Location = new Point(300, 180);
            txtNumber.Size = new Size(150, 27);

            // Course Label
            lblCourse.AutoSize = true;
            lblCourse.Location = new Point(180, 230);
            lblCourse.Text = "Course";

            // Course TextBox
            txtCourse.Location = new Point(300, 230);
            txtCourse.Size = new Size(150, 27);

            // Submit Button
            btnSubmit.Location = new Point(300, 290);
            btnSubmit.Size = new Size(100, 30);
            btnSubmit.Text = "Submit";
            btnSubmit.Click += new EventHandler(this.button1_Click);

            // Form
            ClientSize = new Size(700, 400);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(lblRoll);
            Controls.Add(txtRoll);
            Controls.Add(lblNumber);
            Controls.Add(txtNumber);
            Controls.Add(lblCourse);
            Controls.Add(txtCourse);
            Controls.Add(btnSubmit);

            Text = "Student Form";

            ResumeLayout(false);
            PerformLayout();
        }
    }
}