using AppWeb_MyS_Grupo5.Models; 
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http;
using System.Text;

namespace AppWeb_MyS_Grupo5.Controllers
{
    public class LoginController : Controller
    {
        private readonly IConfiguration configuracion;

        public LoginController(IConfiguration config)
        {
            configuracion = config;
        }
        #region Métodos Privados 



        private void SetExito(string mensaje)
        {
            TempData["Exito"] = mensaje;
        }

        private void SetError(Exception ex)
        {
            TempData["Error"] = "Error no se pudo realizar la acción: " + ex.Message;
        }
        private async Task<Usuario> LoginUsuario(string Email, string PasswordHash)
        {
            var loginRequest = new Usuario
            {
                Email = Email,
                PasswordHash = PasswordHash
            };

            using (var clienteHTTP = new HttpClient())
            {
                clienteHTTP.BaseAddress = new Uri(configuracion["Services:URL"]);

                var contenido = new StringContent(
                    JsonConvert.SerializeObject(loginRequest),
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await clienteHTTP.PostAsync("Login", contenido);

                if (!response.IsSuccessStatusCode)
                {
                    if (response.StatusCode == HttpStatusCode.Unauthorized)
                    {
                        string mensaje = "Usuario Incorrecto";
                    
                        throw new Exception(mensaje);
                    }
                    else
                    {
                        var detalle = await response.Content.ReadAsStringAsync();
                        throw new Exception(detalle);
                    }
                }


                var data = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<Usuario>(data);
            }
        }



        private void GuardarUsuarioEnSesion(Usuario usuario)
        {
            HttpContext.Session.SetString("UsuarioSesion", JsonConvert.SerializeObject(usuario));
        }

        private Usuario ObtenerUsuarioDesdeSesion()
        {
            var usuarioJson = HttpContext.Session.GetString("UsuarioSesion");
            return string.IsNullOrEmpty(usuarioJson) ? null : JsonConvert.DeserializeObject<Usuario>(usuarioJson);
        }


        #endregion




        #region Métodos Públicos 

        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Index(string Email, string PasswordHash)
        {
            try
            {
                var usuario = await LoginUsuario(Email, PasswordHash);

                if (usuario == null)
                {
                    SetError(new Exception("Usuario o contraseña incorrectos"));
                    return RedirectToAction("Index");
                }
                GuardarUsuarioEnSesion(usuario);

                SetExito($"Bienvenido {usuario.NombreCompleto}");
                return RedirectToAction("Bienvenido");
            }
            catch (Exception ex)
            {
                SetError(ex);
                return RedirectToAction("Index");
            }
        }



        public ActionResult Bienvenido()
        {
         
            var usuarioSesion = ObtenerUsuarioDesdeSesion();

            if (usuarioSesion == null)
            {
            
                TempData["Error"] = "Debe iniciar sesión para acceder a esta página.";
                return RedirectToAction("Index");
            }

            return View(usuarioSesion);
        }


        public ActionResult CerrarSesion()
        {
      
            HttpContext.Session.Clear();

            TempData["Exito"] = "Sesión cerrada correctamente.";
            return RedirectToAction("Index");
        }

        #endregion


    }
}
