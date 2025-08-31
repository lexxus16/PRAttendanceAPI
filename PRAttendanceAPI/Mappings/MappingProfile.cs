using AutoMapper;
using PRAttendanceAPI.Entities;
using PRAttendanceAPI.Models;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Attendance, AttendanceModel>();
        CreateMap<Attendance, AttendanceModel>().ReverseMap();
        // Add other mappings here
    }
}