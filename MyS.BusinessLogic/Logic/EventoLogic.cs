using MyS.Data.Contratos;
using MyS.Models;
using System.Collections.Generic;

namespace MyS.BusinessLogic.Logic
{
    public class EventoLogic
    {
        private readonly IEvento eventoDB;

        public EventoLogic(IEvento evento)
        {
            eventoDB = evento;
        }

        // -------------------- LISTADO --------------------
        public List<Evento> Listar()
        {
            return eventoDB.Listado();
        }

        // -------------------- REGISTRAR --------------------
        public Evento Registrar(Evento evento)
        {
            var nuevoEvento = eventoDB.Registrar(evento);
            return nuevoEvento;
        }

        // -------------------- ACTUALIZAR --------------------
        public Evento Actualizar(Evento evento)
        {
            return eventoDB.Actualizar(evento);
        }

        // -------------------- ELIMINAR --------------------
        public bool Eliminar(int id)
        {
            return eventoDB.Eliminar(id);
        }

        // -------------------- OBTENER POR ID --------------------
        public Evento ObtenerPorID(int id)
        {
            return eventoDB.ObtenerPorID(id);
        }
    }
}
