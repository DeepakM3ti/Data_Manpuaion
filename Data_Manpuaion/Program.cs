using System;
using System.Data.SqlClient;
using System.Security.Cryptography;


namespace Data_Manpuaion
{
    public class Program
    {
        private string connecionstring = @"Data Source=DESKTOP-HUI6L7C\SQLEXPRESS; Initial Catalog=universityDb; Integrated Security= True";
           public void InsertStudent(int StudId, string Name, String Email, int Age, int DeptId)
            { 
            
            
            string Query = "Insert Into Student(StudId,Name, Email, Age, DeptId) Values (@StudId,@Name, @Email, @Age, @DeptId)";
            SqlConnection con = new SqlConnection(connecionstring);
            con.Open();
            SqlCommand cmd = new SqlCommand(Query, con);
            cmd.Parameters.AddWithValue("@StudId", StudId);
            cmd.Parameters.AddWithValue("@Name", Name);
            cmd.Parameters.AddWithValue("@Email", Email);
            cmd.Parameters.AddWithValue("@Age", Age);
            cmd.Parameters.AddWithValue("@DeptId", DeptId);
            cmd.ExecuteNonQuery();
            Console.WriteLine("Inserted successfully");
            con.Close();
            }
        public void DisplayStudent()
        {
            string query = "Select s.StudId,s.Name,s.Email,s.Age,d.DeptId,d.DeptName from Student s join Department d on s.Deptid = d.DeptId";
            SqlConnection con = new SqlConnection(connecionstring);
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Console.WriteLine(
                    reader["StudId"] + "  " +
                    reader["Name"] + "  " +
                    reader["Age"] + "  " +
                    reader["Deptid"] + "  " +
                    reader["DeptName"] + " " +
                    reader["Email"]+ " ");
            
            }
            Console.WriteLine("------------------------------------------------");
            Console.WriteLine("all records are successfully fetched");
            con.Close();

            Console.ReadLine();

        }
        public void UpdateSudent(int StudId, string Name, int Age, String Email,int DeptId)
        {
            String Query = "Update Student Set Name=@Name, Email=@Email,Age=@Age,DeptId=@DeptId Where StudId=@StudId";
            SqlConnection con = new SqlConnection(connecionstring);
            con.Open();
            SqlCommand cmd = new SqlCommand(@Query, con);
            cmd.Parameters.AddWithValue("@StudId", StudId);
            cmd.Parameters.AddWithValue("@Name", Name);
            cmd.Parameters.AddWithValue("@Email", Email);
            cmd.Parameters.AddWithValue("@Age", Age);
            cmd.Parameters.AddWithValue("@DeptId", DeptId);
            cmd.ExecuteNonQuery();
            Console.WriteLine("Updated successfully");
            con.Close();
        }
        public void DeleteStudent(int StudId)
        {
            string Query = "Delete From Student where StudId=@StudId";
            SqlConnection con = new SqlConnection(connecionstring);
            con.Open();
            SqlCommand cmd = new SqlCommand(Query, con);
            cmd.Parameters.AddWithValue("@StudId", StudId);
            cmd.ExecuteNonQuery();

            Console.WriteLine("Deleted successfully");
            con.Close();
        }
        public void GetById(int StudId)
        {
            string query = "Select s.StudId,s.Name,s.Age,s.Email,d.DeptId,d.DeptName from Student s Join Department d on s.DeptId=d.DeptId where StudId=@StudId";
            SqlConnection con = new SqlConnection(connecionstring);
            con.Open();
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@StudId", StudId);
            SqlDataReader read = cmd.ExecuteReader();

            if (read.Read())
            {
                Console.WriteLine("\n-----Student Details------");
                Console.WriteLine("Here is your StudId details "+StudId);
                Console.WriteLine($"StudId    =  {read["Studid"]}");
                Console.WriteLine($"Name      =  {read["Name"]}");
                Console.WriteLine($"Age       =  {read["Age"]}");
                Console.WriteLine($"Email     =  {read["Email"]}");
                Console.WriteLine($"DeptId    =  {read["DeptId"]}");
                Console.WriteLine($"DeptName  =  {read["DeptName"]}");
                Console.WriteLine("-------------------------------------");
            }
            else

            {
                Console.WriteLine("No record Found For studentid "+StudId);
            }
            con.Close();
        }
    }
}
