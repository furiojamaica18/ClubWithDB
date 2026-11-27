using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;

namespace ClubWithDB
{
    internal class ClubRegistrationQuery
    {
        private SqlConnection sqlConnect;
        private SqlCommand sqlCommand;
        private SqlDataAdapter sqlAdapter;
        private SqlDataReader sqlReader;

        public DataTable dataTable;
        public BindingSource bindingSource;

        private string connectionString;

        public string _FirstName, _MiddleName, _LastName, _Gender, _Program;
        public int _Age;

        public ClubRegistrationQuery()
        {
            connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\User\\OneDrive\\ClubWithDB\\ClubWithDB\\ClubDB.mdf;Integrated Security=True";
            sqlConnect = new SqlConnection(connectionString);
            dataTable = new DataTable();
            bindingSource = new BindingSource();
        }

        public bool DisplayList()
        {
            string ViewClubMembers = "SELECT StudentId, FirstName, MiddleName, LastName, Age, Gender, Program FROM ClubMembers";
            sqlAdapter = new SqlDataAdapter(ViewClubMembers, sqlConnect);

            dataTable.Clear();
            sqlAdapter.Fill(dataTable);
            bindingSource.DataSource = dataTable;
            return true;
        }

        public bool RegisterStudent(int ID, long StudentID, string FirstName, string MiddleName, string LastName,
            int Age, string Gender, string Program)
        {
            sqlCommand = new SqlCommand(
                "INSERT INTO ClubMembers VALUES (@ID, @StudentID, @FirstName, @MiddleName, @LastName, @Age, @Gender, @Program)",
                sqlConnect);
            sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = ID;
            sqlCommand.Parameters.Add("@StudentID", SqlDbType.BigInt).Value = StudentID;
            sqlCommand.Parameters.Add("@FirstName", SqlDbType.VarChar, 50).Value = FirstName;
            sqlCommand.Parameters.Add("@MiddleName", SqlDbType.VarChar, 50).Value = MiddleName;
            sqlCommand.Parameters.Add("@LastName", SqlDbType.VarChar, 50).Value = LastName;
            sqlCommand.Parameters.Add("@Age", SqlDbType.Int).Value = Age;
            sqlCommand.Parameters.Add("@Gender", SqlDbType.VarChar, 50).Value = Gender;
            sqlCommand.Parameters.Add("@Program", SqlDbType.VarChar, 50).Value = Program;

            sqlConnect.Open();
            sqlCommand.ExecuteNonQuery();
            sqlConnect.Close();

            return true;
        }

        public DataTable GetStudentIds()
        {
            DataTable dtIds = new DataTable();
            sqlAdapter = new SqlDataAdapter("SELECT StudentId FROM ClubMembers ORDER BY ID ASC", sqlConnect);
            sqlAdapter.Fill(dtIds);
            return dtIds;
        }

        public bool LoadMemberByStudentId(long studentId)
        {
            sqlCommand = new SqlCommand(
                "SELECT FirstName, MiddleName, LastName, Age, Gender, Program FROM ClubMembers WHERE StudentId = @StudentId",
                sqlConnect);
            sqlCommand.Parameters.Add("@StudentId", SqlDbType.BigInt).Value = studentId;

            sqlConnect.Open();
            sqlReader = sqlCommand.ExecuteReader();

            bool found = false;
            if (sqlReader.Read())
            {
                _FirstName = sqlReader["FirstName"].ToString();
                _MiddleName = sqlReader["MiddleName"].ToString();
                _LastName = sqlReader["LastName"].ToString();
                _Age = Convert.ToInt32(sqlReader["Age"]);
                _Gender = sqlReader["Gender"].ToString();
                _Program = sqlReader["Program"].ToString();
                found = true;
            }

            sqlReader.Close();
            sqlConnect.Close();
            return found;
        }

        public bool UpdateMember(long studentId, string firstName, string middleName, string lastName, int age, string gender, string program)
        {
            sqlCommand = new SqlCommand(
                @"UPDATE ClubMembers 
                  SET FirstName = @FirstName, 
                      MiddleName = @MiddleName, 
                      LastName = @LastName, 
                      Age = @Age, 
                      Gender = @Gender, 
                      Program = @Program 
                  WHERE StudentId = @StudentId",
                sqlConnect);

            sqlCommand.Parameters.Add("@FirstName", SqlDbType.VarChar, 50).Value = firstName;
            sqlCommand.Parameters.Add("@MiddleName", SqlDbType.VarChar, 50).Value = middleName;
            sqlCommand.Parameters.Add("@LastName", SqlDbType.VarChar, 50).Value = lastName;
            sqlCommand.Parameters.Add("@Age", SqlDbType.Int).Value = age;
            sqlCommand.Parameters.Add("@Gender", SqlDbType.VarChar, 50).Value = gender;
            sqlCommand.Parameters.Add("@Program", SqlDbType.VarChar, 50).Value = program;
            sqlCommand.Parameters.Add("@StudentId", SqlDbType.BigInt).Value = studentId;

            sqlConnect.Open();
            sqlCommand.ExecuteNonQuery();
            sqlConnect.Close();

            return true;
        }
    }
}
    

