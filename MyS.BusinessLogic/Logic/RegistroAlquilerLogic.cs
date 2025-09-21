using MyS.Data.Contratos;
using MyS.Models;
using System;
using System.Collections.Generic;

namespace MyS.Logic
{
    public class RegistroAlquilerLogic
    {
        private readonly IRegistroAlquiler _repositorio;

        public RegistroAlquilerLogic(IRegistroAlquiler repositorio)
        {
            _repositorio = repositorio;
        }

        // ---------------------- LISTAR ----------------------
        public List<RegistroAlquiler> Listado()
        {
            return _repositorio.Listado();
        }

        // ---------------------- REGISTRAR ----------------------
        public RegistroAlquiler Registrar(RegistroAlquiler reg)
        {
            return _repositorio.Registrar(reg);
        }

        // ---------------------- ACTUALIZAR ----------------------
        public RegistroAlquiler Actualizar(RegistroAlquiler reg)
        {
    

            return _repositorio.Actualizar(reg);
        }

        // ---------------------- BUSCAR ----------------------
        public RegistroAlquiler ObtenerPorID(int id)
        {
         

            return _repositorio.ObtenerPorID(id);
        }

        // ---------------------- LISTAR DETALLE ----------------------
        public List<DetalleAlquiler> findDetalle(int id)
        {
          
            return _repositorio.findDetalle(id);
        }

        // ---------------------- ELIMINAR ----------------------
        public bool Eliminar(int id)
        {
 
            return _repositorio.Eliminar(id);
        }
    }
}
