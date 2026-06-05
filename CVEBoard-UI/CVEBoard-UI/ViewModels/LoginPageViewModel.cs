using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CVEBoard_UI.Models.DTO;
using CVEBoard_UI.Pages;
using CVEBoard_UI.Services;
using CVEBoard_UI.Services.Api;
using Microsoft.UI.Xaml.Controls;
using System.Threading.Tasks;

namespace CVEBoard_UI.ViewModels
{
    public partial class LoginPageViewModel : ObservableObject
    {
        private readonly ApiService _apiService;
        private readonly NavigationService _navigationService;
        public LoginPageViewModel(ApiService apiService, NavigationService navigationService)
        {
            _apiService = apiService;
            _navigationService = navigationService;
        }
        [ObservableProperty]
        public partial string UserName { get; set; } = string.Empty;
        [ObservableProperty]
        public partial string Password { get; set; } = string.Empty;
        [ObservableProperty]
        public partial string RegisterUserName { get; set; } = string.Empty;
        [ObservableProperty]
        public partial string RegisterNickName { get; set; } = string.Empty;
        [ObservableProperty]
        public partial string RegisterPassword { get; set; } = string.Empty;
        [ObservableProperty]
        public partial string Endpoint { get; set; } = string.Empty;
        [ObservableProperty]
        public partial string Message { get; set; } = string.Empty;
        [ObservableProperty]
        public partial bool ShowMessage { get; set; } = false;
        [ObservableProperty]
        public partial InfoBarSeverity MessageSeverity { get; set; } = InfoBarSeverity.Error;
        public ContentDialog? ParentDialog { get; set; }

        [RelayCommand]
        public async Task LoginAsync()
        {
            if (string.IsNullOrWhiteSpace(Endpoint))
            {
                ShowError("服务器地址不能为空");
                return;
            }
            if (string.IsNullOrWhiteSpace(UserName))
            {
                ShowError("用户名不能为空");
                return;
            }
            if (string.IsNullOrWhiteSpace(Password))
            {
                ShowError("密码不能为空");
                return;
            }
            _apiService.BaseAddress = Endpoint;
            var loginResult = await _apiService.LoginAsync(new(UserName, Password));
            if (loginResult.IsSuccess)
            {
                ParentDialog?.Hide();
                _navigationService.Navigate(typeof(HomePage), clearNavigationStack: true);
            }
            else
            {
                ShowError(loginResult.FailureReason ?? "登录失败");
            }
        }

        [RelayCommand]
        public async Task RegisterAsync()
        {
            if (string.IsNullOrWhiteSpace(Endpoint))
            {
                ShowError("服务器地址不能为空");
                return;
            }
            if (string.IsNullOrWhiteSpace(RegisterUserName))
            {
                ShowError("用户名不能为空");
                return;
            }
            if (string.IsNullOrWhiteSpace(RegisterNickName))
            {
                ShowError("昵称不能为空");
                return;
            }
            if (string.IsNullOrWhiteSpace(RegisterPassword))
            {
                ShowError("密码不能为空");
                return;
            }

            _apiService.BaseAddress = Endpoint;
            var registerResult = await _apiService.RegisterAsync(new UserRegisterRequest(RegisterUserName, RegisterNickName, RegisterPassword));
            if (registerResult.IsSuccess)
            {
                UserName = RegisterUserName;
                Password = RegisterPassword;
                ShowSuccess("注册成功，请使用新账户登录");
            }
            else
            {
                ShowError(registerResult.FailureReason ?? "注册失败");
            }
        }

        [RelayCommand]
        public void Cancel()
        {
            ParentDialog?.Hide();
        }

        private void ShowError(string message)
        {
            Message = message;
            MessageSeverity = InfoBarSeverity.Error;
            ShowMessage = true;
        }

        private void ShowSuccess(string message)
        {
            Message = message;
            MessageSeverity = InfoBarSeverity.Success;
            ShowMessage = true;
        }
    }
}
