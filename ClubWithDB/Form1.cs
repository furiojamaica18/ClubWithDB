using System;
using System.Data;
using System.Windows.Forms;

namespace ClubWithDB
{
    public partial class Form1 : Form
    {
        private ClubRegistrationQuery clubRegistrationQuery;
        private int ID, Age, count;
        private string FirstName, MiddleName, LastName, Gender, Program;
        private long StudentId;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            clubRegistrationQuery = new ClubRegistrationQuery();
            count = 0;

            if (cmbGender.Items.Count == 0)
            {
                cmbGender.Items.AddRange(new object[] { "Male", "Female" });
            }

            if (cmbProgram.Items.Count == 0)
            {
                cmbProgram.Items.AddRange(new object[]
                {
                    "BS in Information Technology",
                    "BS in Computer Science",
                    "BS in Hospitality Management",
                    "BS in Business Administration"
                });
            }

            RefreshListOfClubMembers();
        }

        private void RefreshListOfClubMembers()
        {
            clubRegistrationQuery.DisplayList();
            dataGridView1.DataSource = clubRegistrationQuery.bindingSource;
        }
        private int RegistrationID()
        {
            count++;
            return count;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            StudentId = long.Parse(txtStuentID.Text.Trim());
            LastName = txtLastName.Text.Trim();
            FirstName = txtFirstName.Text.Trim();
            MiddleName = txtMiddleName.Text.Trim();
            Age = int.Parse(txtAge.Text.Trim());
            Gender = cmbGender.Text;
            Program = cmbProgram.Text;
            ID = RegistrationID();

            clubRegistrationQuery.RegisterStudent(ID, StudentId, FirstName, MiddleName, LastName, Age, Gender, Program);
            RefreshListOfClubMembers();
            ClearInputs();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshListOfClubMembers();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (FrmUpdateMember updateForm = new FrmUpdateMember())
            {
                updateForm.ShowDialog();
            }
            RefreshListOfClubMembers();
        }

        private void ClearInputs()
        {
            txtStuentID.Clear();
            txtLastName.Clear();
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtAge.Clear();
            cmbGender.SelectedIndex = -1;
            cmbProgram.SelectedIndex = -1;
        }
    }
}

