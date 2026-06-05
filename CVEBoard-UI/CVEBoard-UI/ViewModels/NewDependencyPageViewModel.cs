using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CVEBoard_UI.Models.DTO;
using CVEBoard_UI.Services.Api;
using Microsoft.UI.Xaml.Controls;
using System.Threading.Tasks;

namespace CVEBoard_UI.ViewModels
{
    public partial class NewDependencyPageViewModel : ObservableObject
    {
        private readonly ApiService _apiService;

        public NewDependencyPageViewModel(ApiService apiService)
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

        public bool IsCreated { get; private set; } = false;
        public ContentDialog? ParentDialog { get; set; }

        [RelayCommand]
        public async Task CreateAsync()
        {
            if (IsBusy)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(Name))
            {
                Message = "依赖名称不能为空";
                ShowMessage = true;
                return;
            }

            IsBusy = true;
            try
            {
                var result = await _apiService.CreateDependencyAsync(new DependencyRequest(Name, Description));
                if (result.IsSuccess)
                {
                    IsCreated = true;
                    ParentDialog?.Hide();
                }
                else
                {
                    Message = result.FailureReason ?? "创建依赖失败";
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
