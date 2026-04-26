
namespace Lab_Report_4
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            name = new TextBox();
            rollno = new TextBox();
            course = new TextBox();
            submitBtn = new Button();
            lblOutput = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(319, 23);
            label1.Name = "label1";
            label1.Size = new Size(86, 15);
            label1.TabIndex = 0;
            label1.Text = "Student Details";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(152, 83);
            label2.Name = "label2";
            label2.Size = new Size(45, 15);
            label2.TabIndex = 1;
            label2.Text = "Name: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(147, 125);
            label3.Name = "label3";
            label3.Size = new Size(80, 15);
            label3.TabIndex = 2;
            label3.Text = "Roll Number: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(147, 164);
            label4.Name = "label4";
            label4.Size = new Size(50, 15);
            label4.TabIndex = 3;
            label4.Text = "Course: ";
            // 
            // name
            // 
            name.Location = new Point(285, 75);
            name.Name = "name";
            name.Size = new Size(100, 23);
            name.TabIndex = 4;
            // 
            // rollno
            // 
            rollno.AccessibleName = "";
            rollno.Location = new Point(285, 117);
            rollno.Name = "rollno";
            rollno.Size = new Size(100, 23);
            rollno.TabIndex = 5;
            // 
            // course
            // 
            course.AccessibleName = "";
            course.Location = new Point(285, 164);
            course.Name = "course";
            course.Size = new Size(100, 23);
            course.TabIndex = 6;
            // 
            // submitBtn
            // 
            submitBtn.AccessibleName = "";
            submitBtn.Location = new Point(250, 223);
            submitBtn.Name = "submitBtn";
            submitBtn.Size = new Size(75, 23);
            submitBtn.TabIndex = 7;
            submitBtn.Text = "Submit";
            submitBtn.UseVisualStyleBackColor = true;
            submitBtn.Click += submitBtn_Click;
            // 
            // lblOutput
            // 
            lblOutput.AutoSize = true;
            lblOutput.Location = new Point(146, 276);
            lblOutput.Name = "lblOutput";
            lblOutput.Size = new Size(51, 15);
            lblOutput.TabIndex = 8;
            lblOutput.Text = "Output: ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblOutput);
            Controls.Add(submitBtn);
            Controls.Add(course);
            Controls.Add(rollno);
            Controls.Add(name);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox name;
        private TextBox rollno;
        private TextBox course;
        private Button submitBtn;
        private Label lblOutput;
    }
}