using AppWeb_MyS_Grupo5.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;

namespace AppWeb_MyS_Grupo5.Controllers
{
	public class RegistroProyectoController : Controller
	{
		private readonly IConfiguration configuracion;

		public RegistroProyectoController(IConfiguration config)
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

		private RegistroProyecto obtenerPorId(int id)
		{
			RegistroProyecto proyecto = null;
			using (var clienteHTTP = new HttpClient())
			{
				clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
				var mensaje = clienteHTTP.GetAsync($"RegistroProyecto/{id}").Result;
				var data = mensaje.Content.ReadAsStringAsync().Result;
				proyecto = JsonConvert.DeserializeObject<RegistroProyecto>(data);
			}
			return proyecto;
		}

		private RegistroProyecto registrarProyecto(RegistroProyecto proyecto)
		{
			foreach (var prop in proyecto.GetType().GetProperties())
			{
				if (prop.GetValue(proyecto) == null)
				{
					if (prop.PropertyType == typeof(string))
					{
						prop.SetValue(proyecto, "string");
					}
					else if (prop.PropertyType == typeof(int) || prop.PropertyType == typeof(int?))
					{
						prop.SetValue(proyecto, 0);
					}
					else if (prop.PropertyType == typeof(decimal) || prop.PropertyType == typeof(decimal?))
					{
						prop.SetValue(proyecto, 0m);
					}
					else if (prop.PropertyType == typeof(bool) || prop.PropertyType == typeof(bool?))
					{
						prop.SetValue(proyecto, false);
					}
					else if (prop.PropertyType == typeof(DateTime) || prop.PropertyType == typeof(DateTime?))
					{
						prop.SetValue(proyecto, DateTime.MinValue);
					}

				}
			}
			RegistroProyecto nuevoProyecto = null;
			using (var clienteHTTP = new HttpClient())
			{
				clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
				StringContent contenido = new StringContent(
					JsonConvert.SerializeObject(proyecto),
					System.Text.Encoding.UTF8,
					"application/json"
				);
				var mensaje = clienteHTTP.PostAsync("RegistroProyecto", contenido).Result;
				if (!mensaje.IsSuccessStatusCode)
				{

					string detalle = mensaje.Content.ReadAsStringAsync().Result;

					string mensajeLimpio = detalle.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0];

					throw new Exception(mensajeLimpio);
				}

				var data = mensaje.Content.ReadAsStringAsync().Result;
				nuevoProyecto = JsonConvert.DeserializeObject<RegistroProyecto>(data);
			}
			return nuevoProyecto;
		}

		private RegistroProyecto actualizarProyecto(RegistroProyecto proyecto)
		{
			foreach (var prop in proyecto.GetType().GetProperties())
			{
				if (prop.GetValue(proyecto) == null)
				{
					if (prop.PropertyType == typeof(string))
					{
						prop.SetValue(proyecto, "string");
					}
					else if (prop.PropertyType == typeof(int) || prop.PropertyType == typeof(int?))
					{
						prop.SetValue(proyecto, 0);
					}
					else if (prop.PropertyType == typeof(decimal) || prop.PropertyType == typeof(decimal?))
					{
						prop.SetValue(proyecto, 0m);
					}
					else if (prop.PropertyType == typeof(bool) || prop.PropertyType == typeof(bool?))
					{
						prop.SetValue(proyecto, false);
					}
					else if (prop.PropertyType == typeof(DateTime) || prop.PropertyType == typeof(DateTime?))
					{
						prop.SetValue(proyecto, DateTime.MinValue);
					}

				}
			}


			using (var clienteHTTP = new HttpClient())
			{
				clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
				StringContent contenido = new StringContent(
					JsonConvert.SerializeObject(proyecto),
					System.Text.Encoding.UTF8,
					"application/json"
				);
				var mensaje = clienteHTTP.PutAsync($"RegistroProyecto/{proyecto.IdProyecto}", contenido).Result;
				if (!mensaje.IsSuccessStatusCode)
				{

					string detalle = mensaje.Content.ReadAsStringAsync().Result;

					string mensajeLimpio = detalle.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0];

					throw new Exception(mensajeLimpio);
				}
				var data = mensaje.Content.ReadAsStringAsync().Result;
				proyecto = JsonConvert.DeserializeObject<RegistroProyecto>(data);
			}
			return proyecto;
		}

		private void eliminarProyecto(int id)
		{
			using (var clienteHTTP = new HttpClient())
			{
				clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);
				var mensaje = clienteHTTP.DeleteAsync($"RegistroProyecto/{id}").Result;
				if (!mensaje.IsSuccessStatusCode)
				{

					string detalle = mensaje.Content.ReadAsStringAsync().Result;

					string mensajeLimpio = detalle.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0];

					throw new Exception(mensajeLimpio);
				}
			}
		}

        #endregion

        public IActionResult Index(int page = 1, int numreg = 15, string cliente = "", string evento = "")
        {
            var proyectos = obtenerProyectos();

            // FILTRAR POR CLIENTE
            if (!string.IsNullOrEmpty(cliente))
                proyectos = proyectos.Where(p => p.NombreCliente == cliente).ToList();

            // FILTRAR POR EVENTO
            if (!string.IsNullOrEmpty(evento))
                proyectos = proyectos.Where(p => p.NombreEvento == evento).ToList();

            // PAGINACIÓN
            int totalRegistros = proyectos.Count();
            int totalPaginas = (int)Math.Ceiling((double)totalRegistros / numreg);
            int omitir = numreg * (page - 1);

            ViewBag.totalPaginas = totalPaginas;
            ViewBag.paginaActual = page;
            ViewBag.numreg = numreg;
            ViewBag.clienteSeleccionado = cliente;
            ViewBag.eventoSeleccionado = evento;

            // Dropdowns
            ViewBag.clientes = new SelectList(obtenerClientes(), "NombreCliente", "NombreCliente", cliente);
            ViewBag.eventos = new SelectList(obtenerEventos(), "NombreEvento", "NombreEvento", evento);

            var resultadoPaginado = proyectos.Skip(omitir).Take(numreg).ToList();

            return View(resultadoPaginado);
        }



        public IActionResult Details(int id)
		{
			var proyecto = obtenerPorId(id);
			if (proyecto == null) return NotFound();
			return View(proyecto);
		}

		public IActionResult Create()
		{

			ViewBag.clientes = new SelectList(obtenerClientes(), "IdCliente", "NombreCliente");
			ViewBag.eventos = new SelectList(obtenerEventos(), "IdEvento", "NombreEvento");

			return View(new RegistroProyecto());
		}

		[HttpPost]
		public IActionResult Create(RegistroProyecto proyecto)
		{
			try
			{
			

				registrarProyecto(proyecto);
				TempData["Exito"] = "Proyecto creado correctamente.";
				return RedirectToAction("Index");
			}
			catch (Exception ex)
			{
				TempData["Error"] = $"Error al crear el proyecto: {ex.Message}";
				ViewBag.clientes = new SelectList(obtenerClientes(), "IdCliente", "NombreCliente", proyecto.IdCliente);
				ViewBag.eventos = new SelectList(obtenerEventos(), "IdEvento", "NombreEvento", proyecto.IdEvento);
				return View(proyecto);
			}
		}


		public IActionResult Edit(int id)
		{
			var proyecto = obtenerPorId(id);
			ViewBag.clientes = new SelectList(obtenerClientes(), "IdCliente", "NombreCliente", proyecto.IdCliente);
			ViewBag.eventos = new SelectList(obtenerEventos(), "IdEvento", "NombreEvento", proyecto.IdEvento);


			if (proyecto == null) return NotFound();
			return View(proyecto);
		}

		[HttpPost]
		public IActionResult Edit(RegistroProyecto proyecto)
		{
			try
			{
				

				actualizarProyecto(proyecto);
				TempData["Exito"] = "Proyecto actualizado correctamente.";
				return RedirectToAction("Details", new { id = proyecto.IdProyecto });
			}
			catch (Exception ex)
			{
				TempData["Error"] = $"Error al actualizar el proyecto: {ex.Message}";
				ViewBag.clientes = new SelectList(obtenerClientes(), "IdCliente", "NombreCliente", proyecto.IdCliente);
				ViewBag.eventos = new SelectList(obtenerEventos(), "IdEvento", "NombreEvento", proyecto.IdEvento);
				return View(proyecto);
			}
		}


		public IActionResult Delete(int id)
		{
			var proyecto = obtenerPorId(id);
			return View(proyecto);
		}

		[HttpPost]
		public IActionResult ConfirmacionEliminar(int IdProyecto)
		{
			try
			{
				var proyecto = obtenerPorId(IdProyecto);
				if (proyecto == null)
				{
					TempData["Error"] = "No se encontró el proyecto para eliminar.";
					return RedirectToAction("Index");
				}

				eliminarProyecto(IdProyecto);
				TempData["Exito"] = "Proyecto eliminado correctamente.";
				return RedirectToAction("Index");
			}
			catch (Exception ex)
			{
				TempData["Error"] = $"Error al eliminar el proyecto: {ex.Message}";
				return RedirectToAction("Index");
			}
		}
	}
}