using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyS.Data.Repositorios
{
    public interface IRepositorioGet<T> where T : class
    {
       
        List<T> Listado();

    }
}
