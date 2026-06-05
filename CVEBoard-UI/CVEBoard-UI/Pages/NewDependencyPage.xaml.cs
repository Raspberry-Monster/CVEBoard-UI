using CommunityToolkit.Mvvm.DependencyInjection;
using CVEBoard_UI.ViewModels;
using Microsoft.UI.Xaml.Controls;

namespace CVEBoard_UI.Pages
{
    public sealed partial class NewDependencyPage : Page
    {
        private NewDependencyPageViewModel ViewModel => (NewDependencyPageViewModel)DataContext;
        public bool IsCreated => ViewModel.IsCreated;

        public NewDependencyPage()
        {
            InitializeComponent();
            DataContext = Ioc.Default.GetRequiredService<NewDependencyPageViewModel>();
        }

        public void SetParentDialog(ContentDialog dialog)
        {
            ViewModel.ParentDialog = dialog;
        }
    }
}
