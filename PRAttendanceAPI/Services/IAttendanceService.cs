using PRAttendanceAPI.Models;

namespace PRAttendanceAPI.Services
{
    public interface IAttendanceService
    {
        List<AttendanceModel> GetAttendances(string empID);
        bool AddAttendancess(AttendanceModel attendance);

        bool UpdateAttendances(AttendanceModel attendance);
        bool DeleteAttendancess(string empID);
        bool Login(EmployeeModel login);

        string GenerateJwtToken(string username);
    }
}
