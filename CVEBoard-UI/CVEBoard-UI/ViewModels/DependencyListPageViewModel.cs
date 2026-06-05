using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CVEBoard_UI.Models.DTO;
using CVEBoard_UI.Services.Api;
using Microsoft.UI.Xaml.Controls;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace CVEBoard_UI.ViewModels
{
    public partial class DependencyListPageViewModel : ObservableObject
    {
        private readonly ApiService _apiService;

        public DependencyListPageViewModel(ApiService apiService)
        {
            _apiService = apiService;
        }

        public ObservableCollection<DependencyListItem> Dependencies { get; } = new();

        [ObservableProperty]
        public partial string Message { get; set; } = string.Empty;

        [ObservableProperty]
        public partial bool ShowMessage { get; set; } = false;

        [ObservableProperty]
        public partial bool IsBusy { get; set; } = false;

        [ObservableProperty]
        public partial InfoBarSeverity MessageSeverity { get; set; } = InfoBarSeverity.Informational;

        [ObservableProperty]
        public partial bool HasNoDependency { get; set; } = false;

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
                var result = await _apiService.ListDependenciesAsync();
                if (result.IsSuccess && result.Data is not null)
                {
                    Dependencies.Clear();
                    foreach (var dependency in result.Data)
                    {
                        Dependencies.Add(new DependencyListItem(dependency));
                    }

                    HasNoDependency = Dependencies.Count == 0;
                    HideMessage();
                }
                else
                {
                    ShowError(result.FailureReason ?? "获取依赖列表失败");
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

    public class DependencyListItem
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public DependencyListItem(ComponentResponse response)
        {
            Id = response.Id;
            Name = response.Name ?? string.Empty;
            Description = response.Description ?? string.Empty;
        }
    }
}
