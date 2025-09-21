using MyS.Data.Contratos;
using MyS.Models;
using System;
using System.Collections.Generic;

namespace MyS.BusinessLogic.Logic
{
    public class DetalleAlquilerLogic
    {
        private readonly IDetalleAlquiler _repositorio;

        public DetalleAlquilerLogic(IDetalleAlquiler repositorio)
        {
            _repositorio = repositorio;
        }


        // ---------------------- REGISTRAR ----------------------
        public DetalleAlquiler Registrar(DetalleAlquiler detalle)
        {
          

            return _repositorio.Registrar(detalle);
        }

        // ---------------------- ACTUALIZAR ----------------------
        public DetalleAlquiler Actualizar(DetalleAlquiler detalle)
        {

            return _repositorio.Actualizar(detalle);
        }

        // ---------------------- BUSCAR POR ID ----------------------
        public DetalleAlquiler ObtenerPorID(int id)
        {
          

            return _repositorio.ObtenerPorID(id);
        }

        // ---------------------- ELIMINAR ----------------------
        public bool Eliminar(int id)
        {
 

            return _repositorio.Eliminar(id);
        }
    }
}
