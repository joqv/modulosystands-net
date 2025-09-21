using MyS.Data.Repositorios;
using MyS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyS.Data.Contratos
{
    public interface IRegistroAlquiler : IRepositorioGet<RegistroAlquiler>, IRepositorioCRUD<RegistroAlquiler>
    {
        List<DetalleAlquiler> findDetalle(int id);


    }
}
