using System.Windows.Forms;

namespace Lab_Report_4
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblName;
        private Label lblRoll;
        private Label lblCourse;
        private TextBox txtName;
        private TextBox txtRoll;
        private TextBox txtCourse;
        private Button btnShow;
        private Label lblResult;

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
            this.lblName = new Label();
            this.lblRoll = new Label();
            this.lblCourse = new Label();
            this.txtName = new TextBox();
            this.txtRoll = new TextBox();
            this.txtCourse = new TextBox();
            this.btnShow = new Button();
            this.lblResult = new Label();

            this.SuspendLayout();

            // lblName
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(50, 50);
            this.lblName.Text = "Name:";

            // lblRoll
            this.lblRoll.AutoSize = true;
            this.lblRoll.Location = new System.Drawing.Point(50, 100);
            this.lblRoll.Text = "Roll No:";

            // lblCourse
            this.lblCourse.AutoSize = true;
            this.lblCourse.Location = new System.Drawing.Point(50, 150);
            this.lblCourse.Text = "Course:";

            // txtName
            this.txtName.Location = new System.Drawing.Point(150, 50);
            this.txtName.Size = new System.Drawing.Size(150, 23);

            // txtRoll
            this.txtRoll.Location = new System.Drawing.Point(150, 100);
            this.txtRoll.Size = new System.Drawing.Size(150, 23);

            // txtCourse
            this.txtCourse.Location = new System.Drawing.Point(150, 150);
            this.txtCourse.Size = new System.Drawing.Size(150, 23);

            // btnShow
            this.btnShow.Location = new System.Drawing.Point(150, 200);
            this.btnShow.Size = new System.Drawing.Size(120, 30);
            this.btnShow.Text = "Show Details";
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);

            // lblResult
            this.lblResult.Location = new System.Drawing.Point(50, 250);
            this.lblResult.Size = new System.Drawing.Size(300, 100);

            // Form1
            this.ClientSize = new System.Drawing.Size(400, 400);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblRoll);
            this.Controls.Add(this.lblCourse);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.txtRoll);
            this.Controls.Add(this.txtCourse);
            this.Controls.Add(this.btnShow);
            this.Controls.Add(this.lblResult);
            this.Text = "Student Form";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}