using MyS.Data.Contratos;
using MyS.Models;

namespace MyS.BusinessLogic.Logic
{
    public class LoginLogic
    {
        private readonly IUsuario usuarioDB;

        public LoginLogic(IUsuario usuario)
        {
            usuarioDB = usuario;
        }

        // -------------------- LOGIN --------------------
        public Usuario Login(string email, string password)
        {
            return usuarioDB.Login(email, password);
        }
    }
}
