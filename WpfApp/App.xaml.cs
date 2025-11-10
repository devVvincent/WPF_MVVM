using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Configuration;
using System.Data;
using System.Windows;
using WpfApp3.Data;
using WpfApp3.Services;
using WpfApp3.ViewModels;
using WpfApp3.Views;
using WpfApp3.Views.UCs;
using WpfApp3.ViewsModels.Ucs;

namespace WpfApp3
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static ServiceProvider Services { get; private set; }

        public App()
        {
            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);
            Services = serviceCollection.BuildServiceProvider();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // === DbContext ===
            var dbContext = new AppDataContext();
            dbContext.Database.Migrate();
            services.AddSingleton(dbContext);

            // === Services ===
            services.AddSingleton<NavigationService>();
            services.AddSingleton<PersonService>();
            services.AddSingleton<ProductService>();

            // === ViewModels ===
            services.AddTransient<MainViewModel>();
            services.AddTransient<UcPersonViewModel>();
            services.AddTransient<UcEditPersonViewModel>();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            var mainWindow = new MainWindow
            {
                DataContext = Services.GetRequiredService<MainViewModel>()
            };

            mainWindow.Show();
        }
    }

}
