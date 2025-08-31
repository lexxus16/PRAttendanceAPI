using PRAttendanceAPI.Entities;
using PRAttendanceAPI.Models;

namespace PRAttendanceAPI.Repository
{
    public interface IAttendanceRepository
    {
        List<Attendance> GetAttendancess(string empID);
        bool AddAttendancess(Attendance obj); 
        bool UpdateAttendancess(Attendance obj);
        bool DeleteAttendancess(string empID);
        Employee Login(EmployeeModel login);
    }
}
