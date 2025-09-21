using MyS.Data.Contratos;
using MyS.Models;
using System.Collections.Generic;

namespace MyS.BusinessLogic.Logic
{
    public class RegistroProyectoLogic
    {
        private readonly IRegistroProyecto registroProyectoDB;

        public RegistroProyectoLogic(IRegistroProyecto registroProyecto)
        {
            registroProyectoDB = registroProyecto;
        }

        // -------------------- LISTADO --------------------
        public List<RegistroProyecto> Listar()
        {
            return registroProyectoDB.Listado();
        }

        // -------------------- REGISTRAR --------------------
        public RegistroProyecto Registrar(RegistroProyecto registroProyecto)
        {
            var nuevoRegistro = registroProyectoDB.Registrar(registroProyecto);
            return nuevoRegistro;
        }

        // -------------------- ACTUALIZAR --------------------
        public RegistroProyecto Actualizar(RegistroProyecto registroProyecto)
        {
            return registroProyectoDB.Actualizar(registroProyecto);
        }

        // -------------------- ELIMINAR --------------------
        public bool Eliminar(int id)
        {
            return registroProyectoDB.Eliminar(id);
        }

        // -------------------- OBTENER POR ID --------------------
        public RegistroProyecto ObtenerPorID(int id)
        {
            return registroProyectoDB.ObtenerPorID(id);
        }
    }
}
