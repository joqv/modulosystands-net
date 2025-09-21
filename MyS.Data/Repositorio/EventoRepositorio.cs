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
    public class EventoRepositorio : ConexionBD, IEvento
    {
        public EventoRepositorio(IConfiguration configuration) : base(configuration)
        {
        }

        // ---------------------- LISTADO ----------------------
        public List<Evento> Listado()
        {
            var listado = new List<Evento>();
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_ListarEventos", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            listado.Add(MapearReader(dr));
                        }
                    }
                }
            }
            return listado;
        }

        // ---------------------- REGISTRAR ----------------------
        public Evento Registrar(Evento evento)
        {
            int nuevoID = 0;
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_RegistrarEvento", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@NombreEvento", evento.NombreEvento);
                    cmd.Parameters.AddWithValue("@FechaInicio", evento.FechaInicio);
                    cmd.Parameters.AddWithValue("@FechaFin", evento.FechaFin);
                    cmd.Parameters.AddWithValue("@Lugar", string.IsNullOrWhiteSpace(evento.Lugar) ? "En revisión" : evento.Lugar);

                    nuevoID = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            return ObtenerPorID(nuevoID);
        }

        // ---------------------- ACTUALIZAR ----------------------
        public Evento Actualizar(Evento evento)
        {
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_EditarEvento", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdEvento", evento.IdEvento);
                    cmd.Parameters.AddWithValue("@NombreEvento", evento.NombreEvento);
                    cmd.Parameters.AddWithValue("@FechaInicio", evento.FechaInicio);
                    cmd.Parameters.AddWithValue("@FechaFin", evento.FechaFin);
                    cmd.Parameters.AddWithValue("@Lugar", string.IsNullOrWhiteSpace(evento.Lugar) ? "En revisión" : evento.Lugar);

                    cmd.ExecuteNonQuery();
                }
            }
            return evento;
        }

        // ---------------------- ELIMINAR ----------------------
        public bool Eliminar(int id)
        {
            var exito = false;
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_EliminarEvento", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdEvento", id);
                    exito = cmd.ExecuteNonQuery() > 0;
                }
            }
            return exito;
        }

        // ---------------------- OBTENER POR ID ----------------------
        public Evento ObtenerPorID(int id)
        {
            Evento evento = null;
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_BuscarEvento", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdEvento", id);
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr != null && dr.HasRows)
                        {
                            dr.Read();
                            evento = MapearReader(dr);
                        }
                    }
                }
            }
            return evento;
        }

        #region . MÉTODOS PRIVADOS .

        private Evento MapearReader(SqlDataReader dr)
        {
            return new Evento()
            {
                IdEvento = dr.GetInt32(dr.GetOrdinal("IdEvento")),
                NombreEvento = dr.GetString(dr.GetOrdinal("NombreEvento")),
                FechaInicio = dr.GetDateTime(dr.GetOrdinal("FechaInicio")),
                FechaFin = dr.GetDateTime(dr.GetOrdinal("FechaFin")),
                Lugar = ColumnExists(dr, "Lugar") && !dr.IsDBNull(dr.GetOrdinal("Lugar")) ? dr.GetString(dr.GetOrdinal("Lugar")) : "En revisión"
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