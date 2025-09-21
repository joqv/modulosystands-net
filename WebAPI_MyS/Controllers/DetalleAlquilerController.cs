using Microsoft.AspNetCore.Mvc;
using MyS.BusinessLogic.Logic;
using MyS.Models;
using WebAPI_MyS_Grupo5.DTOs.Alquiler;
using WebAPI_MyS_Grupo5.DTOs.DetalleAlquiler;

namespace WebAPI_MyS_Grupo5.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DetalleAlquilerController : ControllerBase
    {
        private readonly DetalleAlquilerLogic detalleBL;

        public DetalleAlquilerController(DetalleAlquilerLogic detalleLogic)
        {
            detalleBL = detalleLogic;
        }


        // ================= OBTENER DETALLE POR ID =================
        [HttpGet("{idDetalle}")]
        public async Task<IActionResult> ObtenerPorId(int idDetalle)
        {
            var detalle = await Task.Run(() => detalleBL.ObtenerPorID(idDetalle));
            if (detalle == null) return NotFound(new { mensaje = "Detalle no encontrado" });
            return Ok(detalle);
        }

        // ================= AGREGAR DETALLE =================
        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] DetalleAlquilerRequest request)
        {
            var resultado = await Task.Run(() => detalleBL.Registrar(new DetalleAlquiler
            {
                IdAlquiler = request.IdAlquiler,
                IdMobiliario = request.IdMobiliario,
                Cantidad = request.Cantidad
            }));

            return Ok(new { mensaje = resultado });
        }

        // ================= ACTUALIZAR DETALLE =================
        [HttpPut("{idDetalle}")]
        public async Task<IActionResult> Actualizar(int idDetalle, [FromBody] DetalleAlquilerRequest request)
        {
            var resultado = await Task.Run(() => detalleBL.Actualizar(new DetalleAlquiler
            {
                IdDetalle = idDetalle,
                IdMobiliario = request.IdMobiliario,
                Cantidad = request.Cantidad
            }));

            return Ok(new { mensaje = resultado });
        }

        // ================= ELIMINAR DETALLE =================
        [HttpDelete("{idDetalle}")]
        public async Task<IActionResult> Eliminar(int idDetalle)
        {
            var exito = await Task.Run(() => detalleBL.Eliminar(idDetalle));
         

            return Ok(new { mensaje = "Detalle eliminado correctamente" });
        }
    }
}
