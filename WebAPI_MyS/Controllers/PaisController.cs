using Microsoft.AspNetCore.Mvc;
using MyS.BusinessLogic.Logic;
using MyS.Models;
using WebAPI_MyS_Grupo5.DTOs.Pais;

namespace WebAPI_MyS_Grupo5.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaisController : ControllerBase
    {
        private readonly PaisLogic paisBL;

        public PaisController(PaisLogic paisLogic)
        {
            paisBL = paisLogic;
        }

        // ================= LISTAR =================
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var paises = await Task.Run(() => paisBL.Listar().Select(p => new PaisDTO
            {
                IdPais = p.IdPais,
                NombrePais = p.NombrePais
            }));

            return Ok(paises);
        }
    }
}
