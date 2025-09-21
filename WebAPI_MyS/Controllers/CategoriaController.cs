using Microsoft.AspNetCore.Mvc;
using MyS.BusinessLogic.Logic;
using MyS.Models;
using WebAPI_MyS_Grupo5.DTOs.Categoria;

namespace WebAPI_MyS_Grupo5.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriaController : ControllerBase
    {
        private readonly CategoriaLogic categoriaBL;

        public CategoriaController(CategoriaLogic categoriaLogic)
        {
            categoriaBL = categoriaLogic;
        }

        // ================= LISTAR =================
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            return Ok(await Task.Run(() => categoriaBL.Listar().Select(c => new CategoriaDTO()
            {
                IdCategoria = c.IdCategoria,
                NombreCategoria = c.NombreCategoria,
                Descripcion = c.Descripcion
            })));
        }

        // ================= BUSCAR POR ID =================
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var categoria = await Task.Run(() => categoriaBL.ObtenerPorID(id));
            if (categoria == null)
                return NotFound(new { mensaje = "Categoría no encontrada" });

            return Ok(new CategoriaDTO
            {
                IdCategoria = categoria.IdCategoria,
                NombreCategoria = categoria.NombreCategoria,
                Descripcion = categoria.Descripcion
            });
        }

        // ================= REGISTRAR =================
        [HttpPost]
        public async Task<IActionResult> Registrar([FromBody] CategoriaRequest categoria)
        {
            return Ok(await Task.Run(() => categoriaBL.Registrar(new Categoria
            {
                NombreCategoria = categoria.NombreCategoria,
                Descripcion = categoria.Descripcion
            })));
        }

        // ================= ACTUALIZAR =================
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] CategoriaRequest categoria)
        {
            return Ok(await Task.Run(() => categoriaBL.Actualizar(new Categoria
            {
                IdCategoria = id,
                NombreCategoria = categoria.NombreCategoria,
                Descripcion = categoria.Descripcion
            })));
        }

        // ================= ELIMINAR =================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var resultado = await Task.Run(() => categoriaBL.Eliminar(id));
           
            return Ok(new { mensaje = "Categoría eliminada correctamente" });
        }
    }
}
