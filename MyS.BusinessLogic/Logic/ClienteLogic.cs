using Microsoft.Extensions.Configuration;
using MyS.Data.Contratos;
using MyS.Data.Repositorio;
using MyS.Models;
using System;
using System.Collections.Generic;

namespace MyS.BusinessLogic.Logic
{
    public class ClienteLogic
    {
        private readonly ICliente clienteDB;

        public ClienteLogic(ICliente cliente)
        {
            clienteDB = cliente;
        }

        // -------------------- LISTADO --------------------
        public List<Cliente> Listar()
        {
            return clienteDB.Listado();
        }

        // -------------------- REGISTRAR --------------------
        public Cliente Registrar(Cliente cliente)
        {
            var nuevoCliente = clienteDB.Registrar(cliente);
            return nuevoCliente;
        }

        // -------------------- ACTUALIZAR --------------------
        public Cliente Actualizar(Cliente cliente)
        {
           
            return clienteDB.Actualizar(cliente);
        }

        // -------------------- ELIMINAR --------------------
        public bool Eliminar(int id)
        {
            return clienteDB.Eliminar(id);
        }

        // -------------------- OBTENER POR ID --------------------
        public Cliente ObtenerPorID(int id)
        {
            return clienteDB.ObtenerPorID(id);
        }
    }
}
