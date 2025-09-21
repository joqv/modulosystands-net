
using MyS.Models;
using System.ComponentModel.DataAnnotations;


namespace WebAPI_MyS_Grupo5.DTOs.Cliente
{
    public class ClienteDTO
    {
        public int IdCliente { get; set; }

        [Required(ErrorMessage = "El nombre del cliente es obligatorio.")]
        [Display(Name = "Nombre del Cliente")]
        public string NombreCliente { get; set; }

        [Required(ErrorMessage = "El país es obligatorio.")]
        [Display(Name = "Nombre del País")]
        public string NombrePais { get; set; }

   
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
