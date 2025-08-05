namespace StudentProject
{
    partial class AssignGradesForm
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
            comboBoxStudent = new ComboBox();
            comboBoxSubject = new ComboBox();
            textBoxGrade = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(479, 45);
            label1.Name = "label1";
            label1.Size = new Size(201, 38);
            label1.TabIndex = 0;
            label1.Text = "Assign Grades";
            label1.Click += label1_Click;
            // 
            // comboBoxStudent
            // 
            comboBoxStudent.FormattingEnabled = true;
            comboBoxStudent.Location = new Point(269, 146);
            comboBoxStudent.Name = "comboBoxStudent";
            comboBoxStudent.Size = new Size(606, 28);
            comboBoxStudent.TabIndex = 1;
            // 
            // comboBoxSubject
            // 
            comboBoxSubject.FormattingEnabled = true;
            comboBoxSubject.Location = new Point(268, 237);
            comboBoxSubject.Name = "comboBoxSubject";
            comboBoxSubject.Size = new Size(607, 28);
            comboBoxSubject.TabIndex = 2;
            // 
            // textBoxGrade
            // 
            textBoxGrade.Location = new Point(275, 339);
            textBoxGrade.Name = "textBoxGrade";
            textBoxGrade.Size = new Size(600, 27);
            textBoxGrade.TabIndex = 3;
            // 
            // AssignGradesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1192, 590);
            Controls.Add(textBoxGrade);
            Controls.Add(comboBoxSubject);
            Controls.Add(comboBoxStudent);
            Controls.Add(label1);
            Name = "AssignGradesForm";
            Text = "AssignGradesForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox comboBoxStudent;
        private ComboBox comboBoxSubject;
        private TextBox textBoxGrade;
    }
}