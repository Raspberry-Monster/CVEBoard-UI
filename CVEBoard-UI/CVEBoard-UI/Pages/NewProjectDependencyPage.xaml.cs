using CommunityToolkit.Mvvm.DependencyInjection;
using CVEBoard_UI.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;

namespace CVEBoard_UI.Pages
{
    public sealed partial class NewProjectDependencyPage : Page
    {
        private NewProjectDependencyPageViewModel ViewModel => (NewProjectDependencyPageViewModel)DataContext;
        public bool IsCreated => ViewModel.IsCreated;

        public NewProjectDependencyPage()
        {
            InitializeComponent();
            DataContext = Ioc.Default.GetRequiredService<NewProjectDependencyPageViewModel>();
        }

        public void Initialize(Guid projectId)
        {
            ViewModel.Initialize(projectId);
        }

        private async void NewProjectDependencyPage_Loaded(object sender, RoutedEventArgs e)
        {
            await ViewModel.LoadDependenciesAsync();
        }

        public void SetParentDialog(ContentDialog dialog)
        {
            ViewModel.ParentDialog = dialog;
        }
    }
}
