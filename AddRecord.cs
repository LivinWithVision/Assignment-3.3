using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Assignment_3._3
{
    public partial class AddRecord : Form
    {
        public AddRecord()
        {
            InitializeComponent();
        }

        private void AddRacord_Load(object sender, EventArgs e)
        {
            comboMonth.DataSource = Enum.GetValues(typeof(Month));
            comboGrade.DataSource = Enum.GetValues(typeof(Grades));
        }

        private void txtID_Validating(object sender, CancelEventArgs e)
        {
            if (txtStudentID.TextLength != 0) //only enters code block if data has been entered
            {
                int val;
                if (!int.TryParse(txtStudentID.Text, out val))
                {
                    MessageBox.Show("Please enter numbers only");
                    e.Cancel = true; // Keep focus on the same textbox
                    txtStudentID.Clear(); //clears the text box
                }
                else if (int.Parse(txtStudentID.Text) <= 0)
                {
                    MessageBox.Show("Enter positive numbers");
                    e.Cancel = true; // Keep focus on the same textbox
                    txtStudentID.Clear(); //clears the text box
                }
            }
        }

        private void btnSubmitStudentInfo_Click(object sender, EventArgs e)
        {
            if (txtFirstName.Text != string.Empty)
            {
                var newStudent = new Student();
                newStudent.StudentID = int.Parse(txtStudentID.Text);
                newStudent.FirstName = txtFirstName.Text;
                newStudent.LastName = txtLastName.Text;
                newStudent.Address = txtAddress.Text;
                newStudent.MonthOfAdmission = (Month)(comboMonth.SelectedIndex + 1); //type casting into department enum
                newStudent.Grade = (Grades)(comboGrade.SelectedIndex + 1);
                Data.Students.Add(newStudent);
                MessageBox.Show("Record Added");
            }
        }
    }
}
