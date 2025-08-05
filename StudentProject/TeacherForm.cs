using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentProject
{
    public partial class TeacherForm : Form
    {
        public TeacherForm()
        {
            InitializeComponent();
        }

        private void TeacherForm_Load(object sender, EventArgs e)
        {
            this.Text = "Teacher Dashboard";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ViewStudentsForm viewForm = new ViewStudentsForm(this);  // pass current TeacherForm
            viewForm.ShowDialog();
        }

        private void MarkAttendance_Click(object sender, EventArgs e)
        {
            MarkAttendanceForm attendanceForm = new MarkAttendanceForm(this);  // pass current TeacherForm
            attendanceForm.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();

            // Show the login form (Form1)
            Form1 loginForm = new Form1();
            loginForm.Show();

            // Close the current (dashboard/home) form

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void btnAssignGrades_Click(object sender, EventArgs e)
        {
            AssignGradesForm gradeForm = new AssignGradesForm();
            gradeForm.ShowDialog();
        }

        private void btnManageProfile_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Request to Manage Profile Has Been Received");
        }
    }
}
