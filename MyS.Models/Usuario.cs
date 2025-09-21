using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyS.Models
{
    public class Usuario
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
