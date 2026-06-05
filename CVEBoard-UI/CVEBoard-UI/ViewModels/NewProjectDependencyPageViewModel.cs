using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CVEBoard_UI.Models.DTO;
using CVEBoard_UI.Services.Api;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace CVEBoard_UI.ViewModels
{
    public partial class NewProjectDependencyPageViewModel : ObservableObject
    {
        private readonly ApiService _apiService;
        private Guid _projectId;

        public NewProjectDependencyPageViewModel(ApiService apiService)
        {
            _apiService = apiService;
        }

        public ObservableCollection<AvailableDependencyItem> AvailableDependencies { get; } = new();

        [ObservableProperty]
        public partial AvailableDependencyItem? SelectedDependency { get; set; }

        [ObservableProperty]
        public partial string Version { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string Message { get; set; } = string.Empty;

        [ObservableProperty]
        public partial bool ShowMessage { get; set; } = false;

        [ObservableProperty]
        public partial bool IsBusy { get; set; } = false;

        public bool IsCreated { get; private set; } = false;
        public ContentDialog? ParentDialog { get; set; }

        public void Initialize(Guid projectId)
        {
            _projectId = projectId;
        }

        public async Task LoadDependenciesAsync()
        {
            if (IsBusy)
            {
                return;
            }

            IsBusy = true;
            try
            {
                var result = await _apiService.ListDependenciesAsync();
                if (result.IsSuccess && result.Data is not null)
                {
                    AvailableDependencies.Clear();
                    foreach (var dependency in result.Data)
                    {
                        AvailableDependencies.Add(new AvailableDependencyItem(dependency));
                    }

                    SelectedDependency = AvailableDependencies.Count > 0 ? AvailableDependencies[0] : null;
                    HideMessage();
                }
                else
                {
                    ShowError(result.FailureReason ?? "获取可用依赖失败");
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public async Task CreateAsync()
        {
            if (IsBusy)
            {
                return;
            }

            if (SelectedDependency is null)
            {
                ShowError("请选择依赖组件");
                return;
            }

            if (string.IsNullOrWhiteSpace(Version))
            {
                Message = "版本不能为空";
                ShowMessage = true;
                return;
            }

            IsBusy = true;
            try
            {
                var result = await _apiService.AddProjectDependencyAsync(_projectId, new ProjectDependencyRequest(SelectedDependency.Id, Version));
                if (result.IsSuccess)
                {
                    IsCreated = true;
                    ParentDialog?.Hide();
                }
                else
                {
                    ShowError(result.FailureReason ?? "添加项目依赖失败");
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

        private void HideMessage()
        {
            ShowMessage = false;
            Message = string.Empty;
        }
    }

    public class AvailableDependencyItem
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string DisplayName => string.IsNullOrWhiteSpace(Description) ? $"{Name} ({Id})" : $"{Name} ({Id}) - {Description}";

        public AvailableDependencyItem(ComponentResponse response)
        {
            Id = response.Id;
            Name = response.Name ?? string.Empty;
            Description = response.Description ?? string.Empty;
        }
    }
}
