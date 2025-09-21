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
    public class DetalleAlquilerRepositorio : ConexionBD, IDetalleAlquiler
    {
        public DetalleAlquilerRepositorio(IConfiguration configuration) : base(configuration)
        {
        }




        public DetalleAlquiler Registrar(DetalleAlquiler detalle)
        {
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_AgregarDetalleAlquiler", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdAlquiler", detalle.IdAlquiler);
                    cmd.Parameters.AddWithValue("@IdMobiliario", detalle.IdMobiliario);
                    cmd.Parameters.AddWithValue("@Cantidad", detalle.Cantidad);


                    cmd.ExecuteNonQuery();
                }


                using (var cmd2 = new SqlCommand(
                    "SELECT TOP 1 IdDetalle FROM DetalleAlquiler " +
                    "WHERE IdAlquiler = @IdAlquiler AND IdMobiliario = @IdMobiliario " +
                    "ORDER BY IdDetalle DESC", cn))
                {
                    cmd2.Parameters.AddWithValue("@IdAlquiler", detalle.IdAlquiler);
                    cmd2.Parameters.AddWithValue("@IdMobiliario", detalle.IdMobiliario);

                    int nuevoID = Convert.ToInt32(cmd2.ExecuteScalar());
                    return ObtenerPorID(nuevoID);
                }
            }
        }


        // ---------------------- ACTUALIZAR ----------------------
        public DetalleAlquiler Actualizar(DetalleAlquiler detalle)
        {
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_EditarDetalleAlquiler", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdDetalle", detalle.IdDetalle);
                    cmd.Parameters.AddWithValue("@IdMobiliarioNuevo", detalle.IdMobiliario);
                    cmd.Parameters.AddWithValue("@CantidadNueva", detalle.Cantidad);

                    cmd.ExecuteNonQuery();
                }
            }
            return detalle;
        }

        // ---------------------- ELIMINAR ----------------------
        public bool Eliminar(int id)
        {
            bool exito = false;
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_EliminarDetalleAlquiler", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdDetalle", id);

                    exito = cmd.ExecuteNonQuery() > 0;
                }
            }
            return exito;
        }

        // ---------------------- BUSCAR POR ID ----------------------
        public DetalleAlquiler ObtenerPorID(int id)
        {
            DetalleAlquiler detalle = null;
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_BuscarDetalleAlquiler", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdDetalle", id);

                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            detalle = ConvertirReaderEnObjeto(dr);
                        }
                    }
                }
            }
            return detalle;
        }

        #region . MÉTODOS PRIVADOS .
        private DetalleAlquiler ConvertirReaderEnObjeto(SqlDataReader dr)
        {
            return new DetalleAlquiler()
            {
                IdDetalle = ColumnExists(dr, "IdDetalle") ? dr.GetInt32(dr.GetOrdinal("IdDetalle")) : 0,
                IdAlquiler = ColumnExists(dr, "IdAlquiler") ? dr.GetInt32(dr.GetOrdinal("IdAlquiler")) : 0,
                IdMobiliario = ColumnExists(dr, "IdMobiliario") ? dr.GetInt32(dr.GetOrdinal("IdMobiliario")) : 0,
                NombreMobiliario = ColumnExists(dr, "Nombre") ? dr.GetString(dr.GetOrdinal("Nombre")) : string.Empty,
                Cantidad = ColumnExists(dr, "Cantidad") ? dr.GetInt32(dr.GetOrdinal("Cantidad")) : 0,
                PrecioUnitario = ColumnExists(dr, "PrecioUnitario") ? dr.GetDecimal(dr.GetOrdinal("PrecioUnitario")) : 0,
                SubTotal = ColumnExists(dr, "SubTotal") ? dr.GetDecimal(dr.GetOrdinal("SubTotal")) : 0,

                FechaAlquiler = ColumnExists(dr, "FechaAlquiler") ? dr.GetDateTime(dr.GetOrdinal("FechaAlquiler")) : DateTime.MinValue
            };
        }

        private bool ColumnExists(SqlDataReader dr, string columnName)
        {
            for (int i = 0; i < dr.FieldCount; i++)
            {
                if (dr.GetName(i).Equals(columnName, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        public List<DetalleAlquiler> Listado()
        {
            throw new NotImplementedException();
        }

        public List<DetalleAlquiler> ListadoxAlquiler(int id)
        {
            throw new NotImplementedException();
        }


        #endregion
    }
}