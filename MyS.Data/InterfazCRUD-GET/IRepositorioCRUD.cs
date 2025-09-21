using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyS.Data.Repositorios
{
    public interface IRepositorioCRUD<T> where T : class
    {

        T Registrar(T registro);

        T Actualizar(T registro);

        bool Eliminar(int id);

        T ObtenerPorID(int id);





    }
}
