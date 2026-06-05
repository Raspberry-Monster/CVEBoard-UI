using CommunityToolkit.Mvvm.DependencyInjection;
using CVEBoard_UI.Services;
using CVEBoard_UI.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using Windows.Foundation;

namespace CVEBoard_UI.Pages
{
    public sealed partial class ProjectListPage : Page
    {
        private readonly NavigationService _navigationService = Ioc.Default.GetRequiredService<NavigationService>();
        private ProjectListPageViewModel ViewModel => (ProjectListPageViewModel)DataContext;

        public ProjectListPage()
        {
            InitializeComponent();
            DataContext = Ioc.Default.GetRequiredService<ProjectListPageViewModel>();
        }

        private async void ProjectListPage_Loaded(object sender, RoutedEventArgs e)
        {
            await ViewModel.RefreshAsync();
        }

        private async void NewProjectButton_Click(object sender, RoutedEventArgs e)
        {
            var newProjectPage = new NewProjectPage();
            ContentDialog dialog = new()
            {
                XamlRoot = XamlRoot,
                Title = "添加项目",
                Style = Application.Current.Resources["DefaultContentDialogStyle"] as Style,
                Content = newProjectPage
            };
            newProjectPage.SetParentDialog(dialog);
            await dialog.ShowAsync();
            if (newProjectPage.IsCreated)
            {
                await ViewModel.RefreshAsync();
            }
        }

        private void ProjectListView_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (e.ClickedItem is ProjectListItem project)
            {
                _navigationService.Navigate(typeof(ProjectDetailPage), project.Id);
            }
        }
    }
}
