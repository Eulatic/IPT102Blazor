using System.Configuration;
using System.Data;
using System.Windows;
using Framework.Data;
using Framework.Repositories;
using Framework.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PalayManagement.ViewModels;
using PalayManagement.Views;
using System;
using System.IO;

namespace PalayManagement
{
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();
            ConfigureServices(services);

            ServiceProvider = services.BuildServiceProvider();

            var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            services.AddSingleton<IConfiguration>(configuration);

            services.AddSingleton<AppDbContext>();
            services.AddSingleton<IPalayRepository, PalayRepository>();
            services.AddSingleton<IPalayService, PalayService>();

            services.AddSingleton<MainViewModel>();
            services.AddSingleton<MainWindow>(sp =>
            {
                var window = new MainWindow
                {
                    DataContext = sp.GetRequiredService<MainViewModel>()
                };
                return window;
            });
        }
    }
}