using AppWeb_MyS_Grupo5.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Configuration;

namespace AppWeb_MyS_Grupo5.Controllers
{
    public class MobiliarioController : Controller
    {
        private readonly IConfiguration configuracion;


        private void SetError(Exception ex)
        {
            TempData["Error"] = "Error no se pudo realizar la acción: " + ex.Message;
        }

        private void SetExito(string mensaje)
        {
            TempData["Exito"] = mensaje;
        }


        public MobiliarioController(IConfiguration config)
        {
            configuracion = config;
        }
       

        #region . MÉTODOS PRIVADOS .

        private List<Mobiliario> obtenerMobiliarios()
        {
            var listado = new List<Mobiliario>();
            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                var mensaje = clienteHTTP.GetAsync("Mobiliario").Result;

                var data = mensaje.Content.ReadAsStringAsync().Result;
                listado = JsonConvert.DeserializeObject<List<Mobiliario>>(data);
            }
            return listado;
        }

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


        private Mobiliario obtenerPorId(int id)
        {
            Mobiliario mobiliario = null;
            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                var mensaje = clienteHTTP.GetAsync($"Mobiliario/{id}").Result;
                var data = mensaje.Content.ReadAsStringAsync().Result;
                mobiliario = JsonConvert.DeserializeObject<Mobiliario>(data);
            }
            return mobiliario;
        }

        private Mobiliario registrarMobiliario(Mobiliario mobiliario)
        {
            foreach (var prop in mobiliario.GetType().GetProperties())
            {
                if (prop.GetValue(mobiliario) == null)
                {
                    if (prop.PropertyType == typeof(string))
                        prop.SetValue(mobiliario, "string");
                    else if (prop.PropertyType == typeof(int) || prop.PropertyType == typeof(int?))
                        prop.SetValue(mobiliario, 0);
                    else if (prop.PropertyType == typeof(decimal) || prop.PropertyType == typeof(decimal?))
                        prop.SetValue(mobiliario, 0m);
                    else if (prop.PropertyType == typeof(bool) || prop.PropertyType == typeof(bool?))
                        prop.SetValue(mobiliario, false);
                    else if (prop.PropertyType == typeof(DateTime) || prop.PropertyType == typeof(DateTime?))
                        prop.SetValue(mobiliario, DateTime.MinValue);
                }
            }

            Mobiliario nuevoMobiliario = null;
            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                StringContent contenido = new StringContent(
                    JsonConvert.SerializeObject(mobiliario),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );
                var mensaje = clienteHTTP.PostAsync("Mobiliario", contenido).Result;
                if (!mensaje.IsSuccessStatusCode)
                {

                    string detalle = mensaje.Content.ReadAsStringAsync().Result;

                    string mensajeLimpio = detalle.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0];

                    throw new Exception(mensajeLimpio);
                }
                var data = mensaje.Content.ReadAsStringAsync().Result;
                nuevoMobiliario = JsonConvert.DeserializeObject<Mobiliario>(data);
            }
            return nuevoMobiliario;
        }

        private Mobiliario actualizarMobiliario(Mobiliario mobiliario)
        {
            foreach (var prop in mobiliario.GetType().GetProperties())
            {
                if (prop.GetValue(mobiliario) == null)
                {
                    if (prop.PropertyType == typeof(string))
                        prop.SetValue(mobiliario, "string");
                    else if (prop.PropertyType == typeof(int) || prop.PropertyType == typeof(int?))
                        prop.SetValue(mobiliario, 0);
                    else if (prop.PropertyType == typeof(decimal) || prop.PropertyType == typeof(decimal?))
                        prop.SetValue(mobiliario, 0m);
                    else if (prop.PropertyType == typeof(bool) || prop.PropertyType == typeof(bool?))
                        prop.SetValue(mobiliario, false);
                    else if (prop.PropertyType == typeof(DateTime) || prop.PropertyType == typeof(DateTime?))
                        prop.SetValue(mobiliario, DateTime.MinValue);
                }
            }

            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                StringContent contenido = new StringContent(
                    JsonConvert.SerializeObject(mobiliario),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );
                var mensaje = clienteHTTP.PutAsync($"Mobiliario/{mobiliario.IdMobiliario}", contenido).Result;
                if (!mensaje.IsSuccessStatusCode)
                {
                    string detalle = mensaje.Content.ReadAsStringAsync().Result;
             
                    string mensajeLimpio = detalle.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0];

                    throw new Exception(mensajeLimpio);
                }
                var data = mensaje.Content.ReadAsStringAsync().Result;
                mobiliario = JsonConvert.DeserializeObject<Mobiliario>(data);
            }
            return mobiliario;
        }

        private void eliminarMobiliario(int id)
        {
            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                var mensaje = clienteHTTP.DeleteAsync($"Mobiliario/{id}").Result;
            }
        }

        #endregion

        #region . ACCIONES PÚBLICAS .

        public IActionResult Index(int page = 1, int numreg = 15, string categoria = "")
        {
            var mobiliarios = obtenerMobiliarios();

            // FILTRAR POR CATEGORÍA
            if (!string.IsNullOrEmpty(categoria))
                mobiliarios = mobiliarios.Where(m => m.NombreCategoria == categoria).ToList();

            // PAGINACIÓN
            int totalRegistros = mobiliarios.Count();
            int totalPaginas = (int)Math.Ceiling((double)totalRegistros / numreg);
            int omitir = numreg * (page - 1);

            ViewBag.totalPaginas = totalPaginas;
            ViewBag.paginaActual = page;
            ViewBag.categoriaSeleccionada = categoria;
            ViewBag.numreg = numreg;
            ViewBag.categorias = new SelectList(obtenerCategorias(), "NombreCategoria", "NombreCategoria", categoria);

            var resultadoPaginado = mobiliarios.Skip(omitir).Take(numreg).ToList();

            return View(resultadoPaginado);
        }


        public IActionResult Details(int id)
        {
            var mobiliario = obtenerPorId(id);
            return View(mobiliario);
        }

        public IActionResult Delete(int id)
        {
            var mobiliario = obtenerPorId(id);
            return View(mobiliario);
        }

        [HttpPost]
        public IActionResult ConfirmacionEliminar(int idMobiliario)
        {
            try
            {
                eliminarMobiliario(idMobiliario);
                SetExito("Mobiliario eliminado correctamente.");
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                SetError(ex);
                var mobiliario = obtenerPorId(idMobiliario);
                return View("Delete", mobiliario);
            }
        }

        public IActionResult Create()
        {

            var estados = new List<string> { "En uso", "Disponible", "Agotado" };

            ViewBag.Estados = new SelectList(estados);

            ViewBag.categorias = new SelectList(obtenerCategorias(), "IdCategoria", "NombreCategoria");


            return View(new Mobiliario());
        }

        [HttpPost]
        public IActionResult Create(Mobiliario mobiliario)
        {
            try
            {
                registrarMobiliario(mobiliario);
                SetExito("Mobiliario registrado correctamente.");
                return RedirectToAction("Index");
            }
            catch (Exception ex)

            {

                var estados = new List<string> { "En uso", "Disponible", "Agotado" };


                ViewBag.Estados = new SelectList(estados, mobiliario.EstadoMobiliario);


                ViewBag.categorias = new SelectList(obtenerCategorias(), "IdCategoria", "NombreCategoria");

                SetError(ex);
                return View(mobiliario);
            }
        }

        public IActionResult Edit(int id)
        {
            var mobiliario = obtenerPorId(id);

      
            var estados = new List<string> { "En uso", "Disponible", "Agotado" };

     
            ViewBag.Estados = new SelectList(estados, mobiliario.EstadoMobiliario);

            ViewBag.categorias = new SelectList(obtenerCategorias(), "IdCategoria", "NombreCategoria", mobiliario.CategoriaId);

            return View(mobiliario);
        }


        [HttpPost]
        public IActionResult Edit(Mobiliario mobiliario)
        {
            try
            {
                actualizarMobiliario(mobiliario);
                SetExito("Mobiliario actualizado correctamente.");
                return RedirectToAction("Details", new { id = mobiliario.IdMobiliario });
            }
            catch (Exception ex)
            {

                var estados = new List<string> { "En uso", "Disponible", "Agotado" };


                ViewBag.Estados = new SelectList(estados, mobiliario.EstadoMobiliario);

                ViewBag.categorias = new SelectList(obtenerCategorias(), "IdCategoria", "NombreCategoria", mobiliario.CategoriaId);


                SetError(ex);
                return View(mobiliario);
            }
        }

        #endregion
    }
}