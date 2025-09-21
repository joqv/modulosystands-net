using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyS.Models
{
    public class Categoria
    {
        [Required(ErrorMessage = "El id es obligatorio.")]
        [Display(Name = "ID de la Categoría")]
        public int IdCategoria { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [Display(Name = "Nombre de la Categoría")]
        public string NombreCategoria { get; set; }

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }




    }
}
