using CommunityToolkit.Mvvm.DependencyInjection;
using CVEBoard_UI.ViewModels;
using Microsoft.UI.Xaml.Controls;
using System;

namespace CVEBoard_UI.Pages
{
    public sealed partial class EditProjectDependencyPage : Page
    {
        private EditProjectDependencyPageViewModel ViewModel => (EditProjectDependencyPageViewModel)DataContext;
        public bool IsUpdated => ViewModel.IsUpdated;

        public EditProjectDependencyPage()
        {
            InitializeComponent();
            DataContext = Ioc.Default.GetRequiredService<EditProjectDependencyPageViewModel>();
        }

        public void Initialize(Guid projectId, long dependencyId, string dependencyName, string version)
        {
            ViewModel.Initialize(projectId, dependencyId, dependencyName, version);
        }

        public void SetParentDialog(ContentDialog dialog)
        {
            ViewModel.ParentDialog = dialog;
        }
    }
}
