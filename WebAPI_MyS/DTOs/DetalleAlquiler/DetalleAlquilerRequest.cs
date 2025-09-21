using System.ComponentModel.DataAnnotations;

namespace WebAPI_MyS_Grupo5.DTOs.DetalleAlquiler
{
    public class DetalleAlquilerRequest
    {




        [Required(ErrorMessage = "El ID del alquiler es obligatorio.")]
        [Display(Name = "ID del Alquiler")]
        public int IdAlquiler { get; set; }

        [Required(ErrorMessage = "El mobiliario es obligatorio.")]
        [Display(Name = "ID del Mobiliario")]
        public int IdMobiliario { get; set; }

       

        [Required(ErrorMessage = "La cantidad es obligatoria.")]
        [Display(Name = "Cantidad")]
        public int Cantidad { get; set; }


    }
}
