using Microsoft.AspNetCore.Mvc;
using MyS.BusinessLogic.Logic;
using MyS.Models;
using QuestPDF.Fluent;
using WebAPI_MyS.Controllers;
using WebAPI_MyS_Grupo5.DTOs.Cliente;

namespace WebAPI_MyS_Grupo5.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController : ControllerBase
    {
        private readonly ClienteLogic clienteBL;
        private readonly IGeneradorPDF generadorPDF;

        public ClienteController(ClienteLogic clienteLogic, IGeneradorPDF generadorPDF)
        {
            clienteBL = clienteLogic;
            this.generadorPDF = generadorPDF;
        }

        // GET: api/cliente

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            return Ok(await Task.Run(() => clienteBL.Listar().Select(c => new ClienteDTO()
            {
                IdCliente = c.IdCliente,
                NombreCliente = c.NombreCliente,
                Contacto = c.Contacto,
                Telefono = c.Telefono,
                Correo = c.Correo,
                NombrePais = c.NombrePais,
            })));
        }


        [HttpGet("reporte")]
        public IActionResult GenerarReporteListaClientes()
        {
            var report = generadorPDF.GeneratePdfQuest();
            byte[] pdfBytes = report.GeneratePdf();
            HttpContext.Response.Headers.ContentDisposition = $"inline; filename=\"ReporteClientes_{DateTime.Now:yyyyMMddHHmmss}.pdf\"";
            return File(pdfBytes, "application/pdf");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var cliente = await Task.Run(() => clienteBL.ObtenerPorID(id)); 
            if (cliente == null)
                return NotFound(new { mensaje = "Cliente no encontrado" });

            return Ok(cliente);
        }





        // POST: api/cliente
        [HttpPost]
        public async Task<IActionResult> Registrar([FromBody] ClienteRequest cliente)
        {
            return Ok(await Task.Run(() => clienteBL.Registrar(new Cliente
            {
                NombreCliente = cliente.NombreCliente,
                Contacto = cliente.Contacto,
                Telefono = cliente.Telefono,
                Correo = cliente.Correo,
                IdPais = cliente.IdPais
            })));
        }


        // PUT: api/cliente/5
        [HttpPut("{id}")]
     
               public async Task<IActionResult> Actualizar(int id, [FromBody] ClienteRequest cliente)
        {
            return Ok(await Task.Run(() => clienteBL.Actualizar(new Cliente
            {
                IdCliente = id,
                NombreCliente = cliente.NombreCliente,
                Contacto = cliente.Contacto,
                Telefono = cliente.Telefono,
                Correo = cliente.Correo,
                IdPais = cliente.IdPais
            })));
        }



        // DELETE: api/cliente/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var resultado = await Task.Run(() => clienteBL.Eliminar(id));
            return Ok(new { mensaje = "Cliente eliminado correctamente" });
        }
    }
}
