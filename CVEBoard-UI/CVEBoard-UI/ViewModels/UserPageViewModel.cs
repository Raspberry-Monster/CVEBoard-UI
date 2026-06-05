using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CVEBoard_UI.Models.DTO;
using CVEBoard_UI.Models.Enums;
using CVEBoard_UI.Services.Api;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Threading.Tasks;

namespace CVEBoard_UI.ViewModels
{
    public partial class UserPageViewModel : ObservableObject
    {
        private readonly ApiService _apiService;

        public UserPageViewModel(ApiService apiService)
        {
            _apiService = apiService;
        }

        [ObservableProperty]
        public partial string UserName { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string NickName { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string Permission { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string RegisterDate { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string LastLoginDate { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string Message { get; set; } = string.Empty;

        [ObservableProperty]
        public partial bool ShowMessage { get; set; } = false;

        [ObservableProperty]
        public partial bool IsBusy { get; set; } = false;

        [ObservableProperty]
        public partial InfoBarSeverity MessageSeverity { get; set; } = InfoBarSeverity.Informational;

        [RelayCommand]
        public async Task RefreshAsync()
        {
            if (IsBusy)
            {
                return;
            }

            IsBusy = true;
            try
            {
                var result = await _apiService.GetCurrentUserAsync();
                if (result.IsSuccess && result.Data is not null)
                {
                    ApplyUser(result.Data);
                    HideMessage();
                }
                else
                {
                    ShowError(result.FailureReason ?? "获取用户信息失败");
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public async Task UpdateProfileAsync()
        {
            if (IsBusy)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(NickName))
            {
                ShowError("昵称不能为空");
                return;
            }

            IsBusy = true;
            try
            {
                var result = await _apiService.UpdateCurrentUserAsync(new UpdateUserInfoRequest(NickName));
                if (result.IsSuccess && result.Data is not null)
                {
                    ApplyUser(result.Data);
                    ShowSuccess("用户信息已更新");
                }
                else
                {
                    ShowError(result.FailureReason ?? "更新用户信息失败");
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task ChangePasswordAsync(string oldPassword, string newPassword, string confirmPassword)
        {
            if (IsBusy)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(oldPassword))
            {
                ShowError("旧密码不能为空");
                return;
            }

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                ShowError("新密码不能为空");
                return;
            }

            if (newPassword != confirmPassword)
            {
                ShowError("两次输入的新密码不一致");
                return;
            }

            IsBusy = true;
            try
            {
                var result = await _apiService.ChangePasswordAsync(new ChangePasswordRequest(oldPassword, newPassword));
                if (result.IsSuccess)
                {
                    ShowSuccess("密码已更新");
                }
                else
                {
                    ShowError(result.FailureReason ?? "修改密码失败");
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void ApplyUser(UserResponse user)
        {
            UserName = user.UserName ?? string.Empty;
            NickName = user.NickName ?? string.Empty;
            Permission = FormatPermission(user.Permission);
            RegisterDate = FormatDate(user.RegisterDate);
            LastLoginDate = FormatDate(user.LastLoginDate ?? DateTime.MinValue);
        }

        private static string FormatPermission(Permissions permission)
        {
            return permission switch
            {
                Permissions.Administrator => "管理员",
                Permissions.User => "用户",
                _ => permission.ToString()
            };
        }

        private static string FormatDate(DateTime value)
        {
            return value == default ? "-" : value.ToString("yyyy-MM-dd HH:mm:ss");
        }

        private void ShowSuccess(string message)
        {
            Message = message;
            MessageSeverity = InfoBarSeverity.Success;
            ShowMessage = true;
        }

        private void ShowError(string message)
        {
            Message = message;
            MessageSeverity = InfoBarSeverity.Error;
            ShowMessage = true;
        }

        private void HideMessage()
        {
            ShowMessage = false;
            Message = string.Empty;
        }
    }
}
