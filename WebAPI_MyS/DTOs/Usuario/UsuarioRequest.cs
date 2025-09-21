using System.ComponentModel.DataAnnotations;

namespace WebAPI_MyS_Grupo5.DTOs.Usuario
{
    public class UsuarioRequest
    {
        [Required(ErrorMessage = "El email es obligatorio.")]

        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        public string PasswordHash { get; set; }
    }
}
