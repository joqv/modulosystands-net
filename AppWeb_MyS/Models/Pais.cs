using System.ComponentModel.DataAnnotations;

namespace AppWeb_MyS_Grupo5.Models
{
    public class Pais
    {

        [Display(Name = "ID del País")]
        public int IdPais { get; set; }

        [Display(Name = "Nombre del País")]
        public string NombrePais { get; set; }

    }
}
