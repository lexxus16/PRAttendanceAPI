using PRAttendanceAPI.Entities;
using PRAttendanceAPI.Models;

namespace PRAttendanceAPI.Entity
{
    public interface IAttendanceEntity
    {
        List<Attendance> GetAttendances(string empID);
        bool AddAttendancess(Attendance obj);
        bool UpdateAttendancess(Attendance obj);
        bool DeleteAttendancess(string empID);
        Employee Login(EmployeeModel login);
    }
}
