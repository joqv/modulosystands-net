using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyS.Models
{
    public class DetalleAlquiler
    {
        [Required(ErrorMessage = "El ID del detalle es obligatorio.")]
        [Display(Name = "ID del Detalle")]
        public int IdDetalle { get; set; }

        [Required(ErrorMessage = "La fecha de alquiler es obligatoria.")]
        [Display(Name = "Fecha de Alquiler")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime FechaAlquiler { get; set; }

        [Required(ErrorMessage = "El ID del alquiler es obligatorio.")]
        [Display(Name = "ID del Alquiler")]
        public int IdAlquiler { get; set; }

        [Required(ErrorMessage = "El mobiliario es obligatorio.")]
        [Display(Name = "ID del Mobiliario")]
        public int IdMobiliario { get; set; }

        [Display(Name = "Nombre del Mobiliario")]
        public string NombreMobiliario { get; set; }

        [Required(ErrorMessage = "La cantidad es obligatoria.")]
        [Display(Name = "Cantidad")]
        public int Cantidad { get; set; }

        [Display(Name = "Precio Unitario")]
        public decimal PrecioUnitario { get; set; }

        [Display(Name = "Subtotal")]
        public decimal SubTotal { get; set; }

    }
}
