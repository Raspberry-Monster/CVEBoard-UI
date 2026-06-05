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
    public partial class ProjectListPageViewModel : ObservableObject
    {
        private readonly ApiService _apiService;

        public ProjectListPageViewModel(ApiService apiService)
        {
            _apiService = apiService;
        }

        public ObservableCollection<ProjectListItem> Projects { get; } = new();

        [ObservableProperty]
        public partial string Message { get; set; } = string.Empty;

        [ObservableProperty]
        public partial bool ShowMessage { get; set; } = false;

        [ObservableProperty]
        public partial bool IsBusy { get; set; } = false;

        [ObservableProperty]
        public partial InfoBarSeverity MessageSeverity { get; set; } = InfoBarSeverity.Informational;

        [ObservableProperty]
        public partial bool HasNoProject { get; set; } = false;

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
                var result = await _apiService.ListProjectsAsync();
                if (result.IsSuccess && result.Data is not null)
                {
                    Projects.Clear();
                    foreach (var project in result.Data)
                    {
                        Projects.Add(new ProjectListItem(project));
                    }

                    HasNoProject = Projects.Count == 0;
                    HideMessage();
                }
                else
                {
                    ShowError(result.FailureReason ?? "获取项目列表失败");
                }
            }
            finally
            {
                IsBusy = false;
            }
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

    public class ProjectListItem
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string CreatedAt { get; set; } = string.Empty;

        public ProjectListItem(ListProjectResponse response)
        {
            Id = response.Id;
            Name = response.Name ?? string.Empty;
            Description = response.Description ?? string.Empty;
            CreatedAt = response.CreatedAt == default ? "-" : response.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss");
        }
    }
}
