namespace StudentProject
{
    partial class MarkAttendanceForm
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
            panel1 = new Panel();
            attendanceGridView = new DataGridView();
            btnBack = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)attendanceGridView).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(552, 33);
            label1.Name = "label1";
            label1.Size = new Size(244, 38);
            label1.TabIndex = 0;
            label1.Text = "Mark Attendance";
            label1.Click += label1_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(attendanceGridView);
            panel1.Location = new Point(148, 114);
            panel1.Name = "panel1";
            panel1.Size = new Size(1006, 440);
            panel1.TabIndex = 1;
            // 
            // attendanceGridView
            // 
            attendanceGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            attendanceGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            attendanceGridView.Dock = DockStyle.Fill;
            attendanceGridView.Location = new Point(0, 0);
            attendanceGridView.Name = "attendanceGridView";
            attendanceGridView.RowHeadersWidth = 51;
            attendanceGridView.Size = new Size(1006, 440);
            attendanceGridView.TabIndex = 0;
            // 
            // btnBack
            // 
            btnBack.Font = new Font("Segoe UI", 14F);
            btnBack.Location = new Point(492, 589);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(285, 45);
            btnBack.TabIndex = 2;
            btnBack.Text = "Back to Main Menu";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // MarkAttendanceForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1292, 646);
            Controls.Add(btnBack);
            Controls.Add(panel1);
            Controls.Add(label1);
            Name = "MarkAttendanceForm";
            Text = "MarkAttendanceForm";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)attendanceGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private DataGridView attendanceGridView;
        private Button btnBack;
    }
}