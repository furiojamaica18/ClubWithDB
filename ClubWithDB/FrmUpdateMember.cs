using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ClubWithDB
{
    public partial class FrmUpdateMember : Form
    {
        private ClubRegistrationQuery query;
        public FrmUpdateMember()
        {
            InitializeComponent();
        }

        private void FrmUpdateMember_Load(object sender, EventArgs e)
        {
            query = new ClubRegistrationQuery();

            if (cbGender.Items.Count == 0)
            {
                cbGender.Items.AddRange(new object[] { "Male", "Female" });
            }

            if (cbProgram.Items.Count == 0)
            {
                cbProgram.Items.AddRange(new object[]
                {
                    "BS in Information Technology",
                    "BS in Computer Science",
                    "BS in Hospitality Management",
                    "BS in Business Administration"
                });
            }

            DataTable dtIds = query.GetStudentIds();
            cmbStudentID.DisplayMember = "StudentId";
            cmbStudentID.ValueMember = "StudentId";
            cmbStudentID.DataSource = dtIds;

            if (cmbStudentID.Items.Count > 0)
            {
                cmbStudentID.SelectedIndex = 0;
                LoadSelectedMember();
            }
        }

        private void cmbStudentID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (query != null && cmbStudentID.SelectedValue != null && !(cmbStudentID.SelectedValue is DataRowView))
            {
                LoadSelectedMember();
            }
        }
        private void LoadSelectedMember()
        {
            if (long.TryParse(cmbStudentID.Text, out long selectedId) && query.LoadMemberByStudentId(selectedId))
            {
                txtFname.Text = query._FirstName;
                txtMname.Text = query._MiddleName;
                txtLname.Text = query._LastName;
                txtEdge.Text = query._Age.ToString();
                cbGender.Text = query._Gender;
                cbProgram.Text = query._Program;
            }
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            long studentId = long.Parse(cmbStudentID.Text);
            string firstName = txtFname.Text.Trim();
            string middleName = txtMname.Text.Trim();
            string lastName = txtLname.Text.Trim();
            int age = int.Parse(txtEdge.Text.Trim());
            string gender = cbGender.Text;
            string program = cbProgram.Text;

            query.UpdateMember(studentId, firstName, middleName, lastName, age, gender, program);
            MessageBox.Show("Member record updated successfully.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}
