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
    public partial class ViewStudentsForm : Form
    {
        private TeacherForm teacherForm;
        public ViewStudentsForm(TeacherForm form)
        {
            InitializeComponent();
            teacherForm = form;
            LoadStudents();
          
        }
        private void LoadStudents()
        {
            // You can replace this with actual DB data
            DataTable table = new DataTable();
            table.Columns.Add("Student ID");
            table.Columns.Add("Name");
            table.Columns.Add("Class");
            table.Columns.Add("Email");

            table.Rows.Add("S001", "John Doe", "Form 3", "john@example.com");
            table.Rows.Add("S002", "Jane Smith", "Form 2", "jane@example.com");
            table.Rows.Add("ST003", "Cynthia Njeri", "Form 3", "cynthia.njeri@example.com");
            table.Rows.Add("ST004", "Daniel Kiptoo", "Form 1", "daniel.kiptoo@example.com");
            table.Rows.Add("ST005", "Eva Wambui", "Form 4", "eva.wambui@example.com");
            table.Rows.Add("ST006", "Felix Muthoni", "Form 2", "felix.muthoni@example.com");
            table.Rows.Add("ST007", "Grace Achieng", "Form 3", "grace.achieng@example.com");
            table.Rows.Add("ST008", "Henry Kariuki", "Form 1", "henry.kariuki@example.com");
            table.Rows.Add("ST009", "Ivy Nyambura", "Form 2", "ivy.nyambura@example.com");
            table.Rows.Add("ST010", "James Maina", "Form 4", "james.maina@example.com");
            table.Rows.Add("ST011", "Kevin Wekesa", "Form 3", "kevin.wekesa@example.com");
            table.Rows.Add("ST012", "Lilian Chebet", "Form 2", "lilian.chebet@example.com");
            table.Rows.Add("ST013", "Mike Barasa", "Form 1", "mike.barasa@example.com");
            table.Rows.Add("ST014", "Nancy Ndungu", "Form 4", "nancy.ndungu@example.com");
            table.Rows.Add("ST015", "Oscar Kipchoge", "Form 2", "oscar.kipchoge@example.com");
            table.Rows.Add("ST016", "Pamela Akinyi", "Form 3", "pamela.akinyi@example.com");
            table.Rows.Add("ST017", "Quincy Wanjiku", "Form 1", "quincy.wanjiku@example.com");
            table.Rows.Add("ST018", "Robert Kamau", "Form 4", "robert.kamau@example.com");
            table.Rows.Add("ST019", "Susan Moraa", "Form 2", "susan.moraa@example.com");
            table.Rows.Add("ST020", "Tony Ouma", "Form 3", "tony.ouma@example.com");

            dataGridView1.DataSource = table;
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            teacherForm.Show();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide(); // Hide the ViewStudentsForm
            teacherForm.Show();
        }
    }
}
