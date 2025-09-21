using System.ComponentModel.DataAnnotations;

namespace AppWeb_MyS_Grupo5.Models
{
    public class RegistroAlquiler
    {
        [Required(ErrorMessage = "El id del alquiler es obligatorio.")]
        [Display(Name = "ID del Alquiler")]
        public int IdAlquiler { get; set; }

        [Required(ErrorMessage = "El id del proyecto es obligatorio.")]
        [Display(Name = "ID del Proyecto")]
        public int IdProyecto { get; set; }

        [Required(ErrorMessage = "El nombre del proyecto es obligatorio.")]
        [Display(Name = "Nombre del Proyecto")]
        public string NombreProyecto { get; set; }

        [Required(ErrorMessage = "El nombre del evento es obligatorio.")]
        [Display(Name = "Nombre del Evento")]
        public string NombreEvento { get; set; }

        [Required(ErrorMessage = "La fecha de alquiler es obligatoria.")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Fecha de Alquiler")]
        public DateTime FechaAlquiler { get; set; }

        [Required(ErrorMessage = "La fecha de devolución estimada es obligatoria.")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Fecha de Devolución Estimada")]
        public DateTime FechaDevolucionEstimada { get; set; }

        [Required(ErrorMessage = "El estado del alquiler es obligatorio.")]
        [Display(Name = "Estado del Alquiler")]
        public string EstadoAlquiler { get; set; }

        [Required(ErrorMessage = "El total es obligatorio.")]
        [DataType(DataType.Currency)]
        [Display(Name = "Total")]
        public decimal Total { get; set; }

        [Display(Name = "ID del Mobiliario")]
        public int? IdMobiliario { get; set; }  // nullable int

        [Display(Name = "Cantidad")]
        public int? Cantidad { get; set; }      // nullable int

    }
}
