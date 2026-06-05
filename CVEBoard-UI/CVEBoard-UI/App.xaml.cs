using CommunityToolkit.Mvvm.DependencyInjection;
using CVEBoard_UI.Services;
using CVEBoard_UI.Services.Api;
using CVEBoard_UI.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.UI.Xaml.Shapes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.ApplicationModel;
using Windows.ApplicationModel.Activation;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CVEBoard_UI
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : Application
    {
        private Window? _window;

        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            InitializeComponent();
            InitializeServices();
        }
        public static void InitializeServices()
        {
            var services = new ServiceCollection();
            services.AddSingleton<ApiService>();
            services.AddSingleton<NavigationService>();
            services.AddTransient<LoginPageViewModel>();
            services.AddTransient<UserPageViewModel>();
            services.AddTransient<ProjectListPageViewModel>();
            services.AddTransient<ProjectDetailPageViewModel>();
            services.AddTransient<EditProjectPageViewModel>();
            services.AddTransient<EditProjectDependencyPageViewModel>();
            services.AddTransient<NewProjectDependencyPageViewModel>();
            services.AddTransient<NewProjectPageViewModel>();
            services.AddTransient<VulnerabilityListPageViewModel>();
            services.AddTransient<VulnerabilityDetailPageViewModel>();
            services.AddTransient<EditAffectedVersionPageViewModel>();
            services.AddTransient<DependencyListPageViewModel>();
            services.AddTransient<NewVulnerabilityPageViewModel>();
            services.AddTransient<NewDependencyPageViewModel>();
            var provider = services.BuildServiceProvider();
            Ioc.Default.ConfigureServices(provider);
        }

        /// <summary>
        /// Invoked when the application is launched.
        /// </summary>
        /// <param name="args">Details about the launch request and process.</param>
        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            _window = new MainWindow();
            _window.Activate();
        }
    }
}
