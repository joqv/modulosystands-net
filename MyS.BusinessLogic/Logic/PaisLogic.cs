using MyS.Data.Contratos;
using MyS.Models;
using System.Collections.Generic;

namespace MyS.BusinessLogic.Logic
{
    public class PaisLogic
    {
        private readonly IPais paisDB;

        public PaisLogic(IPais pais)
        {
            paisDB = pais;
        }

        // -------------------- LISTADO --------------------
        public List<Pais> Listar()
        {
            return paisDB.Listado();
        }

      
    }
}
