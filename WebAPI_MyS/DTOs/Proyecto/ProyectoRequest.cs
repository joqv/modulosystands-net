using System.ComponentModel.DataAnnotations;

namespace WebAPI_MyS_Grupo5.DTOs.Proyecto
{
    public class ProyectoRequest

    {


        [Required(ErrorMessage = "El id del evento es obligatorio.")]
        [Display(Name = "ID del Evento")]
        public int IdEvento { get; set; }

        [Required(ErrorMessage = "El id del cliente es obligatorio.")]
        [Display(Name = "ID del Cliente")]
        public int IdCliente { get; set; }

        [Required(ErrorMessage = "El nombre del proyecto es obligatorio.")]
        [Display(Name = "Nombre del Proyecto")]
        public string NombreProyecto { get; set; }

    }
}
