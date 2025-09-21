

using Microsoft.Extensions.Configuration;

namespace MyS.Data.Repositorio
{
    public class ConexionBD
    {
        #region . VARIABLES PROTEGIDAS .
        protected readonly IConfiguration _config;
        protected readonly string cadenaConexion = string.Empty;
        #endregion

        public ConexionBD(IConfiguration configuration)
        {
            _config = configuration;
            cadenaConexion = _config["ConnectionStrings:DB"];
        }
    }
}
