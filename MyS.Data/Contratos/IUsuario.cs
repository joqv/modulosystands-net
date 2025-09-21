using MyS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MyS.Data.Contratos
{
    public interface IUsuario
    {
        Usuario Login(string email, string password);
    }
}
