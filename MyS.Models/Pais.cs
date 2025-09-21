using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyS.Models
{
    public class Pais
    {
        [Display(Name = "ID del País")]
        public int IdPais { get; set; }

        [Display(Name = "Nombre del País")]
        public string NombrePais { get; set; }



    }
}
