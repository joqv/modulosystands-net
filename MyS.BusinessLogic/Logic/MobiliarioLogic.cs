using MyS.Data.Contratos;
using MyS.Models;
using System.Collections.Generic;

namespace MyS.BusinessLogic.Logic
{
    public class MobiliarioLogic
    {
        private readonly IMobiliario mobiliarioDB;

        public MobiliarioLogic(IMobiliario mobiliario)
        {
            mobiliarioDB = mobiliario;
        }

        // -------------------- LISTADO --------------------
        public List<Mobiliario> Listar()
        {
            return mobiliarioDB.Listado();
        }

        // -------------------- REGISTRAR --------------------
        public Mobiliario Registrar(Mobiliario mobiliario)
        {
            var nuevoMobiliario = mobiliarioDB.Registrar(mobiliario);
            return nuevoMobiliario;
        }

        // -------------------- ACTUALIZAR --------------------
        public Mobiliario Actualizar(Mobiliario mobiliario)
        {
            return mobiliarioDB.Actualizar(mobiliario);
        }

        // -------------------- ELIMINAR --------------------
        public bool Eliminar(int id)
        {
            return mobiliarioDB.Eliminar(id);
        }

        // -------------------- OBTENER POR ID --------------------
        public Mobiliario ObtenerPorID(int id)
        {
            return mobiliarioDB.ObtenerPorID(id);
        }
    }
}
