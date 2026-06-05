using CommunityToolkit.Mvvm.DependencyInjection;
using CVEBoard_UI.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace CVEBoard_UI.Pages
{
    public sealed partial class UserPage : Page
    {
        private UserPageViewModel ViewModel => (UserPageViewModel)DataContext;

        public UserPage()
        {
            InitializeComponent();
            DataContext = Ioc.Default.GetRequiredService<UserPageViewModel>();
        }

        private async void UserPage_Loaded(object sender, RoutedEventArgs e)
        {
            await ViewModel.RefreshAsync();
        }

        private async void ChangePasswordButton_Click(object sender, RoutedEventArgs e)
        {
            var oldPassword = OldPasswordBox.Password;
            var newPassword = NewPasswordBox.Password;
            var confirmPassword = ConfirmPasswordBox.Password;

            OldPasswordBox.Password = string.Empty;
            NewPasswordBox.Password = string.Empty;
            ConfirmPasswordBox.Password = string.Empty;

            await ViewModel.ChangePasswordAsync(oldPassword, newPassword, confirmPassword);
        }
    }
}
