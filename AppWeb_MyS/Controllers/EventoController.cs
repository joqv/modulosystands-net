using AppWeb_MyS_Grupo5.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace AppWeb_MyS_Grupo5.Controllers
{
    public class EventoController : Controller
    {
        private readonly IConfiguration configuracion;
        public EventoController(IConfiguration config)
        {
            configuracion = config;
        }

        private void SetError(Exception ex)
        {
            TempData["Error"] = "Error no se pudo realizar la acción: " + ex.Message;
        }

        private void SetExito(string mensaje)
        {
            TempData["Exito"] = mensaje;
        }



        #region . MÉTODOS PRIVADOS .

        private List<Evento> obtenerEventos()
        {
            var listado = new List<Evento>();
            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                var mensaje = clienteHTTP.GetAsync("Evento").Result;
                var data = mensaje.Content.ReadAsStringAsync().Result;
                listado = JsonConvert.DeserializeObject<List<Evento>>(data);
            }
            return listado;
        }

        private Evento obtenerPorId(int id)
        {
            Evento evento = null;
            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                var mensaje = clienteHTTP.GetAsync($"Evento/{id}").Result;
                var data = mensaje.Content.ReadAsStringAsync().Result;
                evento = JsonConvert.DeserializeObject<Evento>(data);
            }
            return evento;
        }

        private Evento registrarEvento(Evento evento)
        {
            foreach (var prop in evento.GetType().GetProperties())
            {
                if (prop.GetValue(evento) == null)
                {
                    if (prop.PropertyType == typeof(string))
                        prop.SetValue(evento, "string");
                    else if (prop.PropertyType == typeof(int) || prop.PropertyType == typeof(int?))
                        prop.SetValue(evento, 0);
                    else if (prop.PropertyType == typeof(decimal) || prop.PropertyType == typeof(decimal?))
                        prop.SetValue(evento, 0m);
                    else if (prop.PropertyType == typeof(bool) || prop.PropertyType == typeof(bool?))
                        prop.SetValue(evento, false);
                    else if (prop.PropertyType == typeof(DateTime) || prop.PropertyType == typeof(DateTime?))
                        prop.SetValue(evento, DateTime.MinValue);
                }
            }

            Evento nuevoEvento = null;
            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                StringContent contenido = new StringContent(
                    JsonConvert.SerializeObject(evento),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );
                var mensaje = clienteHTTP.PostAsync("Evento", contenido).Result;

                if (!mensaje.IsSuccessStatusCode)
                {
                    // Leemos el mensaje de la API
                    string detalle = mensaje.Content.ReadAsStringAsync().Result;

                    // Mensaje de SQL
                    string mensajeLimpio = detalle.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0];

                    throw new Exception(mensajeLimpio);
                }


                var data = mensaje.Content.ReadAsStringAsync().Result;
                nuevoEvento = JsonConvert.DeserializeObject<Evento>(data);
            }
            return nuevoEvento;
        }

        private Evento actualizarEvento(Evento evento)
        {
            foreach (var prop in evento.GetType().GetProperties())
            {
                if (prop.GetValue(evento) == null)
                {
                    if (prop.PropertyType == typeof(string))
                        prop.SetValue(evento, "string");
                    else if (prop.PropertyType == typeof(int) || prop.PropertyType == typeof(int?))
                        prop.SetValue(evento, 0);
                    else if (prop.PropertyType == typeof(decimal) || prop.PropertyType == typeof(decimal?))
                        prop.SetValue(evento, 0m);
                    else if (prop.PropertyType == typeof(bool) || prop.PropertyType == typeof(bool?))
                        prop.SetValue(evento, false);
                    else if (prop.PropertyType == typeof(DateTime) || prop.PropertyType == typeof(DateTime?))
                        prop.SetValue(evento, DateTime.MinValue);
                }
            }

            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                StringContent contenido = new StringContent(
                    JsonConvert.SerializeObject(evento),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );
                var mensaje = clienteHTTP.PutAsync($"Evento/{evento.IdEvento}", contenido).Result;
                if (!mensaje.IsSuccessStatusCode)
                {
                    // Leemos el mensaje de la API
                    string detalle = mensaje.Content.ReadAsStringAsync().Result;

                    // Mensaje de SQL
                    string mensajeLimpio = detalle.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0];

                    throw new Exception(mensajeLimpio);
                }


                var data = mensaje.Content.ReadAsStringAsync().Result;
                evento = JsonConvert.DeserializeObject<Evento>(data);
            }
            return evento;
        }

        private void eliminarEvento(int id)
        {
            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                var mensaje = clienteHTTP.DeleteAsync($"Evento/{id}").Result;
                if (!mensaje.IsSuccessStatusCode)
                {
                    // Leemos el mensaje de la API
                    string detalle = mensaje.Content.ReadAsStringAsync().Result;

                    // Mensaje de SQL
                    string mensajeLimpio = detalle.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0];

                    throw new Exception(mensajeLimpio);
                }

            }
        }

        #endregion

        public IActionResult Index()
        {
            var eventos = obtenerEventos();
            return View(eventos);
        }

        public IActionResult Details(int id)
        {
            var evento = obtenerPorId(id);
            return View(evento);
        }

        public IActionResult Delete(int id)
        {
            var evento = obtenerPorId(id);
            return View(evento);
        }

        [HttpPost]
        public IActionResult ConfirmacionEliminar(int idEvento)
        {
            try
            {
                eliminarEvento(idEvento);
                SetExito("Evento eliminado correctamente.");
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                SetError(ex);
                var evento = obtenerPorId(idEvento);
                return View("Delete", evento);
            }
        }


        public IActionResult Create()
        {
            return View(new Evento());
        }
        [HttpPost]
        public IActionResult Create(Evento evento)
        {
            try
            {
                registrarEvento(evento);
                SetExito("Evento registrado correctamente.");
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                SetError(ex);
                return View(evento);
            }
        }

        public IActionResult Edit(int id)
        {
            var evento = obtenerPorId(id);
            if (evento == null)
                return NotFound();

            return View(evento);
        }

        [HttpPost]
        public IActionResult Edit(Evento evento)
        {
            try
            {
                actualizarEvento(evento);
                SetExito("Evento actualizado correctamente.");
                return RedirectToAction("Details", new { id = evento.IdEvento });
            }
            catch (Exception ex)
            {
                SetError(ex);
                return View(evento);
            }
        }

    }
}