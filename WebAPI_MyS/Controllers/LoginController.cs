using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyS.BusinessLogic.Logic;
using WebAPI_MyS_Grupo5.DTOs.Usuario;

namespace WebAPI_MyS_Grupo5.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly LoginLogic loginBL;

        public LoginController(LoginLogic loginLogic)
        {
            loginBL = loginLogic;
        }

        // POST: api/Login
        [HttpPost]
        public async Task<IActionResult> Login([FromBody] UsuarioRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.PasswordHash))
            {
                return BadRequest(new { mensaje = "Email y Password son requeridos" });
            }

            var usuario = await Task.Run(() => loginBL.Login(request.Email, request.PasswordHash));

            if (usuario == null)
            {
                return Unauthorized(new { mensaje = "Credenciales inválidas" });
            }

            return Ok(usuario);
        }
    }
}
