using Microsoft.Extensions.DependencyInjection;
using RetailPro.WPF.ViewModels;
using System;
using System.Windows;

namespace RetailPro.WPF
{
    public partial class App : Application
    {
        private ServiceProvider _serviceProvider;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();

            // Register ViewModels
            services.AddTransient<MainViewModel>();

            // Register MainWindow
            services.AddTransient<MainWindow>();

            _serviceProvider = services.BuildServiceProvider();

            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();

            mainWindow.Show();
        }
    }
}