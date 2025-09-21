using Microsoft.AspNetCore.Mvc;
using MyS.BusinessLogic.Logic;
using MyS.Models;
using WebAPI_MyS_Grupo5.DTOs.Mobiliario;

namespace WebAPI_MyS_Grupo5.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MobiliarioController : ControllerBase
    {
        private readonly MobiliarioLogic mobiliarioBL;

        public MobiliarioController(MobiliarioLogic mobiliarioLogic)
        {
            mobiliarioBL = mobiliarioLogic;
        }

        // ================= LISTAR =================
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            return Ok(await Task.Run(() => mobiliarioBL.Listar().Select(m => new MobiliarioDTO
            {
                IdMobiliario = m.IdMobiliario,
                Nombre = m.Nombre,
                NombreCategoria = m.NombreCategoria,
                EstadoMobiliario = m.EstadoMobiliario,
                Material = m.Material,
                VidaUtil = m.VidaUtil,
                FechaAdquisicion = m.FechaAdquisicion,
                PrecioUnitario = m.PrecioUnitario,
                Stock = m.Stock
            })));
        }

        // ================= BUSCAR POR ID =================
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var mobiliario = await Task.Run(() => mobiliarioBL.ObtenerPorID(id));
            if (mobiliario == null)
                return NotFound(new { mensaje = "Mobiliario no encontrado" });

            return Ok(new MobiliarioDTO
            {
                IdMobiliario = mobiliario.IdMobiliario,
                Nombre = mobiliario.Nombre,
                NombreCategoria = mobiliario.NombreCategoria,
                EstadoMobiliario = mobiliario.EstadoMobiliario,
                Material = mobiliario.Material,
                VidaUtil = mobiliario.VidaUtil,
                FechaAdquisicion = mobiliario.FechaAdquisicion,
                PrecioUnitario = mobiliario.PrecioUnitario,
                Stock = mobiliario.Stock
            });
        }

        // ================= REGISTRAR =================
        [HttpPost]
        public async Task<IActionResult> Registrar([FromBody] MobiliarioRequest mobiliario)
        {
            return Ok(await Task.Run(() => mobiliarioBL.Registrar(new Mobiliario
            {
                Nombre = mobiliario.Nombre,
                CategoriaId = mobiliario.CategoriaId,
                EstadoMobiliario = mobiliario.EstadoMobiliario,
                Material = mobiliario.Material,
                VidaUtil = mobiliario.VidaUtil,
                FechaAdquisicion = mobiliario.FechaAdquisicion,
                PrecioUnitario = mobiliario.PrecioUnitario,
                Stock = mobiliario.Stock
            })));
        }

        // ================= ACTUALIZAR =================
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] MobiliarioRequest mobiliario)
        {
            return Ok(await Task.Run(() => mobiliarioBL.Actualizar(new Mobiliario
            {
                IdMobiliario = id,
                Nombre = mobiliario.Nombre,
                CategoriaId = mobiliario.CategoriaId,
                EstadoMobiliario = mobiliario.EstadoMobiliario,
                Material = mobiliario.Material,
                VidaUtil = mobiliario.VidaUtil,
                FechaAdquisicion = mobiliario.FechaAdquisicion,
                PrecioUnitario = mobiliario.PrecioUnitario,
                Stock = mobiliario.Stock
            })));
        }

        // ================= ELIMINAR =================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var resultado = await Task.Run(() => mobiliarioBL.Eliminar(id));
            if (!resultado)
                return BadRequest(new { mensaje = "No se pudo eliminar el mobiliario. Puede no existir o estar en uso." });

            return Ok(new { mensaje = "Mobiliario eliminado correctamente" });
        }
    }
}
