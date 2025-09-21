using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyS.Models
{
    public class Mobiliario
    {
        [Required(ErrorMessage = "El id del mobiliario es obligatorio.")]
        [Display(Name = "ID del Mobiliario")]
        public int IdMobiliario { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
        [Display(Name = "Nombre de la Categoría")]
        public string NombreCategoria { get; set; }

        [Required(ErrorMessage = "La categoría es obligatoria.")]
        [Display(Name = "ID de la Categoría")]
        public int CategoriaId { get; set; }

        [Required(ErrorMessage = "El estado del mobiliario es obligatorio.")]
        [Display(Name = "Estado del Mobiliario")]
        public string EstadoMobiliario { get; set; }

        [Required(ErrorMessage = "El material es obligatorio.")]
        [Display(Name = "Material")]
        public string Material { get; set; }

        [Required(ErrorMessage = "La vida útil es obligatoria.")]
        [Display(Name = "Vida Útil")]
        public int? VidaUtil { get; set; }

        [Required(ErrorMessage = "La fecha de adquisición es obligatoria.")]
        [Display(Name = "Fecha de Adquisición")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime FechaAdquisicion { get; set; }

        [Required(ErrorMessage = "El precio unitario es obligatorio.")]
        [Display(Name = "Precio Unitario")]
        [DataType(DataType.Currency)]
        public decimal PrecioUnitario { get; set; }

        [Required(ErrorMessage = "El stock es obligatorio.")]
        [Display(Name = "Stock")]
        public int Stock { get; set; }


    }
}
