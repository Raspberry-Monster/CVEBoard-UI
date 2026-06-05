using CommunityToolkit.Mvvm.DependencyInjection;
using CVEBoard_UI.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using Windows.Foundation;

namespace CVEBoard_UI.Pages
{
    public sealed partial class DependencyListPage : Page
    {
        private DependencyListPageViewModel ViewModel => (DependencyListPageViewModel)DataContext;

        public DependencyListPage()
        {
            InitializeComponent();
            DataContext = Ioc.Default.GetRequiredService<DependencyListPageViewModel>();
        }

        private async void DependencyListPage_Loaded(object sender, RoutedEventArgs e)
        {
            await ViewModel.RefreshAsync();
        }

        private async void NewDependencyButton_Click(object sender, RoutedEventArgs e)
        {
            var newDependencyPage = new NewDependencyPage();
            ContentDialog dialog = new()
            {
                XamlRoot = XamlRoot,
                Title = "添加依赖",
                Style = Application.Current.Resources["DefaultContentDialogStyle"] as Style,
                Content = newDependencyPage
            };
            newDependencyPage.SetParentDialog(dialog);
            await dialog.ShowAsync();
            if (newDependencyPage.IsCreated)
            {
                await ViewModel.RefreshAsync();
            }
        }
    }
}
