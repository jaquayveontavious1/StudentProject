using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static StudentProject.StudentForm;

namespace StudentProject
{
    public partial class StudentForm : Form

    {
        private List<Assignment> assignments = new List<Assignment>();

        public StudentForm()
        {
            InitializeComponent();
            //dataGridView1.CellMouseEnter += dataGridView1_CellMouseEnter;
            //InitializeGrid();
            LoadTimetable();
            LoadSampleAssignments();
            LoadSampleAttendance();
        }
        private List<AttendanceRecord> attendanceRecords = new List<AttendanceRecord>();
        private void LoadSampleAttendance()
        {
            attendanceRecords = new List<AttendanceRecord>
    {
        new AttendanceRecord { Date = "2025-08-01", Subject = "Math", Status = "Present" },
        new AttendanceRecord { Date = "2025-08-01", Subject = "English", Status = "Present" },
        new AttendanceRecord { Date = "2025-08-02", Subject = "Science", Status = "Present" },
        new AttendanceRecord { Date = "2025-08-03", Subject = "History", Status = "Present" },
        new AttendanceRecord { Date = "2025-08-04", Subject = "Geography", Status = "Present" },
        new AttendanceRecord { Date = "2025-08-05", Subject = "Biology", Status = "Present" },
        new AttendanceRecord { Date = "2025-08-06", Subject = "Math", Status = "Present" },
        new AttendanceRecord { Date = "2025-08-06", Subject = "English", Status = "Present" },
        new AttendanceRecord { Date = "2025-08-07", Subject = "Science", Status = "Late" },
        new AttendanceRecord { Date = "2025-08-08", Subject = "History", Status = "Absent" },
        new AttendanceRecord { Date = "2025-08-09", Subject = "Geography", Status = "Present" },
        new AttendanceRecord { Date = "2025-08-10", Subject = "Biology", Status = "Absent" },
        new AttendanceRecord { Date = "2025-08-11", Subject = "Math", Status = "Present" },
        new AttendanceRecord { Date = "2025-08-12", Subject = "English", Status = "Present" },
        new AttendanceRecord { Date = "2025-08-13", Subject = "Science", Status = "Present" }
    };

            dgvAttendance.DataSource = null;
            dgvAttendance.DataSource = attendanceRecords;

            CalculateAttendanceProgress();
        }
        private void CalculateAttendanceProgress()
        {
            int total = attendanceRecords.Count;
            int presentCount = attendanceRecords.Count(r => r.Status == "Present");

            int percent = total == 0 ? 0 : (int)((presentCount / (double)total) * 100);

            progressAttendance.Value = percent;
            lblAttendancePercent.Text = $"{percent}% Attendance";
        }
        public class AttendanceRecord
        {
            public string Date { get; set; }
            public string Subject { get; set; }
            public string Status { get; set; } // Present, Absent, Late
        }
        public class Assignment
        {
            public string Title { get; set; }
            public string DueDate { get; set; }
            public string Status { get; set; }
        }
        private void LoadSampleAssignments()
        {
            assignments = new List<Assignment>
    {
                new Assignment { Title = "Math Homework", DueDate = "2025-08-05", Status = "Pending" },
                new Assignment { Title = "History Essay", DueDate = "2025-08-06", Status = "Submitted" },
                new Assignment { Title = "Science Project", DueDate = "2025-08-10", Status = "Pending" },
                new Assignment { Title = "English Composition", DueDate = "2025-08-07", Status = "Pending" },
                new Assignment { Title = "Biology Lab", DueDate = "2025-08-09", Status = "Submitted" },
                new Assignment { Title = "Geography Assignment", DueDate = "2025-08-11", Status = "Pending" },
                new Assignment { Title = "Computer Studies", DueDate = "2025-08-08", Status = "Submitted" },
                new Assignment { Title = "Chemistry Questions", DueDate = "2025-08-12", Status = "Pending" }
    };

            dgvAssignments.DataSource = null;
            dgvAssignments.DataSource = assignments;
        }




        private void StudentForm_Load(object sender, EventArgs e)
        {
            // SetupTimetable();
        }
        private void LoadTimetable()
        {
            // Set up columns (Days)
            dataGridView1.ColumnCount = 6;
            dataGridView1.Columns[0].Name = "Time";
            dataGridView1.Columns[1].Name = "Monday";
            dataGridView1.Columns[2].Name = "Tuesday";
            dataGridView1.Columns[3].Name = "Wednesday";
            dataGridView1.Columns[4].Name = "Thursday";
            dataGridView1.Columns[5].Name = "Friday";

            // Set row height
            dataGridView1.RowTemplate.Height = 50;

            // Add time slots
            string[] times = { "8:00 - 9:00", "9:00 - 10:00", "10:00 - 11:00", "11:00 - 12:00", "12:00 - 1:00", "2:00 - 3:00", "3:00 - 4:00" };

            foreach (string time in times)
            {
                dataGridView1.Rows.Add(time, "", "", "", "", "");
            }

            // Example timetable data
            SetCell(0, 1, "Biology", Color.LightGreen, "Teacher: Mrs. Achieng\nRoom: Bio Lab");
            SetCell(1, 2, "Physics", Color.Plum, "Teacher: Mr. Mwangi\nRoom: Sci 2");
            SetCell(2, 3, "Chemistry", Color.LightBlue, "Teacher: Miss Wanja\nRoom: Sci 1");
            SetCell(3, 1, "Geography", Color.PaleTurquoise, "Teacher: Mr. Kiptoo\nRoom: Geo 1");
            SetCell(4, 2, "History", Color.NavajoWhite, "Teacher: Mrs. Wambui\nRoom: Hist 2");
            SetCell(5, 4, "Math", Color.Gold, "Teacher: Mr. Otieno\nRoom: M2");
            SetCell(6, 5, "English", Color.PeachPuff, "Teacher: Miss Njoki\nRoom: Eng 1");

        }

        private void SetCell(int row, int column, string subject, Color color, string tooltip)
        {
            var cell = dataGridView1.Rows[row].Cells[column];
            cell.Value = subject;
            cell.Style.BackColor = color;
            cell.ToolTipText = tooltip;

        }


        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            string x = "Welcome to Jungle Senior School! Where Education Is The Key To Success";
            MessageBox.Show(x);
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string fileName = System.IO.Path.GetFileName(openFileDialog.FileName);
                assignments.Add(new Assignment { Title = fileName, DueDate = DateTime.Now.AddDays(3).ToShortDateString() });

                MessageBox.Show("Assignment uploaded successfully!");
                dgvAssignments.DataSource = null;
                dgvAssignments.DataSource = assignments;
            }
        }

        private void btnViewAll_Click(object sender, EventArgs e)
        {


            MessageBox.Show("Showing all assignments...");
            // You can create a new form for full view if you want

        }

        private void dgvAttendance_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Welcome to Jungle Senior School! Where Education Is The Key To Success");
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }
    }
}
