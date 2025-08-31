using AutoMapper;
using Microsoft.IdentityModel.Tokens;
using PRAttendanceAPI.Entities;
using PRAttendanceAPI.Entity;
using PRAttendanceAPI.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Transactions;


namespace PRAttendanceAPI.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceEntity _attendanceEntity;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;

        public AttendanceService(IAttendanceEntity attendanceEntity, IMapper mapper, IConfiguration configuration)
        {
            _attendanceEntity = attendanceEntity;
            _mapper = mapper;
            _configuration = configuration;
        }
        public List<AttendanceModel> GetAttendances(string empID)
        {
            List<Attendance> poco = _attendanceEntity.GetAttendances(empID);

            if (poco != null)
            {
                List<AttendanceModel> response = _mapper.Map<List<AttendanceModel>>(poco);
                return response;
            }
            else
            {
                List<AttendanceModel> response = new List<AttendanceModel>();
                return response;
            }

        }
        public bool AddAttendancess(AttendanceModel attendance)
        {
            bool IsSuccessful;
            Attendance poco = _mapper.Map<Attendance>(attendance);

            using (TransactionScope scope = new())
            {
                IsSuccessful = _attendanceEntity.AddAttendancess(poco);

                if (IsSuccessful)
                {
                    scope.Complete();
                }
            }
            return IsSuccessful;
        }
        public bool UpdateAttendances(AttendanceModel attendance)
        {
            bool IsSuccessful;
            Attendance poco = _mapper.Map<Attendance>(attendance);

            using (TransactionScope scope = new())
            {
                IsSuccessful = _attendanceEntity.UpdateAttendancess(poco);

                if (IsSuccessful)
                {
                    scope.Complete();
                }
            }
            return IsSuccessful;
        }
        public bool DeleteAttendancess(string empID)
        {

            bool IsSuccessful;
            //Attendance poco = _mapper.Map<Attendance>(empID);

            using (TransactionScope scope = new())
            {
                IsSuccessful = _attendanceEntity.DeleteAttendancess(empID);
                if (IsSuccessful)
                {
                    scope.Complete();
                }
            }
            return IsSuccessful;
        }

        public bool Login(EmployeeModel login)
        {

            Employee poco = _attendanceEntity.Login(login);
            if (poco != null)
            {
                if (login.EmpID == poco.EmpID && login.Credientials == poco.Credientials)
                {
                    return true;
                }
                else 
                { 
                    return false; 
                }
            }
            else
            {
                return false;
            }
        }

        //public string GenerateJwtToken(string username)
        //{
        //    var tokenHandler = new JwtSecurityTokenHandler();
        //    var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]); // Retrieve key from config

        //    var tokenDescriptor = new SecurityTokenDescriptor
        //    {
        //        Subject = new ClaimsIdentity(new[]
        //        {
        //        new Claim(ClaimTypes.Name, username),
        //        // Add more claims for authorization (e.g., roles)
        //    }),
        //        Expires = DateTime.UtcNow.AddMinutes(30), // Token expiry
        //        SigningCredentials = new SigningCredentials(
        //            new SymmetricSecurityKey(key),
        //            SecurityAlgorithms.HmacSha256Signature
        //        )
        //    };

        //    var token = tokenHandler.CreateToken(tokenDescriptor);
        //    return tokenHandler.WriteToken(token);
        //}

        public string GenerateJwtToken(string username)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);

            var claims = new[]
            {
        new Claim(ClaimTypes.Name, username),
        // Add more claims for authorization (e.g., roles)
    };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(30), // Token expiry
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature
                ),
                // Fix: Add Issuer and Audience to the token descriptor
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"]
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
