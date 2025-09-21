using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyS.BusinessLogic.Logic;
using MyS.Models;
using WebAPI_MyS_Grupo5.DTOs.Proyecto;

namespace WebAPI_MyS_Grupo5.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class RegistroProyectoController : ControllerBase
    {
        private readonly RegistroProyectoLogic proyectoBL;

        public RegistroProyectoController(RegistroProyectoLogic proyectoLogic)
        {
            proyectoBL = proyectoLogic;
        }

        // ================= LISTAR =================
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            return Ok(await Task.Run(() => proyectoBL.Listar().Select(p => new ProyectoDTO
            {
                IdProyecto = p.IdProyecto,
                NombreProyecto = p.NombreProyecto,
                NombreEvento = p.NombreEvento,
                Lugar = p.Lugar,
                NombreCliente = p.NombreCliente
            })));
        }

        // ================= BUSCAR POR ID =================
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var proyecto = await Task.Run(() => proyectoBL.ObtenerPorID(id));
            if (proyecto == null)
                return NotFound(new { mensaje = "Proyecto no encontrado" });

            return Ok(new ProyectoDTO
            {
                IdProyecto = proyecto.IdProyecto,
                NombreProyecto = proyecto.NombreProyecto,
                NombreEvento = proyecto.NombreEvento,
                Lugar = proyecto.Lugar,
                NombreCliente = proyecto.NombreCliente
            });
        }

        // ================= REGISTRAR =================
        [HttpPost]
        public async Task<IActionResult> Registrar([FromBody] ProyectoRequest proyecto)
        {
            return Ok(await Task.Run(() => proyectoBL.Registrar(new RegistroProyecto
            {
                NombreProyecto = proyecto.NombreProyecto,
                IdEvento = proyecto.IdEvento,
                IdCliente = proyecto.IdCliente
            })));
        }

        // ================= ACTUALIZAR =================
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] ProyectoRequest proyecto)
        {
            return Ok(await Task.Run(() => proyectoBL.Actualizar(new RegistroProyecto
            {
                IdProyecto = id,
                NombreProyecto = proyecto.NombreProyecto,
                IdEvento = proyecto.IdEvento,
                IdCliente = proyecto.IdCliente
            })));
        }

        // ================= ELIMINAR =================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var resultado = await Task.Run(() => proyectoBL.Eliminar(id));
      
            return Ok(new { mensaje = "Proyecto eliminado correctamente" });
        }
    }
}
