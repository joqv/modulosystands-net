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
    public class MobiliarioRepositorio : ConexionBD, IMobiliario
    {


        public MobiliarioRepositorio(IConfiguration configuration) : base(configuration)
        {
        }

        // ---------------------- LISTADO ----------------------
        public List<Mobiliario> Listado()
        {
            var listado = new List<Mobiliario>();
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_ListarMobiliario", cn))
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
        public Mobiliario Registrar(Mobiliario mobiliario)
        {
            int nuevoID = 0;
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_RegistrarMobiliario", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Nombre", mobiliario.Nombre);
                    cmd.Parameters.AddWithValue("@CategoriaId", mobiliario.CategoriaId);
                    cmd.Parameters.AddWithValue("@EstadoMobiliario", mobiliario.EstadoMobiliario);
                    cmd.Parameters.AddWithValue("@Material", (object)mobiliario.Material ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@VidaUtil", mobiliario.VidaUtil.HasValue ? (object)mobiliario.VidaUtil.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@FechaAdquisicion", mobiliario.FechaAdquisicion);
                    cmd.Parameters.AddWithValue("@PrecioUnitario", mobiliario.PrecioUnitario);
                    cmd.Parameters.AddWithValue("@Stock", mobiliario.Stock);

                    nuevoID = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            return ObtenerPorID(nuevoID);
        }

        // ---------------------- ACTUALIZAR ----------------------
        public Mobiliario Actualizar(Mobiliario mobiliario)
        {
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_EditarMobiliario", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdMobiliario", mobiliario.IdMobiliario);
                    cmd.Parameters.AddWithValue("@Nombre", mobiliario.Nombre);
                    cmd.Parameters.AddWithValue("@CategoriaId", mobiliario.CategoriaId);
                    cmd.Parameters.AddWithValue("@EstadoMobiliario", mobiliario.EstadoMobiliario);
                    cmd.Parameters.AddWithValue("@Material", (object)mobiliario.Material ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@VidaUtil", mobiliario.VidaUtil.HasValue ? (object)mobiliario.VidaUtil.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@FechaAdquisicion", mobiliario.FechaAdquisicion);
                    cmd.Parameters.AddWithValue("@PrecioUnitario", mobiliario.PrecioUnitario);
                    cmd.Parameters.AddWithValue("@Stock", mobiliario.Stock);

                    cmd.ExecuteNonQuery();
                }
            }
            return mobiliario;
        }

        // ---------------------- ELIMINAR ----------------------
        public bool Eliminar(int id)
        {
            var exito = false;
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_EliminarMobiliario", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdMobiliario", id);
                    exito = cmd.ExecuteNonQuery() > 0;
                }
            }
            return exito;
        }

        // ---------------------- BUSCAR POR ID ----------------------
        public Mobiliario ObtenerPorID(int id)
        {
            Mobiliario mobiliario = null;
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_BuscarMobiliario", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdMobiliario", id);
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr != null && dr.HasRows)
                        {
                            dr.Read();
                            mobiliario = ConvertirReaderEnObjeto(dr);
                        }
                    }
                }
            }
            return mobiliario;
        }

        #region . MÉTODOS PRIVADOS .

        private Mobiliario ConvertirReaderEnObjeto(SqlDataReader dr)
        {
            return new Mobiliario()
            {
                IdMobiliario = dr.GetInt32(dr.GetOrdinal("IdMobiliario")),
                Nombre = dr.GetString(dr.GetOrdinal("Nombre")),
                NombreCategoria = ColumnExists(dr, "NombreCategoria") ? dr.GetString(dr.GetOrdinal("NombreCategoria")) : string.Empty,
                EstadoMobiliario = dr.GetString(dr.GetOrdinal("EstadoMobiliario")),
                Material = dr.IsDBNull(dr.GetOrdinal("Material")) ? null : dr.GetString(dr.GetOrdinal("Material")),
                VidaUtil = dr.IsDBNull(dr.GetOrdinal("VidaUtil")) ? (int?)null : dr.GetInt32(dr.GetOrdinal("VidaUtil")),
                FechaAdquisicion = dr.GetDateTime(dr.GetOrdinal("FechaAdquisicion")),
                PrecioUnitario = ColumnExists(dr, "PrecioUnitario")
                        ? (dr.IsDBNull(dr.GetOrdinal("PrecioUnitario")) ? 0 : dr.GetDecimal(dr.GetOrdinal("PrecioUnitario")))
                        : 0,

                Stock = ColumnExists(dr, "Stock")
                        ? (dr.IsDBNull(dr.GetOrdinal("Stock")) ? 0 : dr.GetInt32(dr.GetOrdinal("Stock")))
                        : 0,

                CategoriaId = ColumnExists(dr, "CategoriaId") ? dr.GetInt32(dr.GetOrdinal("CategoriaId")) : 0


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