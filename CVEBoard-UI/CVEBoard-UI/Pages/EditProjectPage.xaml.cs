using CommunityToolkit.Mvvm.DependencyInjection;
using CVEBoard_UI.ViewModels;
using Microsoft.UI.Xaml.Controls;
using System;

namespace CVEBoard_UI.Pages
{
    public sealed partial class EditProjectPage : Page
    {
        private EditProjectPageViewModel ViewModel => (EditProjectPageViewModel)DataContext;
        public bool IsUpdated => ViewModel.IsUpdated;

        public EditProjectPage()
        {
            InitializeComponent();
            DataContext = Ioc.Default.GetRequiredService<EditProjectPageViewModel>();
        }

        public void Initialize(Guid projectId, string name, string description)
        {
            ViewModel.Initialize(projectId, name, description);
        }

        public void SetParentDialog(ContentDialog dialog)
        {
            ViewModel.ParentDialog = dialog;
        }
    }
}
