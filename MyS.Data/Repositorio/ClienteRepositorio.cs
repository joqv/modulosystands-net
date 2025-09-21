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
    public class ClienteRepositorio : ConexionBD, ICliente
    {

        public ClienteRepositorio(IConfiguration configuration) : base(configuration)
        {
        }



        // ---------------------- LISTADO ----------------------
        public List<Cliente> Listado()
        {
            var listado = new List<Cliente>();
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_ListarClientes", cn))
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

        public Cliente Registrar(Cliente cliente)
        {
            int nuevoID = 0;
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_RegistrarCliente", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@NombreCliente", cliente.NombreCliente);
                    cmd.Parameters.AddWithValue("@PaisId", cliente.IdPais);
                    cmd.Parameters.AddWithValue("@Contacto", cliente.Contacto);
                    cmd.Parameters.AddWithValue("@Telefono", cliente.Telefono);
                    cmd.Parameters.AddWithValue("@Correo", cliente.Correo);

                    nuevoID = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            return ObtenerPorID(nuevoID);
        }


        // ---------------------- ACTUALIZAR ----------------------
        public Cliente Actualizar(Cliente cliente)
        {
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_EditarCliente", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdCliente", cliente.IdCliente);
                    cmd.Parameters.AddWithValue("@NombreCliente", cliente.NombreCliente);
                    cmd.Parameters.AddWithValue("@PaisId", cliente.IdPais);
                    cmd.Parameters.AddWithValue("@Contacto", cliente.Contacto);
                    cmd.Parameters.AddWithValue("@Telefono", cliente.Telefono);
                    cmd.Parameters.AddWithValue("@Correo", cliente.Correo);

                    cmd.ExecuteNonQuery();
                }
            }
            return cliente;
        }

        // ---------------------- ELIMINAR ----------------------
        public bool Eliminar(int id)
        {
            var exito = false;
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_EliminarCliente", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdCliente", id);
                    exito = cmd.ExecuteNonQuery() > 0;
                }
            }
            return exito;
        }



        // ------------------- BUSCAR POR ID ----------------------
        public Cliente ObtenerPorID(int id)
        {
            Cliente cliente = null;
            using (var cn = new SqlConnection(cadenaConexion))
            {
                cn.Open();
                using (var cmd = new SqlCommand("sp_BuscarCliente", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdCliente", id);
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr != null && dr.HasRows)
                        {
                            dr.Read();
                            cliente = ConvertirReaderEnObjeto(dr);
                        }
                    }
                }
            }
            return cliente;
        }





        #region . MÉTODOS PRIVADOS .

        // ---------------------- PRIVADO: MAPEAR READER ----------------------
        private Cliente ConvertirReaderEnObjeto(SqlDataReader dr)
        {
            return new Cliente()
            {
                IdCliente = dr.GetInt32(dr.GetOrdinal("IdCliente")),
                NombreCliente = dr.GetString(dr.GetOrdinal("NombreCliente")),
                Contacto = dr.GetString(dr.GetOrdinal("Contacto")),
                Telefono = dr.GetString(dr.GetOrdinal("Telefono")),
                Correo = dr.GetString(dr.GetOrdinal("Correo")),
                NombrePais = ColumnExists(dr, "NombrePais")
                        ? dr.GetString(dr.GetOrdinal("NombrePais"))
                        : (ColumnExists(dr, "NombreDelPais")
                            ? dr.GetString(dr.GetOrdinal("NombreDelPais"))
                            : string.Empty),
                IdPais = ColumnExists(dr, "IdPais") ? dr.GetInt32(dr.GetOrdinal("IdPais")) : 0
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
