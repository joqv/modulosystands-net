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
    public class RegistroProyectoRepositorio : ConexionBD, IRegistroProyecto
    {


        public RegistroProyectoRepositorio(IConfiguration configuration) : base(configuration)
        {
        }

        // ---------------------- LISTADO ----------------------
        public List<RegistroProyecto> Listado()
        {
            var listado = new List<RegistroProyecto>();
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_ListarRegistroProyecto", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            listado.Add(ConvertirReaderEnObjeto(dr));
                        }
                    }
                }
            }
            return listado;
        }

        // ---------------------- REGISTRAR ----------------------
        public RegistroProyecto Registrar(RegistroProyecto reg)
        {
            int nuevoID = 0;
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_RegistrarRegistroProyecto", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@NombreProyecto", reg.NombreProyecto);
                    cmd.Parameters.AddWithValue("@IdEvento", reg.IdEvento);
                    cmd.Parameters.AddWithValue("@IdCliente", reg.IdCliente);

                    nuevoID = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            return ObtenerPorID(nuevoID);
        }

        // ---------------------- ACTUALIZAR ----------------------
        public RegistroProyecto Actualizar(RegistroProyecto reg)
        {
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_EditarProyecto", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdProyecto", reg.IdProyecto);
                    cmd.Parameters.AddWithValue("@NombreProyecto", reg.NombreProyecto);
                    cmd.Parameters.AddWithValue("@IdEvento", reg.IdEvento);
                    cmd.Parameters.AddWithValue("@IdCliente", reg.IdCliente);

                    cmd.ExecuteNonQuery();
                }
            }
            return reg;
        }

        // ---------------------- ELIMINAR ----------------------
        public bool Eliminar(int id)
        {
            bool exito = false;
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_EliminarProyecto", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdProyecto", id);
                    exito = cmd.ExecuteNonQuery() > 0;
                }
            }
            return exito;
        }

        // ------------------- BUSCAR POR ID ----------------------
        public RegistroProyecto ObtenerPorID(int id)
        {
            RegistroProyecto reg = null;
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_BuscarProyecto", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdProyecto", id);
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr != null && dr.HasRows)
                        {
                            dr.Read();
                            reg = ConvertirReaderEnObjeto(dr);
                        }
                    }
                }
            }
            return reg;
        }

        #region . MÉTODOS PRIVADOS .

        private RegistroProyecto ConvertirReaderEnObjeto(SqlDataReader dr)
        {
            return new RegistroProyecto()
            {
                IdProyecto = ColumnExists(dr, "IdProyecto") ? dr.GetInt32(dr.GetOrdinal("IdProyecto")) : 0,
                NombreProyecto = ColumnExists(dr, "NombreProyecto") && !dr.IsDBNull(dr.GetOrdinal("NombreProyecto"))
                                    ? dr.GetString(dr.GetOrdinal("NombreProyecto"))
                                    : null,
                NombreEvento = ColumnExists(dr, "NombreEvento") && !dr.IsDBNull(dr.GetOrdinal("NombreEvento"))
                                    ? dr.GetString(dr.GetOrdinal("NombreEvento"))
                                    : null,
                Lugar = ColumnExists(dr, "Lugar") && !dr.IsDBNull(dr.GetOrdinal("Lugar"))
                                    ? dr.GetString(dr.GetOrdinal("Lugar"))
                                    : null,
                NombreCliente = ColumnExists(dr, "NombreCliente") && !dr.IsDBNull(dr.GetOrdinal("NombreCliente"))
                                    ? dr.GetString(dr.GetOrdinal("NombreCliente"))
                                    : null,
                IdCliente = ColumnExists(dr, "IdCliente") && !dr.IsDBNull(dr.GetOrdinal("IdCliente"))
                                    ? dr.GetInt32(dr.GetOrdinal("IdCliente"))
                                    : 0,
                IdEvento = ColumnExists(dr, "IdEvento") && !dr.IsDBNull(dr.GetOrdinal("IdEvento"))
                                    ? dr.GetInt32(dr.GetOrdinal("IdEvento"))
                                    : 0
            };
        }

        private bool ColumnExists(SqlDataReader dr, string columnName)
        {
            for (int i = 0; i < dr.FieldCount; i++)
            {
                if (dr.GetName(i).Equals(columnName, StringComparison.InvariantCultureIgnoreCase))
                    return true;
            }
            return false;
        }

        #endregion
    }
}