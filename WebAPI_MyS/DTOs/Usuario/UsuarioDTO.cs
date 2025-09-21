using System.ComponentModel.DataAnnotations;

namespace WebAPI_MyS_Grupo5.DTOs.Usuario
{
    public class UsuarioDTO
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El id es obligatorio.")]

        public string NombreCompleto { get; set; }

        [Required(ErrorMessage = "El email es obligatorio.")]

        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria.")]

        public string PasswordHash { get; set; }

        public DateTime FechaRegistro { get; set; }
    }
}
