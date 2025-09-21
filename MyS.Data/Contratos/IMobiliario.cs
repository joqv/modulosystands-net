using MyS.Data.Repositorios;
using MyS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyS.Data.Contratos
{
    public interface IMobiliario : IRepositorioGet<Mobiliario>, IRepositorioCRUD<Mobiliario>
    {
    }
}
