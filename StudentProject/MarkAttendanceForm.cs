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
    public partial class MarkAttendanceForm : Form
    {
        private TeacherForm teacherForm;
        public MarkAttendanceForm(TeacherForm form)
        {
            InitializeComponent();
            teacherForm = form;
            InitializeAttendanceGrid();
        }
        private void InitializeAttendanceGrid()
        {
            DataTable table = new DataTable();
            table.Columns.Add("Student ID");
            table.Columns.Add("Name");
            table.Columns.Add("Class");
            table.Columns.Add("Email");
            table.Columns.Add("Present", typeof(bool));
            table.Columns.Add("Late", typeof(bool));
            table.Columns.Add("Absent", typeof(bool));

            // Sample 20 students
            string[,] students = new string[,]
            {
                        {"1001", "Alice Mwangi", "Form 1", "alice@example.com"},
                        {"1002", "Brian Otieno", "Form 2", "brian@example.com"},
                        {"1003", "Clara Wanjiru", "Form 3", "clara@example.com"},
                        {"1004", "David Kiptoo", "Form 1", "david@example.com"},
                        {"1005", "Eva Mutiso", "Form 4", "eva@example.com"},
                        {"1006", "Felix Njuguna", "Form 2", "felix@example.com"},
                        {"1007", "Grace Achieng", "Form 3", "grace@example.com"},
                        {"1008", "Henry Kibet", "Form 1", "henry@example.com"},
                        {"1009", "Ivy Wairimu", "Form 2", "ivy@example.com"},
                        {"1010", "John Kamau", "Form 3", "john@example.com"},
                        {"1011", "Kevin Kiprono", "Form 4", "kevin@example.com"},
                        {"1012", "Lilian Njeri", "Form 1", "lilian@example.com"},
                        {"1013", "Martin Mwangi", "Form 2", "martin@example.com"},
                        {"1014", "Nancy Atieno", "Form 3", "nancy@example.com"},
                        {"1015", "Oscar Kiplangat", "Form 4", "oscar@example.com"},
                        {"1016", "Pauline Wambui", "Form 1", "pauline@example.com"},
                        {"1017", "Quinton Ndungu", "Form 2", "quinton@example.com"},
                        {"1018", "Rita Nyambura", "Form 3", "rita@example.com"},
                        {"1019", "Samuel Ouma", "Form 4", "samuel@example.com"},
                        {"1020", "Tracy Muthoni", "Form 1", "tracy@example.com"},
                            };

            for (int i = 0; i < 20; i++)
            {
                table.Rows.Add(students[i, 0], students[i, 1], students[i, 2], students[i, 3], false, false, false);
            }

            attendanceGridView.DataSource = table;

            // Optional: Resize columns for better UI
            //attendanceGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            teacherForm.Show();
        }
    }
}
