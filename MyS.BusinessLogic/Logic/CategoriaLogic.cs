using MyS.Data.Contratos;
using MyS.Models;
using System.Collections.Generic;

namespace MyS.BusinessLogic.Logic
{
    public class CategoriaLogic
    {
        private readonly ICategoria categoriaDB;

        public CategoriaLogic(ICategoria categoria)
        {
            categoriaDB = categoria;
        }

        // -------------------- LISTADO --------------------
        public List<Categoria> Listar()
        {
            return categoriaDB.Listado();
        }

        // -------------------- REGISTRAR --------------------
        public Categoria Registrar(Categoria categoria)
        {
            var nuevaCategoria = categoriaDB.Registrar(categoria);
            return nuevaCategoria;
        }

        // -------------------- ACTUALIZAR --------------------
        public Categoria Actualizar(Categoria categoria)
        {
            return categoriaDB.Actualizar(categoria);
        }

        // -------------------- ELIMINAR --------------------
        public bool Eliminar(int id)
        {
            return categoriaDB.Eliminar(id);
        }

        // -------------------- OBTENER POR ID --------------------
        public Categoria ObtenerPorID(int id)
        {
            return categoriaDB.ObtenerPorID(id);
        }
    }
}
