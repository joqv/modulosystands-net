using Microsoft.Extensions.DependencyInjection;
using MyS.BusinessLogic.Logic;
using MyS.Data.Contratos;
using MyS.Data.Repositorio;
using MyS.Logic;

namespace MyS.BusinessLogic
{
    public static class DependencyContainer
    {
        public static void AgregarDependencia(this IServiceCollection services)
        {
            // ---------------------- CLIENTE ----------------------
            services.AddScoped<ICliente, ClienteRepositorio>();
            services.AddScoped<ClienteLogic>();
            // ---------------------- EVENTO ----------------------
            services.AddScoped<IEvento, EventoRepositorio>();
            services.AddScoped<EventoLogic>();

            // ---------------------- MOBILIARIO ----------------------
            services.AddScoped<IMobiliario, MobiliarioRepositorio>();
            services.AddScoped<MobiliarioLogic>();

            // ---------------------- ALQUILER ----------------------
            services.AddScoped<IRegistroAlquiler, RegistroAlquilerRepositorio>();
            services.AddScoped<RegistroAlquilerLogic>();

            // ---------------------- DETALLE ALQUILER ----------------------
            services.AddScoped<IDetalleAlquiler, DetalleAlquilerRepositorio>();
            services.AddScoped<DetalleAlquilerLogic>();

            // ---------------------- PROYECTO ----------------------
            services.AddScoped<IRegistroProyecto, RegistroProyectoRepositorio>();
            services.AddScoped<RegistroProyectoLogic>();

            // ---------------------- PAÍS ----------------------
            services.AddScoped<IPais, PaisRepositorio>();
            services.AddScoped<PaisLogic>();

            // ---------------------- CATEGORÍA ----------------------
            services.AddScoped<ICategoria, CategoriaRepositorio>();
            services.AddScoped<CategoriaLogic>();

            // ---------------------- LOGIN ----------------------
            services.AddScoped<IUsuario, LoginRepositorio>();
            services.AddScoped<LoginLogic>();
        }
    }
}
