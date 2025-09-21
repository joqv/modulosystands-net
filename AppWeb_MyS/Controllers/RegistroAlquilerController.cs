using AppWeb_MyS_Grupo5.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;

namespace AppWeb_MyS_Grupo5.Controllers
{
    public class RegistroAlquilerController : Controller
    {
        private readonly IConfiguration configuracion;

        public RegistroAlquilerController(IConfiguration config)
        {
            configuracion = config;
        }

        private void SetError(Exception ex)
        {
            TempData["Error"] = "Error no se pudo realizar la acción: " + ex.Message;
        }

        private void SetError(string mensaje)
        {
            TempData["Error"] = "Error no se pudo realizar la acción: " + mensaje;
        }



        private void SetExito(string mensaje)
        {
            TempData["Exito"] = mensaje;
        }

        #region . MÉTODOS PRIVADOS .

        private List<RegistroAlquiler> obtenerAlquileres()
        {
            var listado = new List<RegistroAlquiler>();
            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                var mensaje = clienteHTTP.GetAsync("RegistroAlquiler").Result;
                var data = mensaje.Content.ReadAsStringAsync().Result;
                listado = JsonConvert.DeserializeObject<List<RegistroAlquiler>>(data);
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


        private List<RegistroProyecto> obtenerProyectos()
        {
            var listado = new List<RegistroProyecto>();
            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                var mensaje = clienteHTTP.GetAsync("RegistroProyecto").Result;
                var data = mensaje.Content.ReadAsStringAsync().Result;
                listado = JsonConvert.DeserializeObject<List<RegistroProyecto>>(data);
            }
            return listado;
        }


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



        private RegistroAlquiler obtenerPorId(int id)
        {
            RegistroAlquiler alquiler = null;
            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                var mensaje = clienteHTTP.GetAsync($"RegistroAlquiler/{id}").Result;
                var data = mensaje.Content.ReadAsStringAsync().Result;
                alquiler = JsonConvert.DeserializeObject<RegistroAlquiler>(data);
            }
            return alquiler;
        }

        private RegistroAlquiler registrarAlquiler(RegistroAlquiler alquiler)
        {
            // Rellenar valores nulos
            foreach (var prop in alquiler.GetType().GetProperties())
            {
                if (prop.GetValue(alquiler) == null)
                {
                    if (prop.PropertyType == typeof(string)) prop.SetValue(alquiler, "string");
                    else if (prop.PropertyType == typeof(int) || prop.PropertyType == typeof(int?)) prop.SetValue(alquiler, 0);
                    else if (prop.PropertyType == typeof(decimal) || prop.PropertyType == typeof(decimal?)) prop.SetValue(alquiler, 0m);
                    else if (prop.PropertyType == typeof(bool) || prop.PropertyType == typeof(bool?)) prop.SetValue(alquiler, false);
                    else if (prop.PropertyType == typeof(DateTime) || prop.PropertyType == typeof(DateTime?)) prop.SetValue(alquiler, DateTime.MinValue);
                }
            }


            RegistroAlquiler nuevoAlquiler = null;

            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                StringContent contenido = new StringContent(
                    JsonConvert.SerializeObject(alquiler),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );

                var mensaje = clienteHTTP.PostAsync("RegistroAlquiler", contenido).Result;

               
                var data = mensaje.Content.ReadAsStringAsync().Result;

                dynamic resultado = JsonConvert.DeserializeObject(data);

                if (resultado.Exito == false )
                {
                    SetError((string)"No se pudo registrar el alquiler");
                    return null; 
                }
          
                nuevoAlquiler = JsonConvert.DeserializeObject<RegistroAlquiler>(data);
            }

         
              return nuevoAlquiler; 

           
        }





private RegistroAlquiler actualizarAlquiler(RegistroAlquiler alquiler)
        {
            try
            {
                // Completar valores nulos
                foreach (var prop in alquiler.GetType().GetProperties())
                {
                    if (prop.GetValue(alquiler) == null)
                    {
                        if (prop.PropertyType == typeof(string)) prop.SetValue(alquiler, "string");
                        else if (prop.PropertyType == typeof(int) || prop.PropertyType == typeof(int?)) prop.SetValue(alquiler, 0);
                        else if (prop.PropertyType == typeof(decimal) || prop.PropertyType == typeof(decimal?)) prop.SetValue(alquiler, 0m);
                        else if (prop.PropertyType == typeof(bool) || prop.PropertyType == typeof(bool?)) prop.SetValue(alquiler, false);
                        else if (prop.PropertyType == typeof(DateTime) || prop.PropertyType == typeof(DateTime?)) prop.SetValue(alquiler, DateTime.MinValue);
                    }
                }

                using (var clienteHTTP = new HttpClient())
                {
                    clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                    StringContent contenido = new StringContent(
                        JsonConvert.SerializeObject(alquiler),
                        System.Text.Encoding.UTF8,
                        "application/json"
                    );

                    var mensaje = clienteHTTP.PutAsync($"RegistroAlquiler/{alquiler.IdAlquiler}", contenido).Result;

                    if (!mensaje.IsSuccessStatusCode)
                    {
                        string detalle = mensaje.Content.ReadAsStringAsync().Result;
                        string mensajeLimpio = detalle.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0];
                        throw new Exception($"Error HTTP {mensaje.StatusCode}: {mensajeLimpio}");
                    }

                    var data = mensaje.Content.ReadAsStringAsync().Result;
                    alquiler = JsonConvert.DeserializeObject<RegistroAlquiler>(data);
                }

                return alquiler;
            }
            catch (Exception ex)
            {
             
                throw new Exception($"Error al actualizar el alquiler: {ex.Message}", ex);
            }
        }


        private void eliminarAlquiler(int id)
        {
            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                var mensaje = clienteHTTP.DeleteAsync($"RegistroAlquiler/{id}").Result;
                if (!mensaje.IsSuccessStatusCode)
                {

                    string detalle = mensaje.Content.ReadAsStringAsync().Result;

                    string mensajeLimpio = detalle.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0];

                    throw new Exception(mensajeLimpio);
                }
            }
        }

        #endregion

        public IActionResult Index(int page = 1, int numreg = 5, string proyecto = "", string evento = "")
        {
            var alquileres = obtenerAlquileres();

            // FILTRAR POR PROYECTO
            if (!string.IsNullOrEmpty(proyecto))
                alquileres = alquileres.Where(a => a.NombreProyecto == proyecto).ToList();

            // FILTRAR POR EVENTO
            if (!string.IsNullOrEmpty(evento))
                alquileres = alquileres.Where(a => a.NombreEvento == evento).ToList();

            // PAGINACIÓN
            int totalRegistros = alquileres.Count();
            int totalPaginas = (int)Math.Ceiling((double)totalRegistros / numreg);
            int omitir = numreg * (page - 1);

            ViewBag.totalPaginas = totalPaginas;
            ViewBag.paginaActual = page;
            ViewBag.numreg = numreg;
            ViewBag.proyectoSeleccionado = proyecto;
            ViewBag.eventoSeleccionado = evento;

            // Dropdowns para la vista
            ViewBag.proyectos = new SelectList(obtenerProyectos(), "NombreProyecto", "NombreProyecto", proyecto);
            ViewBag.eventos = new SelectList(obtenerEventos(), "NombreEvento", "NombreEvento", evento);

            var resultadoPaginado = alquileres.Skip(omitir).Take(numreg).ToList();

            return View(resultadoPaginado);
        }



        public IActionResult Details(int id)
        {
            var alquileres = obtenerDetalleAlquiler(id);

            ViewBag.Id = id;

            if (alquileres == null)
                alquileres = new List<DetalleAlquiler>(); 

            return View(alquileres);
        }





        public IActionResult Create()

        { 

            List<string> estados = new List<string> { "Pendiente", "En Curso", "Finalizado" };

            ViewBag.estados = new SelectList(estados);
            ViewBag.proyectos = new SelectList(obtenerProyectos(), "IdProyecto", "NombreProyecto");
            ViewBag.mobiliarios = new SelectList(obtenerMobiliarios(), "IdMobiliario", "Nombre");


            return View(new RegistroAlquiler());
        }

        [HttpPost]
        public IActionResult Create(RegistroAlquiler alquiler)
        {
            var resultado = registrarAlquiler(alquiler);

            if (resultado == null)
            {
                List<string> estados = new List<string> { "Pendiente", "En Curso", "Finalizado" };
                ViewBag.estados = new SelectList(estados);
                ViewBag.proyectos = new SelectList(obtenerProyectos(), "IdProyecto", "NombreProyecto");
                ViewBag.mobiliarios = new SelectList(obtenerMobiliarios(), "IdMobiliario", "Nombre");
                return View(new RegistroAlquiler());
            }
            else
            {
                SetExito("Registro de alquiler creado correctamente.");
                return RedirectToAction("Index");

          
            }

        }

        public IActionResult Edit(int id)
        {
            var alquiler = obtenerPorId(id);

            List<string> estados = new List<string> { "Pendiente", "En Curso", "Finalizado" };

            ViewBag.estados = new SelectList(estados);
            ViewBag.proyectos = new SelectList(obtenerProyectos(), "IdProyecto", "NombreProyecto" , alquiler.IdProyecto);

            if (alquiler == null) return NotFound();
            return View(alquiler);
        }

        [HttpPost]
      
        public IActionResult Edit(RegistroAlquiler alquiler)
        {
            try
            {
                actualizarAlquiler(alquiler);
                SetExito("Registro de alquiler actualizado correctamente.");
                return RedirectToAction("Details", new { id = alquiler.IdAlquiler });
            }
            catch (Exception ex)
            {
                SetError(ex);
                List<string> estados = new List<string> { "Pendiente", "En Curso", "Finalizado" };
                ViewBag.estados = new SelectList(estados);
                ViewBag.proyectos = new SelectList(obtenerProyectos(), "IdProyecto", "NombreProyecto", alquiler.IdProyecto);
                return View(alquiler);
            }
        }
        public IActionResult Delete(int id)
        {
            var alquiler = obtenerPorId(id);
            return View(alquiler);
        }

        [HttpPost]
        [HttpPost]
        public IActionResult ConfirmacionEliminar(int IdAlquiler)
        {
            try
            {
                eliminarAlquiler(IdAlquiler);
                SetExito("Registro de alquiler eliminado correctamente.");
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                SetError(ex);
                var alquiler = obtenerPorId(IdAlquiler);
                return View("Delete", alquiler);
            }
        }
    }
}