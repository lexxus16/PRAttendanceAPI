using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRAttendanceAPI.Models;
using PRAttendanceAPI.Services;

namespace PRAttendanceAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AttendanceController : Controller
    {
        private readonly IAttendanceService _service;

        public AttendanceController(IAttendanceService service)
        {
            _service = service;
        }

        //[HttpPost("login")]
        //public IActionResult Login([FromBody] EmployeeModel login)
        //{
        //    // 1. Authenticate user credentials (e.g., against your database).

        //    bool response = _service.Login(login);

        //    if (response)
        //    {
        //        // 2. If credentials are valid, generate the JWT token.
        //        var tokenString = _service.GenerateJwtToken(login.EmpName);
        //        return Ok(new { Token = tokenString });
        //    }

        //    return Unauthorized();
        //}

        [HttpGet("login")]
        public IActionResult Login([FromQuery] int empId, [FromQuery] string password)
        {
            // 1. Create a model or pass parameters directly to service
            var loginModel = new EmployeeModel
            {
                EmpID = empId,
                Credientials = password
            };

            // 2. Authenticate credentials
            bool response = _service.Login(loginModel);

            if (response)
            {
                // 3. Generate JWT if login successful
                var tokenString = _service.GenerateJwtToken(loginModel.EmpName); // or use EmpID if EmpName isn't available
                return Ok(new { Token = tokenString });
            }

            return Unauthorized();
        }


        [HttpGet("{empID}")]
        [Authorize]
        public async Task<ActionResult<AttendanceModel>> Get(string empID)
        {
            List<AttendanceModel> response = await Task.FromResult(_service.GetAttendances(empID));
            return Ok(response);
        }
        [HttpPost]
        public async Task<ActionResult<bool>> Add(AttendanceModel model)
        {
            bool response = await Task.FromResult(_service.AddAttendancess(model));
            return Ok(response);
        }

        [HttpPut]
        public async Task<ActionResult<bool>> Update(AttendanceModel model)
        {
            bool response = await Task.FromResult(_service.UpdateAttendances(model));
            return Ok(response);
        }

        [HttpDelete("{empID}")]
        public async Task<ActionResult<bool>> Delete(string empID)
        {
            bool response = await Task.FromResult(_service.DeleteAttendancess(empID));
            return Ok(response);
        }
    
    
    }
}
