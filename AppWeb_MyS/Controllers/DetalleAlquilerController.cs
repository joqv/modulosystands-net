using AppWeb_MyS_Grupo5.Models;
using Azure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using Newtonsoft.Json;

namespace AppWeb_MyS_Grupo5.Controllers
{
    public class DetalleAlquilerController : Controller
    {
        private readonly IConfiguration configuracion;

        public DetalleAlquilerController(IConfiguration config)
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
                private List<DetalleAlquiler> obtenerDetalleAlquiler(int id)
        {
            var listado = new List<DetalleAlquiler>();

            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                var mensaje = clienteHTTP.GetAsync($"RegistroAlquiler/Details/{id}").Result;

                if (mensaje.IsSuccessStatusCode)
                {
                    var data = mensaje.Content.ReadAsStringAsync().Result;
                    listado = JsonConvert.DeserializeObject<List<DetalleAlquiler>>(data);
                }
            }

            return listado;
        }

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

        private DetalleAlquiler obtenerPorId(int id)
        {
            DetalleAlquiler detalle = null;
            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                var mensaje = clienteHTTP.GetAsync($"DetalleAlquiler/{id}").Result;
                var data = mensaje.Content.ReadAsStringAsync().Result;
                detalle = JsonConvert.DeserializeObject<DetalleAlquiler>(data);
            }
            return detalle;
        }


        private DetalleAlquiler registrarDetalle(DetalleAlquiler detalle)
        {
            // Rellenar valores por defecto
            foreach (var prop in detalle.GetType().GetProperties())
            {
                if (prop.GetValue(detalle) == null)
                {
                    if (prop.PropertyType == typeof(string))
                    {
                        prop.SetValue(detalle, "string");
                    }
                    else if (prop.PropertyType == typeof(int) || prop.PropertyType == typeof(int?))
                    {
                        prop.SetValue(detalle, 0);
                    }
                    else if (prop.PropertyType == typeof(decimal) || prop.PropertyType == typeof(decimal?))
                    {
                        prop.SetValue(detalle, 0m);
                    }
                    else if (prop.PropertyType == typeof(bool) || prop.PropertyType == typeof(bool?))
                    {
                        prop.SetValue(detalle, false);
                    }
                    else if (prop.PropertyType == typeof(DateTime) || prop.PropertyType == typeof(DateTime?))
                    {
                        prop.SetValue(detalle, DateTime.MinValue);
                    }
                }
            }
            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                StringContent contenido = new StringContent(
                    JsonConvert.SerializeObject(detalle),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );
                var mensaje = clienteHTTP.PostAsync("DetalleAlquiler", contenido).Result;
                if (!mensaje.IsSuccessStatusCode)
                {

                    string detalles = mensaje.Content.ReadAsStringAsync().Result;

                    string mensajeLimpio = detalles.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0];

                    throw new Exception(mensajeLimpio);
                }
                var data = mensaje.Content.ReadAsStringAsync().Result;
                detalle = JsonConvert.DeserializeObject<DetalleAlquiler>(data);
            }

            return detalle;
        }

        private DetalleAlquiler actualizarDetalle(DetalleAlquiler detalle)
        {
            foreach (var prop in detalle.GetType().GetProperties())
            {
                if (prop.GetValue(detalle) == null)
                {
                    if (prop.PropertyType == typeof(string))
                    {
                        prop.SetValue(detalle, "string");
                    }
                    else if (prop.PropertyType == typeof(int) || prop.PropertyType == typeof(int?))
                    {
                        prop.SetValue(detalle, 0);
                    }
                    else if (prop.PropertyType == typeof(decimal) || prop.PropertyType == typeof(decimal?))
                    {
                        prop.SetValue(detalle, 0m);
                    }
                    else if (prop.PropertyType == typeof(bool) || prop.PropertyType == typeof(bool?))
                    {
                        prop.SetValue(detalle, false);
                    }
                    else if (prop.PropertyType == typeof(DateTime) || prop.PropertyType == typeof(DateTime?))
                    {
                        prop.SetValue(detalle, DateTime.MinValue);
                    }
                }
            }

            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                StringContent contenido = new StringContent(
                    JsonConvert.SerializeObject(detalle),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );
                var mensaje = clienteHTTP.PutAsync($"DetalleAlquiler/{detalle.IdDetalle}", contenido).Result;
                var data = mensaje.Content.ReadAsStringAsync().Result;
                if (!mensaje.IsSuccessStatusCode)
                {

                    string detalles = mensaje.Content.ReadAsStringAsync().Result;

                    string mensajeLimpio = detalles.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0];

                    throw new Exception(mensajeLimpio);
                }
                detalle = JsonConvert.DeserializeObject<DetalleAlquiler>(data);
            }

            return detalle;
        }

        private void eliminarDetalle(int id)
        {
            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                var mensaje = clienteHTTP.DeleteAsync($"DetalleAlquiler/{id}").Result;
                if (!mensaje.IsSuccessStatusCode)
                {

                    string detalles = mensaje.Content.ReadAsStringAsync().Result;

                    string mensajeLimpio = detalles.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0];

                    throw new Exception(mensajeLimpio);
                }
            }
        }

        #endregion
        public IActionResult Details(int id)
        {
            var detalle = obtenerPorId(id);
            return View(detalle);
        }

        public IActionResult Create(int id)
        {

            ViewBag.IdAlquiler = id;


            ViewBag.mobiliarios = new SelectList(obtenerMobiliarios(), "IdMobiliario", "Nombre");

            return View(new DetalleAlquiler());
        }

        [HttpPost]
        public IActionResult Create(DetalleAlquiler detalle)
        {
            try
            {
                registrarDetalle(detalle);
                SetExito("Detalle registrado correctamente.");
            }
            catch (Exception ex)
            {
                SetError( ex) ;
                ViewBag.IdAlquiler = detalle.IdAlquiler;
                ViewBag.mobiliarios = new SelectList(obtenerMobiliarios(), "IdMobiliario", "Nombre", detalle.IdMobiliario);
                return View(detalle);
            }

            return RedirectToAction(
                actionName: "Details",
                controllerName: "RegistroAlquiler",
                routeValues: new { id = detalle.IdAlquiler }
            );
        }


        public IActionResult Edit(int id)
        {
            var detalle = obtenerPorId(id);


            ViewBag.IdAlquiler = detalle.IdAlquiler;

            ViewBag.mobiliarios = new SelectList(obtenerMobiliarios(), "IdMobiliario", "Nombre", detalle.IdMobiliario);


            return View(detalle);
        }



        [HttpPost]
        public IActionResult Edit(DetalleAlquiler detalle)
        {
            try
            {
                actualizarDetalle(detalle);
                SetExito("Detalle actualizado correctamente.");
            }
            catch (Exception ex)
            {
                SetError(ex);
                ViewBag.IdAlquiler = detalle.IdAlquiler;
                ViewBag.mobiliarios = new SelectList(obtenerMobiliarios(), "IdMobiliario", "Nombre", detalle.IdMobiliario);
                return View(detalle);
            }

            return RedirectToAction(
                actionName: "Details",
                controllerName: "RegistroAlquiler",
                routeValues: new { id = detalle.IdAlquiler }
            );
        }




        public IActionResult Delete(int id)
        {
            var detalle = obtenerPorId(id);
            ViewBag.IdAlquiler = detalle.IdAlquiler;

            return View(detalle);
        }

        [HttpPost]
        public IActionResult ConfirmacionEliminar(int IdDetalle)
        {
            var detalle = obtenerPorId(IdDetalle);
            try
            {
                SetExito("Detalle eliminado correctamente");
                eliminarDetalle(IdDetalle);
            }
            catch (Exception ex)
            {
                ViewBag.IdAlquiler = detalle.IdAlquiler;

                SetError(ex);
                return View(detalle);
            }
      

            return RedirectToAction(
                actionName: "Details",
                controllerName: "RegistroAlquiler",
                routeValues: new { id = detalle.IdAlquiler }
            );
        }
    }
}