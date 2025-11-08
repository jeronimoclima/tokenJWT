using Microsoft.AspNetCore.DataProtection.AuthenticatedEncryption;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using token.Dto;
using token.Model;
using token.Service.AuthService;

namespace token.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthInterface _authInterface;

        public AuthController(IAuthInterface authInterface)
        {
            _authInterface = authInterface;
        }



        [HttpPost("Register")]
        public async Task<ActionResult> Register(UsuatioDto usuatioDto)
        {
            var user = await _authInterface.Registrar(usuatioDto);
            return Ok(user);
        }


        [HttpPost("Login")]
        public async Task<ActionResult> Login(LoginDTo loginDTo)
        {
            var user = await _authInterface.Login(loginDTo);
            return Ok(user);
        }
    }
}
