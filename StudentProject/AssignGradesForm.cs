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
    public partial class AssignGradesForm : Form
    {
        public AssignGradesForm()
        {
            InitializeComponent();
            LoadStudents();
            LoadSubjects();
        }
        private void LoadStudents()
        {
            // Replace with real student data
            comboBoxStudent.Items.Add("John Doe");
            comboBoxStudent.Items.Add("Jane Smith");
        }

        private void LoadSubjects()
        {
            // Replace with real subject data
            comboBoxSubject.Items.Add("Math");
            comboBoxSubject.Items.Add("Science");
        }
        private void btnSubmitGrade_Click(object sender, EventArgs e)
        {
            string student = comboBoxStudent.SelectedItem.ToString();
            string subject = comboBoxSubject.SelectedItem.ToString();
            string grade = textBoxGrade.Text;

            // Save grade to DB or file (pseudo)
            MessageBox.Show($"Grade '{grade}' for '{subject}' submitted for '{student}'");
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
