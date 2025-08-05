namespace StudentProject
{
    partial class TeacherForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            ViewStudents = new Button();
            MarkAttendance = new Button();
            btnManageProfile = new Button();
            button5 = new Button();
            btnAssignGrades = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(389, 50);
            label1.Name = "label1";
            label1.Size = new Size(325, 38);
            label1.TabIndex = 0;
            label1.Text = "WELCOME, MR OTIENO";
            // 
            // ViewStudents
            // 
            ViewStudents.Font = new Font("Segoe UI", 12F);
            ViewStudents.Location = new Point(303, 144);
            ViewStudents.Name = "ViewStudents";
            ViewStudents.Size = new Size(177, 68);
            ViewStudents.TabIndex = 1;
            ViewStudents.Text = "View Students";
            ViewStudents.UseVisualStyleBackColor = true;
            ViewStudents.Click += button1_Click;
            // 
            // MarkAttendance
            // 
            MarkAttendance.Font = new Font("Segoe UI", 12F);
            MarkAttendance.Location = new Point(579, 144);
            MarkAttendance.Name = "MarkAttendance";
            MarkAttendance.Size = new Size(177, 66);
            MarkAttendance.TabIndex = 2;
            MarkAttendance.Text = "Mark Attendance";
            MarkAttendance.UseVisualStyleBackColor = true;
            MarkAttendance.Click += MarkAttendance_Click;
            // 
            // btnManageProfile
            // 
            btnManageProfile.Font = new Font("Segoe UI", 12F);
            btnManageProfile.Location = new Point(591, 269);
            btnManageProfile.Name = "btnManageProfile";
            btnManageProfile.Size = new Size(177, 66);
            btnManageProfile.TabIndex = 4;
            btnManageProfile.Text = "Edit Profile";
            btnManageProfile.UseVisualStyleBackColor = true;
            btnManageProfile.Click += btnManageProfile_Click;
            // 
            // button5
            // 
            button5.Font = new Font("Segoe UI", 12F);
            button5.Location = new Point(435, 390);
            button5.Name = "button5";
            button5.Size = new Size(186, 72);
            button5.TabIndex = 5;
            button5.Text = "Logout";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // btnAssignGrades
            // 
            btnAssignGrades.Font = new Font("Segoe UI", 12F);
            btnAssignGrades.Location = new Point(303, 269);
            btnAssignGrades.Name = "btnAssignGrades";
            btnAssignGrades.Size = new Size(177, 72);
            btnAssignGrades.TabIndex = 6;
            btnAssignGrades.Text = "Assign Grades";
            btnAssignGrades.UseVisualStyleBackColor = true;
            btnAssignGrades.Click += btnAssignGrades_Click;
            // 
            // TeacherForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1163, 544);
            Controls.Add(btnAssignGrades);
            Controls.Add(button5);
            Controls.Add(btnManageProfile);
            Controls.Add(MarkAttendance);
            Controls.Add(ViewStudents);
            Controls.Add(label1);
            Name = "TeacherForm";
            Text = "TeacherForm";
            Load += TeacherForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button ViewStudents;
        private Button MarkAttendance;
        private Button button3;
        private Button btnManageProfile;
        private Button button5;
        private Button btnAssignGrades;
    }
}