using PRAttendanceAPI.Entities;
using PRAttendanceAPI.Models;
using PRAttendanceAPI.Repository;

namespace PRAttendanceAPI.Entity
{
    public class AttendanceEntity: IAttendanceEntity 
    {
        private readonly IAttendanceRepository _attendanceRepository;
        public AttendanceEntity(IAttendanceRepository attendanceRepository)
        {
            _attendanceRepository = attendanceRepository;
        }
        public List<Attendance> GetAttendances(string empID)
        {
            return _attendanceRepository.GetAttendancess(empID);
        }
        public bool AddAttendancess(Attendance obj) 
        { 
            return _attendanceRepository.AddAttendancess(obj);
        }
        public bool UpdateAttendancess(Attendance obj)
        { 
            return _attendanceRepository.UpdateAttendancess(obj);
        }
        public bool DeleteAttendancess(string empID)
        {
            return _attendanceRepository.DeleteAttendancess(empID);
        }
        public Employee Login(EmployeeModel login)
        {
            return _attendanceRepository.Login(login);
        }
        
    }
}
