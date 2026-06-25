using Microsoft.AspNetCore.Mvc;
using TestCrudCore.Extensions;

namespace TestCrudCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IJwtService _jwtService;

        public AuthController(IJwtService jwtService)
        {
            _jwtService = jwtService;
        }

        [HttpGet]
        public IActionResult Login(string UserName, string Password)
        {
            if (UserName == "Santhosh" && Password == "9952")
            {
                int userId = 33;
                var Token = _jwtService.GenerateToken(userId, UserName);

                return Ok(new { Token });
            }

            return Unauthorized();
        }
    }
}
