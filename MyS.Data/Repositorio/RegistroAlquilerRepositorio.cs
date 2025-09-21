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
    public class RegistroAlquilerRepositorio : ConexionBD, IRegistroAlquiler
    {
        public RegistroAlquilerRepositorio(IConfiguration configuration) : base(configuration)
        {
        }

        // ---------------------- LISTAR ----------------------
        public List<RegistroAlquiler> Listado()
        {
            var listado = new List<RegistroAlquiler>();
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_ListarRegistroAlquiler", cn))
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
        public RegistroAlquiler Registrar(RegistroAlquiler reg)
        {
            int nuevoID = 0;

            try
            {
                using (var cn = new SqlConnection(cadenaConexion))
                {
                    cn.Open();
                    using (var cmd = new SqlCommand("sp_RegistrarAlquilerConDetalle", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdProyecto", reg.IdProyecto);
                        cmd.Parameters.AddWithValue("@FechaAlquiler", reg.FechaAlquiler);
                        cmd.Parameters.AddWithValue("@FechaDevolucionEstimada", reg.FechaDevolucionEstimada);
                        cmd.Parameters.AddWithValue("@EstadoAlquiler", reg.EstadoAlquiler);
                        cmd.Parameters.AddWithValue("@IdMobiliario", reg.IdMobiliario ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Cantidad", reg.Cantidad ?? (object)DBNull.Value);

                        nuevoID = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }

                // Si todo sale bien, devolvemos el registro
                return ObtenerPorID(nuevoID);
            }
            catch (SqlException)
            {
                
                return null;
            }
        }




        // ---------------------- ACTUALIZAR ----------------------
        public RegistroAlquiler Actualizar(RegistroAlquiler reg)
        {
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_EditarRegistroAlquiler", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdAlquiler", reg.IdAlquiler);
                    cmd.Parameters.AddWithValue("@IdProyecto", reg.IdProyecto);
                    cmd.Parameters.AddWithValue("@FechaAlquiler", reg.FechaAlquiler);
                    cmd.Parameters.AddWithValue("@FechaDevolucionEstimada", reg.FechaDevolucionEstimada);
                    cmd.Parameters.AddWithValue("@EstadoAlquiler", reg.EstadoAlquiler);

                    cmd.ExecuteNonQuery();
                }
            }
            return reg;
        }

        // ---------------------- BUSCAR ----------------------

        public RegistroAlquiler ObtenerPorID(int id)
        {
            RegistroAlquiler reg = null;
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_BuscarAlquiler", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdAlquiler", id);
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            reg = ConvertirReaderEnObjeto(dr);
                        }
                    }
                }
            }
            return reg;
        }

        // ---------------------- LISTAR DETALLE ----------------------
        public List<DetalleAlquiler> findDetalle(int id)
        {
            var listado = new List<DetalleAlquiler>();
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_ListarDetalleAlquilerxID", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdAlquiler", id);
                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            listado.Add(new DetalleAlquiler
                            {
                                IdAlquiler = dr.GetInt32(0),
                                IdDetalle = dr.GetInt32(1),
                                FechaAlquiler = dr.GetDateTime(2),
                                NombreMobiliario = dr.GetString(3),
                                Cantidad = dr.GetInt32(4),
                                PrecioUnitario = dr.GetDecimal(5),
                                SubTotal = dr.GetDecimal(6)
                            });
                        }
                    }
                }
            }
            return listado;
        }




        // ---------------------- ELIMINAR ----------------------
        public bool Eliminar(int id)
        {
            bool exito = false;
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_EliminarAlquiler", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdAlquiler", id);

                    exito = cmd.ExecuteNonQuery() > 0;
                }
            }
            return exito;
        }

        // ---------------------- CONVERTIR READER EN OBJETO ----------------------
        private RegistroAlquiler ConvertirReaderEnObjeto(SqlDataReader dr)
        {
            return new RegistroAlquiler
            {
                IdAlquiler = ColumnExists(dr, "IdAlquiler") && !dr.IsDBNull(dr.GetOrdinal("IdAlquiler"))
                             ? dr.GetInt32(dr.GetOrdinal("IdAlquiler"))
                             : 0,

                IdProyecto = ColumnExists(dr, "IdProyecto") && !dr.IsDBNull(dr.GetOrdinal("IdProyecto"))
                             ? dr.GetInt32(dr.GetOrdinal("IdProyecto"))
                             : 0,

                NombreProyecto = ColumnExists(dr, "NombreProyecto") && !dr.IsDBNull(dr.GetOrdinal("NombreProyecto"))
                                 ? dr.GetString(dr.GetOrdinal("NombreProyecto"))
                                 : null,

                NombreEvento = ColumnExists(dr, "NombreEvento") && !dr.IsDBNull(dr.GetOrdinal("NombreEvento"))
                               ? dr.GetString(dr.GetOrdinal("NombreEvento"))
                               : null,

                FechaAlquiler = ColumnExists(dr, "FechaAlquiler") && !dr.IsDBNull(dr.GetOrdinal("FechaAlquiler"))
                                ? dr.GetDateTime(dr.GetOrdinal("FechaAlquiler"))
                                : DateTime.MinValue,

                FechaDevolucionEstimada = ColumnExists(dr, "FechaDevolucionEstimada") && !dr.IsDBNull(dr.GetOrdinal("FechaDevolucionEstimada"))
                                          ? dr.GetDateTime(dr.GetOrdinal("FechaDevolucionEstimada"))
                                          : DateTime.MinValue,

                EstadoAlquiler = ColumnExists(dr, "EstadoAlquiler") && !dr.IsDBNull(dr.GetOrdinal("EstadoAlquiler"))
                                 ? dr.GetString(dr.GetOrdinal("EstadoAlquiler"))
                                 : null,

                Total = ColumnExists(dr, "Total") && !dr.IsDBNull(dr.GetOrdinal("Total"))
                        ? dr.GetDecimal(dr.GetOrdinal("Total"))
                        : 0m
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


    }
}