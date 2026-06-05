using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CVEBoard_UI.Models.DTO;
using CVEBoard_UI.Services.Api;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Threading.Tasks;

namespace CVEBoard_UI.ViewModels
{
    public partial class EditProjectDependencyPageViewModel : ObservableObject
    {
        private readonly ApiService _apiService;
        private Guid _projectId;
        private long _dependencyId;

        public EditProjectDependencyPageViewModel(ApiService apiService)
        {
            _apiService = apiService;
        }

        [ObservableProperty]
        public partial string DependencyName { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string Version { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string Message { get; set; } = string.Empty;

        [ObservableProperty]
        public partial bool ShowMessage { get; set; } = false;

        [ObservableProperty]
        public partial bool IsBusy { get; set; } = false;

        public bool IsUpdated { get; private set; } = false;
        public ContentDialog? ParentDialog { get; set; }

        public void Initialize(Guid projectId, long dependencyId, string dependencyName, string version)
        {
            _projectId = projectId;
            _dependencyId = dependencyId;
            DependencyName = dependencyName;
            Version = version;
        }

        [RelayCommand]
        public async Task UpdateAsync()
        {
            if (IsBusy)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(Version))
            {
                ShowError("版本不能为空");
                return;
            }

            IsBusy = true;
            try
            {
                var result = await _apiService.UpdateProjectDependencyAsync(_projectId, new ProjectDependencyRequest(_dependencyId, Version));
                if (result.IsSuccess)
                {
                    IsUpdated = true;
                    ParentDialog?.Hide();
                }
                else
                {
                    ShowError(result.FailureReason ?? "更新项目依赖失败");
                }
            }
            finally
            {
                IsBusy = false;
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
            ShowMessage = true;
        }
    }
}
