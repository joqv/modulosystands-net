using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyS.Models
{
    public class RegistroProyecto
    {
        [Required(ErrorMessage = "El id del proyecto es obligatorio.")]
        [Display(Name = "ID del Proyecto")]
        public int IdProyecto { get; set; }

        [Required(ErrorMessage = "El id del evento es obligatorio.")]
        [Display(Name = "ID del Evento")]
        public int IdEvento { get; set; }

        [Required(ErrorMessage = "El id del cliente es obligatorio.")]
        [Display(Name = "ID del Cliente")]
        public int IdCliente { get; set; }

        [Required(ErrorMessage = "El nombre del proyecto es obligatorio.")]
        [Display(Name = "Nombre del Proyecto")]
        public string NombreProyecto { get; set; }

        [Required(ErrorMessage = "El nombre del evento es obligatorio.")]
        [Display(Name = "Nombre del Evento")]
        public string NombreEvento { get; set; }

        [Required(ErrorMessage = "El lugar es obligatorio.")]
        [Display(Name = "Lugar")]
        public string Lugar { get; set; }

        [Required(ErrorMessage = "El nombre del cliente es obligatorio.")]
        [Display(Name = "Nombre del Cliente")]
        public string NombreCliente { get; set; }

    }
}
