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
    public class CategoriaRepositorio : ConexionBD, ICategoria
    {
        public CategoriaRepositorio(IConfiguration configuration) : base(configuration)
        {
        }

        // ---------------------- LISTADO ----------------------
        public List<Categoria> Listado()
        {
            var listado = new List<Categoria>();
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_ListarCategoria", cn))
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
        public Categoria Registrar(Categoria categoria)
        {
            int nuevoID = 0;
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_RegistrarCategoria", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@NombreCategoria", categoria.NombreCategoria);
                    cmd.Parameters.AddWithValue("@Descripcion", (object?)categoria.Descripcion ?? DBNull.Value);

                    nuevoID = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            return ObtenerPorID(nuevoID);
        }

        // ---------------------- ACTUALIZAR ----------------------
        public Categoria Actualizar(Categoria categoria)
        {
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_EditarCategoria", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdCategoria", categoria.IdCategoria);
                    cmd.Parameters.AddWithValue("@NombreCategoria", categoria.NombreCategoria);
                    cmd.Parameters.AddWithValue("@Descripcion", (object?)categoria.Descripcion ?? DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
            return categoria;
        }

        // ---------------------- ELIMINAR ----------------------
        public bool Eliminar(int id)
        {
            var exito = false;
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_EliminarCategoria", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdCategoria", id);
                    exito = cmd.ExecuteNonQuery() > 0;
                }
            }
            return exito;
        }

        // ---------------------- BUSCAR POR ID ----------------------
        public Categoria ObtenerPorID(int id)
        {
            Categoria categoria = null;
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_BuscarCategoria", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdCategoria", id);
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr != null && dr.HasRows)
                        {
                            dr.Read();
                            categoria = ConvertirReaderEnObjeto(dr);
                        }
                    }
                }
            }
            return categoria;
        }

        #region . MÉTODOS PRIVADOS .

        private Categoria ConvertirReaderEnObjeto(SqlDataReader dr)
        {
            return new Categoria()
            {
                IdCategoria = dr.GetInt32(dr.GetOrdinal("IdCategoria")),
                NombreCategoria = dr.GetString(dr.GetOrdinal("NombreCategoria")),
                Descripcion = ColumnExists(dr, "Descripcion") && !dr.IsDBNull(dr.GetOrdinal("Descripcion"))
                                ? dr.GetString(dr.GetOrdinal("Descripcion"))
                                : string.Empty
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