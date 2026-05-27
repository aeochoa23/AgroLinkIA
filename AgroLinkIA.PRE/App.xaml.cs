using AgroLinkIA.APL.Configuracion;
using AgroLinkIA.INF.Configuracion;
using AgroLinkIA.INF.Persistencia;
using AgroLinkIA.INF.Persistencia.Configuraciones;
using AgroLinkIA.PRE.ViewModels;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Configuration;
using System.Data;
using System.Windows;

namespace AgroLinkIA.PRE
{
    public partial class App : Application
    {
        private IHost _host;
        public App()
        {
            _host = Host.CreateDefaultBuilder()
                .ConfigureServices((contexto, servicios) =>
                {
                    var cadenaConexion = contexto.Configuration
                    .GetConnectionString("AgroLinkDB")!;

                    servicios.AgregarInfraestructura(cadenaConexion);
                    servicios.AgregarAplicacion();

                    // ViewModels principales
                    servicios.AddScoped<DashboardViewModel>();
                    servicios.AddScoped<CultivosViewModel>();

                    // ViewModels de los nuevos módulos
                    servicios.AddScoped<ClimaViewModel>();
                    servicios.AddScoped<PreciosViewModel>();
                    servicios.AddScoped<EstadisticasViewModel>();
                    servicios.AddSingleton<ChatbotViewModel>();

                    servicios.AddSingleton<MainViewModel>();
                    servicios.AddSingleton<MainWindow>();

                })
                .Build();
        }
        protected override async void OnStartup(StartupEventArgs e)
        {
            await _host.StartAsync();

            using (var scope = _host.Services.CreateScope())
            {
                var contexto = scope.ServiceProvider
                    .GetRequiredService<AgroLinkDbContext>();
                await DatosIniciales.SembrarAsync(contexto);
            }

            var ventanaPrincipal = _host.Services
                .GetRequiredService<MainWindow>();
            ventanaPrincipal.Show();

            base.OnStartup(e);
        }
        protected override async void OnExit(ExitEventArgs e)
        {
            await _host.StopAsync();
            _host.Dispose();
            base.OnExit(e);
        }
    }
}
