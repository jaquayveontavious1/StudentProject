using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;



namespace StudentProject
{
    public partial class Form1 : Form

    {
        List<User> users = new List<User>
        {
            new User{ Username = "Kanyingi",Password = "pass1234",Type = "student"},
            new User {Username = "Javari", Password = "12345",Type = "teacher"}
        };
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            var user = users.FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user != null)
            {
                if (user.Type == "teacher")
                {
                    TeacherForm tf = new TeacherForm();
                    tf.Show();
                }
                else
                {
                    StudentForm sf = new StudentForm();
                    sf.Show();
                }

                this.Hide(); // Hide login form
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
    }

