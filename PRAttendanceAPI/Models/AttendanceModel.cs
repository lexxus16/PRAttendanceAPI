namespace PRAttendanceAPI.Models
{
    public class AttendanceModel
    {
        public int EmpID { get; set; }
        public string EmpName { get; set; } = string.Empty;
        public DateTime WorkingDate { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public string ShiftCode { get; set; } = string.Empty;
    }
}
