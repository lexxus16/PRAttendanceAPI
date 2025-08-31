using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using PRAttendanceAPI.Entities;
using PRAttendanceAPI.Models;
using System.Text;

namespace PRAttendanceAPI.Repository
{
    public class AttendanceRepository : IAttendanceRepository
    {
        //public List<Attendance> GetAttendances(string empID)
        //{
        //    StringBuilder query = new StringBuilder();

        //    query.AppendLine("Select * From Attendance Where EmpID = @EmpID");
        //    SqlParameter[] sqlParameters =
        //        [

        //        new("@EmpID", empID)

        //        ];

        //    List<Attendance> result = dbManager.ExecuteQuery<List<Attendance>>(query.ToString(), sqlParameters).ToList();

        //    return result;
        //}


        private readonly string _connectionString;

        public AttendanceRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        public List<Attendance> GetAttendancess(string empID)
        {
            var attendances = new List<Attendance>();
            string query = "SELECT * FROM Attendance WHERE EmpID = @EmpID";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@EmpID", empID);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var attendance = new Attendance
                        {
                            EmpID = Convert.ToInt32(reader["EmpID"]),
                            EmpName = reader["EmpName"].ToString(),
                            WorkingDate = Convert.ToDateTime(reader["WorkingDate"]),
                            CheckIn = Convert.ToDateTime(reader["CheckIn"]),
                            CheckOut = Convert.ToDateTime(reader["CheckOut"]),
                            ShiftCode = reader["ShiftCode"].ToString()
                        };

                        attendances.Add(attendance);
                    }
                }
            }

            return attendances;
        }
        public bool AddAttendancess(Attendance obj)
        {
            StringBuilder query = new StringBuilder();

            query.AppendLine("INSERT INTO Attendance(EmpID, EmpName, WorkingDate, CheckIn, CheckOut, ShiftCode) ");
            query.AppendLine("VALUES (@EmpID, @EmpName, @WorkingDate, @CheckIn, @CheckOut, @ShiftCode) ");

            SqlParameter[] sqlparameters = [

                new() {ParameterName = "@EmpID", Value = obj.EmpID},
                new() {ParameterName = "@EmpName", Value =obj.EmpName},
                new() {ParameterName = "@WorkingDate", Value = obj.WorkingDate},
                new() {ParameterName = "@CheckIn", Value = obj.CheckIn},
                new() {ParameterName = "@CheckOut", Value = obj.CheckOut},
                new() {ParameterName = "@ShiftCode", Value=obj.ShiftCode},

                ];

            using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand(query.ToString(), sqlConnection))
            {
                command.Parameters.AddRange(sqlparameters);
                sqlConnection.Open();

                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }
        public bool UpdateAttendancess(Attendance obj)
        {
            {
                StringBuilder query = new StringBuilder();

                query.AppendLine("UPDATE Attendance ");
                query.AppendLine("SET EmpName = @EmpName, ");
                query.AppendLine("WorkingDate = @WorkingDate, ");
                query.AppendLine("CheckIn = @CheckIn, ");
                query.AppendLine("CheckOut = @CheckOut, ");
                query.AppendLine("ShiftCode = @ShiftCode ");
                query.AppendLine("WHERE EmpID = @EmpID ");

                SqlParameter[] sqlParameters =
                    [
                    new() {ParameterName = "@EmpName", Value = obj.EmpName},
                    new() {ParameterName = "WorkingDate", Value = obj.WorkingDate},
                    new() {ParameterName = "@CheckIn", Value = obj.CheckIn},
                    new() {ParameterName = "@CheckOut", Value = obj.CheckOut},
                    new() {ParameterName = "@ShiftCode", Value = obj.ShiftCode},
                    new() {ParameterName = "@EmpID", Value = obj.EmpID},

                    ];

                using (SqlConnection connection = new SqlConnection(_connectionString))
                using (SqlCommand command = new SqlCommand(query.ToString(), connection))
                {
                    command.Parameters.AddRange(sqlParameters);
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }

        }
        public bool DeleteAttendancess(string empID)
        {
            StringBuilder query = new StringBuilder();

            query.AppendLine("DELETE FROM Attendance WHERE EmpID = @EmpID ");

            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand(query.ToString(), connection))
            {
                command.Parameters.AddWithValue("@EmpID", empID);
                connection.Open();

                int rowsAffected = command.ExecuteNonQuery();

                return (rowsAffected > 0);
            }
        }
        public Employee Login(EmployeeModel login)
        {
            StringBuilder query = new StringBuilder();

            query.AppendLine("SELECT * FROM Employee ");
            query.AppendLine("WHERE EmpID = @EmpID ");

            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand(query.ToString(), connection))
            {
                //SqlParameter[] sqlParameters =
                //    [
                //    new() {ParameterName = "@EmpID", Value =  login.EmpID}
                //    ];
                command.Parameters.AddWithValue("@EmpID", login.EmpID);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        var employee = new Employee
                        {
                            EmpID = Convert.ToInt32((reader["EmpID"])),
                            EmpName = reader["EmpName"].ToString(),
                            Credientials = reader["Credientials"].ToString(),
                        };

                        return employee;
                    }
                    else
                    { 
                        Employee employee = new Employee(); 
                        return employee;
                    }
                }
            }
        }
    }
}

