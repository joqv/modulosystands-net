using Microsoft.AspNetCore.Mvc;
using MyS.BusinessLogic.Logic;
using MyS.Models;
using WebAPI_MyS_Grupo5.DTOs.Evento;

namespace WebAPI_MyS_Grupo5.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventoController : ControllerBase
    {
        private readonly EventoLogic eventoBL;

        public EventoController(EventoLogic eventoLogic)
        {
            eventoBL = eventoLogic;
        }

        // ================= LISTAR =================
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            return Ok(await Task.Run(() => eventoBL.Listar().Select(e => new EventoDTO
            {
                IdEvento = e.IdEvento,
                NombreEvento = e.NombreEvento,
                FechaInicio = e.FechaInicio,
                FechaFin = e.FechaFin,
                Lugar = e.Lugar
            })));
        }

        // ================= BUSCAR POR ID =================
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var evento = await Task.Run(() => eventoBL.ObtenerPorID(id));
            if (evento == null)
                return NotFound(new { mensaje = "Evento no encontrado" });

            return Ok(new EventoDTO
            {
                IdEvento = evento.IdEvento,
                NombreEvento = evento.NombreEvento,
                FechaInicio = evento.FechaInicio,
                FechaFin = evento.FechaFin,
                Lugar = evento.Lugar
            });
        }

        // ================= REGISTRAR =================
        [HttpPost]
        public async Task<IActionResult> Registrar([FromBody] EventoRequest evento)
        {
            return Ok(await Task.Run(() => eventoBL.Registrar(new Evento
            {
                NombreEvento = evento.NombreEvento,
                FechaInicio = evento.FechaInicio,
                FechaFin = evento.FechaFin,
                Lugar = evento.Lugar
            })));
        }

        // ================= ACTUALIZAR =================
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] EventoRequest evento)
        {
            return Ok(await Task.Run(() => eventoBL.Actualizar(new Evento
            {
                IdEvento = id,
                NombreEvento = evento.NombreEvento,
                FechaInicio = evento.FechaInicio,
                FechaFin = evento.FechaFin,
                Lugar = evento.Lugar
            })));
        }

        // ================= ELIMINAR =================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var resultado = await Task.Run(() => eventoBL.Eliminar(id));
          

            return Ok(new { mensaje = "Evento eliminado correctamente" });
        }
    }
}
