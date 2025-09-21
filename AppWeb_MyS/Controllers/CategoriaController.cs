using AppWeb_MyS_Grupo5.Filters;
using AppWeb_MyS_Grupo5.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace AppWeb_MyS_Grupo5.Controllers
{

    public class CategoriaController : Controller
    {
        private readonly IConfiguration configuracion;
        public CategoriaController(IConfiguration config)
        {
            configuracion = config;
        }

        #region . MÉTODOS PRIVADOS .

        private List<Categoria> obtenerCategorias()
        {
            var listado = new List<Categoria>();
            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                var mensaje = clienteHTTP.GetAsync("Categoria").Result;
                var data = mensaje.Content.ReadAsStringAsync().Result;
                listado = JsonConvert.DeserializeObject<List<Categoria>>(data);
            }
            return listado;
        }

        private Categoria obtenerPorId(int id)
        {
            Categoria categoria = null;
            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                var mensaje = clienteHTTP.GetAsync($"Categoria/{id}").Result;
                var data = mensaje.Content.ReadAsStringAsync().Result;
                categoria = JsonConvert.DeserializeObject<Categoria>(data);
            }
            return categoria;
        }

        private Categoria registrarCategoria(Categoria categoria)
        {
            
            foreach (var prop in categoria.GetType().GetProperties())
            {
                if (prop.GetValue(categoria) == null)
                {
                    if (prop.PropertyType == typeof(string))
                        prop.SetValue(categoria, "string");
                    else if (prop.PropertyType == typeof(int) || prop.PropertyType == typeof(int?))
                        prop.SetValue(categoria, 0);
                    else if (prop.PropertyType == typeof(decimal) || prop.PropertyType == typeof(decimal?))
                        prop.SetValue(categoria, 0m);
                    else if (prop.PropertyType == typeof(bool) || prop.PropertyType == typeof(bool?))
                        prop.SetValue(categoria, false);
                    else if (prop.PropertyType == typeof(DateTime) || prop.PropertyType == typeof(DateTime?))
                        prop.SetValue(categoria, DateTime.MinValue);
                }
            }

            Categoria nuevaCategoria = null;

            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                StringContent contenido = new StringContent(
                    JsonConvert.SerializeObject(categoria),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );
                var mensaje = clienteHTTP.PostAsync("Categoria", contenido).Result;
                var data = mensaje.Content.ReadAsStringAsync().Result;
                nuevaCategoria = JsonConvert.DeserializeObject<Categoria>(data);


         
            }

            return nuevaCategoria;
        }

        private Categoria actualizarCategoria(Categoria categoria)
        {
            // Rellenar valores por defecto automáticamente para el JSON
            foreach (var prop in categoria.GetType().GetProperties())
            {
                if (prop.GetValue(categoria) == null)
                {
                    if (prop.PropertyType == typeof(string))
                        prop.SetValue(categoria, "string");
                    else if (prop.PropertyType == typeof(int) || prop.PropertyType == typeof(int?))
                        prop.SetValue(categoria, 0);
                    else if (prop.PropertyType == typeof(decimal) || prop.PropertyType == typeof(decimal?))
                        prop.SetValue(categoria, 0m);
                    else if (prop.PropertyType == typeof(bool) || prop.PropertyType == typeof(bool?))
                        prop.SetValue(categoria, false);
                    else if (prop.PropertyType == typeof(DateTime) || prop.PropertyType == typeof(DateTime?))
                        prop.SetValue(categoria, DateTime.MinValue);
                }
            }

            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                StringContent contenido = new StringContent(
                    JsonConvert.SerializeObject(categoria),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );
                var mensaje = clienteHTTP.PutAsync($"Categoria/{categoria.IdCategoria}", contenido).Result;
                var data = mensaje.Content.ReadAsStringAsync().Result;
                categoria = JsonConvert.DeserializeObject<Categoria>(data);

                if (!mensaje.IsSuccessStatusCode)
                {
                    // Leemos el mensaje de la API
                    string detalle = mensaje.Content.ReadAsStringAsync().Result;

                    // Mensaje de SQL
                    string mensajeLimpio = detalle.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0];

                    throw new Exception(mensajeLimpio);
                }

            }

            return categoria;
        }

        private void eliminarCategoria(int id)
        {
            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                var respuesta = clienteHTTP.DeleteAsync($"Categoria/{id}").Result;

                if (!respuesta.IsSuccessStatusCode)
                {
                    // Leemos el mensaje de la API
                    string detalle = respuesta.Content.ReadAsStringAsync().Result;

                    // Mensaje de SQL
                    string mensajeLimpio = detalle.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0];

                    throw new Exception( mensajeLimpio);
                }
            }
        }



        #endregion

        public IActionResult Index()
        {
            var categorias = obtenerCategorias();
            return View(categorias);
        }

        public IActionResult Details(int id)
        {
            var categoria = obtenerPorId(id);
            return View(categoria);
        }

        public IActionResult Delete(int id)
        {
            var categoria = obtenerPorId(id);
            return View(categoria);
        }
        public IActionResult Edit(int id)
        {
            var categoria = obtenerPorId(id);
            return View(categoria);
        }

        public IActionResult Create()
        {
            return View(new Categoria());
        }



        [HttpPost]
        public IActionResult ConfirmacionEliminar(int idCategoria)
        {
            try
            {
                eliminarCategoria(idCategoria);

                TempData["Exito"] = "Categoría eliminada correctamente.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "No se pudo eliminar la categoría: " + ex.Message;

                var categoria = obtenerPorId(idCategoria);
                return View("Delete", categoria);
            }
        }



        [HttpPost]
        public IActionResult Create(Categoria categoria)
        {
            
                registrarCategoria(categoria);      
                TempData["Exito"] = "Categoría registrada correctamente.";
                return RedirectToAction("Index");
        
        }

        [HttpPost]
        public IActionResult Edit(Categoria categoria)
        {
            try
            {
                actualizarCategoria(categoria);

                TempData["Exito"] = "Categoría actualizada correctamente.";
                return RedirectToAction("Details", new { id = categoria.IdCategoria });
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Ocurrió un error: " + ex.Message;
                return View(categoria);
            }
        }

    }
}