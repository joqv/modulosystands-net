using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MyS.BusinessLogic.Logic;
using MyS.Logic;
using MyS.Models;
using WebAPI_MyS_Grupo5.DTOs.Alquiler;
using WebAPI_MyS_Grupo5.DTOs.DetalleAlquiler;

namespace WebAPI_MyS_Grupo5.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistroAlquilerController : ControllerBase
    {
        private readonly RegistroAlquilerLogic alquilerBL;

        public RegistroAlquilerController(RegistroAlquilerLogic alquilerLogic)
        {
            alquilerBL = alquilerLogic;
        }

        // ================= LISTAR =================
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var alquileres = await Task.Run(() => alquilerBL.Listado().Select(a => new AlquilerDTO
            {
                IdAlquiler = a.IdAlquiler,
                NombreProyecto = a.NombreProyecto,
                NombreEvento = a.NombreEvento,
                FechaAlquiler = a.FechaAlquiler,
                FechaDevolucionEstimada = a.FechaDevolucionEstimada,
                EstadoAlquiler = a.EstadoAlquiler,
                Total = a.Total
            }));

            return Ok(alquileres);
        }

        // ================= OBTENER POR ID =================
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var alquiler = await Task.Run(() => alquilerBL.ObtenerPorID(id));
            if (alquiler == null) return NotFound(new { mensaje = "Alquiler no encontrado" });
            return Ok(alquiler);
        }

        // ================= REGISTRAR =================
        [HttpPost]
        public async Task<IActionResult> Registrar([FromBody] AlquilerRequest request)
        {
            var nuevoAlquiler = await Task.Run(() => alquilerBL.Registrar(new RegistroAlquiler
            {
                IdProyecto = request.IdProyecto,
                FechaAlquiler = request.FechaAlquiler,
                FechaDevolucionEstimada = request.FechaDevolucionEstimada,
                EstadoAlquiler = request.EstadoAlquiler,
                IdMobiliario = request.IdMobiliario,
                Cantidad = request.Cantidad
            }));

            if (nuevoAlquiler == null)
            {
            
                return Ok(new { Exito = false, Mensaje = "Error al registrar el alquiler", Alquiler = (RegistroAlquiler)null });
            }

            return Ok(new { Exito = true, Mensaje = "Alquiler registrado correctamente", Alquiler = nuevoAlquiler });
        }





        // ================= ACTUALIZAR =================
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] AlquilerRequest request)
        {
            var actualizado = await Task.Run(() => alquilerBL.Actualizar(new RegistroAlquiler
            {
                IdAlquiler = id,
                IdProyecto = request.IdProyecto,
                FechaAlquiler = request.FechaAlquiler,
                FechaDevolucionEstimada = request.FechaDevolucionEstimada,
                EstadoAlquiler = request.EstadoAlquiler
            }));

            return Ok(actualizado);
        }

        // ================= ELIMINAR =================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var exito = await Task.Run(() => alquilerBL.Eliminar(id));
            return Ok(new { mensaje = "Alquiler eliminado correctamente" });
        }

        // ================= LISTAR DETALLE =================
   

        [HttpGet("Details/{id}")]
        public async Task<IActionResult> ListarDetalle(int id)
        {
   
            var detalle = await Task.Run(() => alquilerBL.findDetalle(id).Select(a => new DetalleAlquilerDTO
            {
                IdAlquiler = a.IdAlquiler,
                IdDetalle = a.IdDetalle,
                FechaAlquiler = a.FechaAlquiler,
                NombreMobiliario = a.NombreMobiliario,
                Cantidad = a.Cantidad,
                PrecioUnitario = a.PrecioUnitario,
                SubTotal = a.SubTotal
            }));

            return Ok(detalle);



        }
    }
}
