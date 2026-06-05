using CommunityToolkit.Mvvm.DependencyInjection;
using CVEBoard_UI.Services;
using CVEBoard_UI.Services.Api;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CVEBoard_UI
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        private readonly NavigationService _navigationService = Ioc.Default.GetRequiredService<NavigationService>();
        private readonly ApiService _apiService = Ioc.Default.GetRequiredService<ApiService>();
        public MainWindow()
        {
            InitializeComponent();
            ExtendsContentIntoTitleBar = true; // Extend the content into the title bar and hide the default titlebar
            SetTitleBar(TitleBar);
            _navigationService.Initialize(MainFrame);
        }

        private void TitleBar_PaneToggleRequested(TitleBar sender, object args)
        {
            MainNavigationView.IsPaneOpen = !MainNavigationView.IsPaneOpen;
        }

        private void TitleBar_BackRequested(TitleBar sender, object args)
        {
            if (MainFrame.CanGoBack)
                MainFrame.GoBack();
        }

        private void MainNavigationView_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
        {
            if (!_apiService.HasLogined)
            {
                ContentDialog dialog = new ContentDialog
                {
                    // XamlRoot must be set in the case of a ContentDialog running in a Desktop app
                    XamlRoot = MainFrame.XamlRoot,
                    Style = Application.Current.Resources["DefaultContentDialogStyle"] as Style,
                    Title = "未登录账户",
                    Content = "此功能需要登录账户才能使用",
                    CloseButtonText = "关闭",
                    DefaultButton = ContentDialogButton.Close
                };
                _ = dialog.ShowAsync();
                return;
            }
            if (args.InvokedItemContainer.Tag is string tag)
            {
                _navigationService.Navigate(tag);
            }
        }
    }
}
