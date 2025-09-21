using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using MyS.Data.Contratos;
using MyS.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyS.Data.Repositorio
{
    public class PaisRepositorio : ConexionBD, IPais
    {
        public PaisRepositorio(IConfiguration configuration) : base(configuration)
        {
        }

        // ---------------------- LISTADO ----------------------
        public List<Pais> Listado()
        {
            var listado = new List<Pais>();
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_ListarPaises", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            listado.Add(ConvertirReaderEnPais(dr));
                        }
                    }
                }
            }
            return listado;
        }

        private Pais ConvertirReaderEnPais(SqlDataReader dr)
        {
            return new Pais
            {
                IdPais = dr.GetInt32(0),
                NombrePais = dr.GetString(1)
            };
        }
    }
}