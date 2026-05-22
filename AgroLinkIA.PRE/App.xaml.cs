using AgroLinkIA.APL.Configuracion;
using AgroLinkIA.INF.Configuracion;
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

                    servicios.AddSingleton<MainViewModel>();
                    servicios.AddSingleton<MainWindow>();
                })
                .Build();
        }
        protected override async void OnStartup(StartupEventArgs e)
        {
            await _host.StartAsync();

            var ventanaPrincipal = _host.Services.GetRequiredService<MainWindow>();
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
