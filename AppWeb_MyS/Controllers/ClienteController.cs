using AppWeb_MyS_Grupo5.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using AppWeb_MyS_Grupo5.Filters;

namespace AppWeb_MyS_Grupo5.Controllers
{

    public class ClienteController : Controller
    {
        private readonly IConfiguration configuracion;
        public ClienteController(IConfiguration config)
        {
            configuracion = config;
        }

        #region . MÉTODOS PRIVADOS .

        private List<Cliente> obtenerClientes()
        {
            var listado = new List<Cliente>();
            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                var mensaje = clienteHTTP.GetAsync("Cliente").Result;
                var data = mensaje.Content.ReadAsStringAsync().Result;
                listado = JsonConvert.DeserializeObject<List<Cliente>>(data);
            }
            return listado;
        }


        private byte[] obtenerReportePDF()
        {
            byte[] pdfBytes;
            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                var mensaje = clienteHTTP.GetAsync("Cliente/reporte").Result;
                if (mensaje.IsSuccessStatusCode)
                {
                    pdfBytes = mensaje.Content.ReadAsByteArrayAsync().Result;
                }
                else
                {
                    string detalle = mensaje.Content.ReadAsStringAsync().Result;
                    string mensajeLimpio = detalle.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0];
                    throw new Exception("API: " + mensajeLimpio);
                }
            }
            return pdfBytes;
        }


        private List<Pais> obtenerPaises()
        {
            var listado = new List<Pais>();
            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                var mensaje = clienteHTTP.GetAsync("Pais").Result;
                var data = mensaje.Content.ReadAsStringAsync().Result;
                listado = JsonConvert.DeserializeObject<List<Pais>>(data);
            }
            return listado;
        }





        private Cliente obtenerPorId(int id)
        {
            Cliente cliente = null;
            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                var mensaje = clienteHTTP.GetAsync($"Cliente/{id}").Result;
                var data = mensaje.Content.ReadAsStringAsync().Result;
                cliente = JsonConvert.DeserializeObject<Cliente>(data);
            }
            return cliente;
        }


        private Cliente registrarCliente(Cliente cliente)
        {
            foreach (var prop in cliente.GetType().GetProperties())
            {
                if (prop.GetValue(cliente) == null)
                {
                    if (prop.PropertyType == typeof(string))
                        prop.SetValue(cliente, "string");
                    else if (prop.PropertyType == typeof(int) || prop.PropertyType == typeof(int?))
                        prop.SetValue(cliente, 0);
                    else if (prop.PropertyType == typeof(decimal) || prop.PropertyType == typeof(decimal?))
                        prop.SetValue(cliente, 0m);
                }
            }

            Cliente nuevoCliente = null;

            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);

                StringContent contenido = new StringContent(
                    JsonConvert.SerializeObject(cliente),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );

                var mensaje = clienteHTTP.PostAsync("Cliente", contenido).Result;

                if (!mensaje.IsSuccessStatusCode)
                {
                    string detalle = mensaje.Content.ReadAsStringAsync().Result;

                    // Me quedo solo con la primera línea para no mostrar el stacktrace entero
                    string mensajeLimpio = detalle.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0];

                    throw new Exception(mensajeLimpio);
                }

                var data = mensaje.Content.ReadAsStringAsync().Result;
                nuevoCliente = JsonConvert.DeserializeObject<Cliente>(data);
            }

            return nuevoCliente;
        }




        private Cliente actualizarCliente(Cliente cliente)
        {

            // Rellenar valores por defecto automáticamente para el JSON
            foreach (var prop in cliente.GetType().GetProperties())
            {
                if (prop.GetValue(cliente) == null)
                {
                    if (prop.PropertyType == typeof(string))
                    {
                        prop.SetValue(cliente, "string");
                    }
                    else if (prop.PropertyType == typeof(int) || prop.PropertyType == typeof(int?))
                    {
                        prop.SetValue(cliente, 0);
                    }
                    else if (prop.PropertyType == typeof(decimal) || prop.PropertyType == typeof(decimal?))
                    {
                        prop.SetValue(cliente, 0m);
                    }

                }
            }
            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                StringContent contenido = new StringContent(JsonConvert.SerializeObject(cliente),
                    System.Text.Encoding.UTF8, "application/json");
                var mensaje = clienteHTTP.PutAsync($"Cliente/{cliente.IdCliente}", contenido).Result;

                if (!mensaje.IsSuccessStatusCode)
                {
                    string detalle = mensaje.Content.ReadAsStringAsync().Result;

                    // Me quedo solo con la primera línea para no mostrar el stacktrace entero
                    string mensajeLimpio = detalle.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0];

                    throw new Exception(mensajeLimpio);
                }


                var data = mensaje.Content.ReadAsStringAsync().Result;
                cliente = JsonConvert.DeserializeObject<Cliente>(data);

         

            }
            return cliente;
        }

        private void eliminarCliente(int id)
        {
            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
                var mensaje = clienteHTTP.DeleteAsync($"Cliente/{id}").Result;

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


        public IActionResult Index(int page = 1, int numreg = 15, string pais = "")
        {
            var clientes = obtenerClientes();

            if (!string.IsNullOrEmpty(pais))
                clientes = clientes.Where(l => l.NombrePais == pais).ToList();

            // PAGINACIÓN  
            int totalRegistros = clientes.Count();
            int totalPaginas = (int)Math.Ceiling((double)totalRegistros / numreg);
            int omitir = numreg * (page - 1);

            ViewBag.totalPaginas = totalPaginas;
            ViewBag.paginaActual = page;
            ViewBag.paisSeleccionado = pais;
            ViewBag.numreg = numreg;
            ViewBag.paises = new SelectList(obtenerPaises(), "NombrePais", "NombrePais", pais);

            var resultadoPaginado = clientes.Skip(omitir).Take(numreg).ToList();

            return View(resultadoPaginado);
        }


        public IActionResult ReportePDF()
        {
            try
            {
                var pdfBytes = obtenerReportePDF();

                if (pdfBytes == null || pdfBytes.Length == 0)
                {
                    TempData["Error"] = "No se pudo generar el reporte: el API no devolvió datos.";
                    return RedirectToAction("Index");
                }

                return File(
                    fileContents: pdfBytes,
                    contentType: "application/pdf"
                );
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al generar el reporte: " + ex.Message;
                return RedirectToAction("Index");
            }
        }


        public IActionResult Details(int id)
        {
            var producto = obtenerPorId(id);
            return View(producto);
        }




        public IActionResult Delete(int id)
        {
            var cliente = obtenerPorId(id);
            return View(cliente);
        }

        [HttpPost]
        public IActionResult ConfirmacionEliminar(int IdCliente)
        {
            try
            {
                eliminarCliente(IdCliente);

                TempData["Exito"] = "Cliente eliminada correctamente.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "No se pudo eliminar al cliente: " + ex.Message;

                var categoria = obtenerPorId(IdCliente);
                return View("Delete", categoria);
            }
        }


        public IActionResult Create()
        {
            ViewBag.paises = new SelectList(obtenerPaises(), "IdPais", "NombrePais");
  
            return View(new Cliente());
        }



        [HttpPost]
        public IActionResult Create(Cliente cliente)
        {
            try
            {
                registrarCliente(cliente);
                TempData["Exito"] = "Cliente registrado correctamente.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
     
      
                TempData["Error"] = "No se pudo registrar el cliente:" + ex.Message;
                ViewBag.paises = new SelectList(obtenerPaises(), "IdPais", "NombrePais");
                return View(cliente); 
            }
        }






        public IActionResult Edit(int id)
        {
            var cliente = obtenerPorId(id);

            ViewBag.paises = new SelectList(obtenerPaises(), "IdPais", "NombrePais", cliente.IdPais);
            
  

            return View(cliente);
        }

        [HttpPost]
        public IActionResult Edit(Cliente cliente)
        {


            try
            {

                actualizarCliente(cliente);
                TempData["Exito"] = "Cliente actualizado correctamente.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
          

                TempData["Error"] = "No se pudo actualizar al cliente:" + ex.Message;
                ViewBag.paises = new SelectList(obtenerPaises(), "IdPais", "NombrePais");
                return View(cliente); 
            }




        }



    }
}
