using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyS.Models
{
    public class Cliente
    {
        public int IdCliente { get; set; }

        [Required(ErrorMessage = "El nombre del cliente es obligatorio.")]
        [Display(Name = "Nombre del Cliente")]
        public string NombreCliente { get; set; }

        [Required(ErrorMessage = "El país es obligatorio.")]
        [Display(Name = "Nombre del País")]
        public string NombrePais { get; set; }

        [Required(ErrorMessage = "El país es obligatorio.")]
        [Display(Name = "ID del País")]
        public int IdPais { get; set; }

        [Required(ErrorMessage = "El contacto es obligatorio.")]
        [Display(Name = "Contacto")]
        public string Contacto { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [Display(Name = "Teléfono")]
        public string Telefono { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [Display(Name = "Correo Electrónico")]
        [EmailAddress(ErrorMessage = "Ingresa un correo válido.")]
        [RegularExpression(@".+@.+\.com$", ErrorMessage = "El correo debe terminar en .com")]
        public string Correo { get; set; }

    }
}
