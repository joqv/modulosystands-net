using System.ComponentModel.DataAnnotations;

namespace WebAPI_MyS_Grupo5.DTOs.Pais
{
    public class PaisRequest
    {
        [Display(Name = "ID del País")]
        public int IdPais { get; set; }

        [Display(Name = "Nombre del País")]
        public string NombrePais { get; set; }
    }
}
