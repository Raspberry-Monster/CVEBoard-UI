using CommunityToolkit.Mvvm.DependencyInjection;
using CVEBoard_UI.Services;
using CVEBoard_UI.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using System;
using Windows.Foundation;

namespace CVEBoard_UI.Pages
{
    public sealed partial class ProjectDetailPage : Page
    {
        private readonly NavigationService _navigationService = Ioc.Default.GetRequiredService<NavigationService>();
        private ProjectDetailPageViewModel ViewModel => (ProjectDetailPageViewModel)DataContext;

        public ProjectDetailPage()
        {
            InitializeComponent();
            DataContext = Ioc.Default.GetRequiredService<ProjectDetailPageViewModel>();
        }

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            if (e.Parameter is Guid projectId)
            {
                await ViewModel.LoadAsync(projectId);
            }
        }

        private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            await ViewModel.RefreshAsync();
        }

        private async void EditProjectButton_Click(object sender, RoutedEventArgs e)
        {
            var editProjectPage = new EditProjectPage();
            editProjectPage.Initialize(ViewModel.ProjectId, ViewModel.Name, ViewModel.Description);
            ContentDialog dialog = new()
            {
                XamlRoot = XamlRoot,
                Title = "编辑项目",
                Style = Application.Current.Resources["DefaultContentDialogStyle"] as Style,
                Content = editProjectPage
            };
            editProjectPage.SetParentDialog(dialog);
            await dialog.ShowAsync();
            if (editProjectPage.IsUpdated)
            {
                await ViewModel.RefreshAsync();
            }
        }

        private async void DeleteProjectButton_Click(object sender, RoutedEventArgs e)
        {
            ContentDialog dialog = new()
            {
                XamlRoot = XamlRoot,
                Title = "删除项目",
                Content = "确定要删除当前项目吗？",
                PrimaryButtonText = "删除",
                CloseButtonText = "取消",
                Style = Application.Current.Resources["DefaultContentDialogStyle"] as Style
            };
            var result = await dialog.ShowAsync();
            if (result == ContentDialogResult.Primary && await ViewModel.DeleteProjectAsync())
            {
                _navigationService.Navigate(typeof(ProjectListPage), clearNavigationStack: true);
            }
        }

        private async void AddDependencyButton_Click(object sender, RoutedEventArgs e)
        {
            var newDependencyPage = new NewProjectDependencyPage();
            newDependencyPage.Initialize(ViewModel.ProjectId);
            ContentDialog dialog = new()
            {
                XamlRoot = XamlRoot,
                Title = "添加项目依赖",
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

        private async void RemoveDependencyButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is MenuFlyoutItem { CommandParameter: ProjectDependencyListItem dependency })
            {
                ContentDialog dialog = new()
                {
                    XamlRoot = XamlRoot,
                    Title = "删除项目依赖",
                    Content = $"确定要删除依赖 {dependency.Name} ({dependency.Version}) 吗？",
                    PrimaryButtonText = "删除",
                    CloseButtonText = "取消",
                    Style = Application.Current.Resources["DefaultContentDialogStyle"] as Style
                };
                var result = await dialog.ShowAsync();
                if (result == ContentDialogResult.Primary)
                {
                    await ViewModel.RemoveDependencyAsync(dependency.Id);
                }
            }
        }

        private async void EditDependencyButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is MenuFlyoutItem { CommandParameter: ProjectDependencyListItem dependency })
            {
                var editDependencyPage = new EditProjectDependencyPage();
                editDependencyPage.Initialize(ViewModel.ProjectId, dependency.Id, dependency.Name, dependency.Version);
                ContentDialog dialog = new()
                {
                    XamlRoot = XamlRoot,
                    Title = "修改依赖版本",
                    Content = editDependencyPage,
                    Style = Application.Current.Resources["DefaultContentDialogStyle"] as Style
                };
                editDependencyPage.SetParentDialog(dialog);
                await dialog.ShowAsync();
                if (editDependencyPage.IsUpdated)
                {
                    await ViewModel.RefreshAsync();
                }
            }
        }
    }
}
