using System.ComponentModel.DataAnnotations;

namespace WebAPI_MyS_Grupo5.DTOs.Categoria
{
    public class CategoriaRequest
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
