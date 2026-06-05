using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CVEBoard_UI.Models.DTO;
using CVEBoard_UI.Services.Api;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace CVEBoard_UI.ViewModels
{
    public partial class EditAffectedVersionPageViewModel : ObservableObject
    {
        private readonly ApiService _apiService;
        private readonly List<AffectedVersionRequest> _affectedVersions = new();
        private Guid _vulnerabilityId;
        private int? _replaceIndex;

        public EditAffectedVersionPageViewModel(ApiService apiService)
        {
            _apiService = apiService;
        }

        public ObservableCollection<AvailableDependencyItem> AvailableDependencies { get; } = new();

        [ObservableProperty]
        public partial string VersionExpression { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string Message { get; set; } = string.Empty;

        [ObservableProperty]
        public partial bool ShowMessage { get; set; } = false;

        [ObservableProperty]
        public partial bool IsBusy { get; set; } = false;

        public bool IsUpdated { get; private set; } = false;
        public ContentDialog? ParentDialog { get; set; }

        public void Initialize(Guid vulnerabilityId, List<AffectedVersionRequest> affectedVersions, int? replaceIndex, string versionExpression)
        {
            _vulnerabilityId = vulnerabilityId;
            _replaceIndex = replaceIndex;
            VersionExpression = versionExpression;
            _affectedVersions.Clear();
            _affectedVersions.AddRange(affectedVersions);
        }

        [RelayCommand]
        public async Task UpdateAsync()
        {
            if (IsBusy)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(VersionExpression))
            {
                ShowError("影响版本表达式不能为空");
                return;
            }

            var requests = _affectedVersions.ToList();
            var request = new AffectedVersionRequest(VersionExpression);
            if (_replaceIndex is int index)
            {
                if (index < 0 || index >= requests.Count)
                {
                    ShowError("影响版本不存在");
                    return;
                }

                requests[index] = request;
            }
            else
            {
                requests.Add(request);
            }

            IsBusy = true;
            try
            {
                var result = await _apiService.SetAffectedVersionsAsync(_vulnerabilityId, new SetAffectedVersionsRequest(requests));
                if (result.IsSuccess)
                {
                    IsUpdated = true;
                    ParentDialog?.Hide();
                }
                else
                {
                    ShowError(result.FailureReason ?? "保存影响版本失败");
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
}
