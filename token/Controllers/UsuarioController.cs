using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using token.Model;

namespace token.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        [Authorize]
        [HttpGet]
        public ActionResult<ResponseModel<string>> GetUsuario()
        {
            ResponseModel<string> resposta = new ResponseModel<string>();

            resposta.Mensagem = "Acessei";

            return Ok(resposta);
        }
    }
}
