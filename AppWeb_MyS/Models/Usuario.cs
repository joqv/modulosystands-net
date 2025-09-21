using System.ComponentModel.DataAnnotations;

namespace AppWeb_MyS_Grupo5.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El id es obligatorio.")]

        public string NombreCompleto { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio.")]

        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria.")]

        public string PasswordHash { get; set; }


        public DateTime FechaRegistro { get; set; }

    }
}
