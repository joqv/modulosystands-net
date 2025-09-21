using System.ComponentModel.DataAnnotations;

namespace WebAPI_MyS_Grupo5.DTOs.Alquiler
{
    public class AlquilerRequest
    {
      

        [Required(ErrorMessage = "El id del proyecto es obligatorio.")]
        [Display(Name = "ID del Proyecto")]
        public int IdProyecto { get; set; }

       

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


        [Display(Name = "ID del Mobiliario")]
        public int? IdMobiliario { get; set; }

        [Display(Name = "Cantidad")]
        public int? Cantidad { get; set; }
    }
}
