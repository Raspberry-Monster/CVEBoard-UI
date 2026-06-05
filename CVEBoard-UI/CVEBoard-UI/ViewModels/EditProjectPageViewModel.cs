using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CVEBoard_UI.Models.DTO;
using CVEBoard_UI.Services.Api;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Threading.Tasks;

namespace CVEBoard_UI.ViewModels
{
    public partial class EditProjectPageViewModel : ObservableObject
    {
        private readonly ApiService _apiService;
        private Guid _projectId;

        public EditProjectPageViewModel(ApiService apiService)
        {
            _apiService = apiService;
        }

        [ObservableProperty]
        public partial string Name { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string Description { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string Message { get; set; } = string.Empty;

        [ObservableProperty]
        public partial bool ShowMessage { get; set; } = false;

        [ObservableProperty]
        public partial bool IsBusy { get; set; } = false;

        public bool IsUpdated { get; private set; } = false;
        public ContentDialog? ParentDialog { get; set; }

        public void Initialize(Guid projectId, string name, string description)
        {
            _projectId = projectId;
            Name = name;
            Description = description;
        }

        [RelayCommand]
        public async Task UpdateAsync()
        {
            if (IsBusy)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(Name))
            {
                Message = "项目名称不能为空";
                ShowMessage = true;
                return;
            }

            IsBusy = true;
            try
            {
                var result = await _apiService.UpdateProject(_projectId, new ProjectRequest(Name, Description));
                if (result.IsSuccess)
                {
                    IsUpdated = true;
                    ParentDialog?.Hide();
                }
                else
                {
                    Message = result.FailureReason ?? "更新项目失败";
                    ShowMessage = true;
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
    }
}
