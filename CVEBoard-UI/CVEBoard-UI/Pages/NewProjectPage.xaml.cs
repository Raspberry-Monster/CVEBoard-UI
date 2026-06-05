using CommunityToolkit.Mvvm.DependencyInjection;
using CVEBoard_UI.ViewModels;
using Microsoft.UI.Xaml.Controls;

namespace CVEBoard_UI.Pages
{
    public sealed partial class NewProjectPage : Page
    {
        private NewProjectPageViewModel ViewModel => (NewProjectPageViewModel)DataContext;
        public bool IsCreated => ViewModel.IsCreated;

        public NewProjectPage()
        {
            InitializeComponent();
            DataContext = Ioc.Default.GetRequiredService<NewProjectPageViewModel>();
        }

        public void SetParentDialog(ContentDialog dialog)
        {
            ViewModel.ParentDialog = dialog;
        }
    }
}
