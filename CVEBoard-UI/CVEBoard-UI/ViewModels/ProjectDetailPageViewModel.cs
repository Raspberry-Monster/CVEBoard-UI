using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CVEBoard_UI.Models.DTO;
using CVEBoard_UI.Pages;
using CVEBoard_UI.Services;
using CVEBoard_UI.Services.Api;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;

namespace CVEBoard_UI.ViewModels
{
    public partial class ProjectDetailPageViewModel : ObservableObject
    {
        private readonly ApiService _apiService;
        private readonly NavigationService _navigationService;

        public ProjectDetailPageViewModel(ApiService apiService, NavigationService navigationService)
        {
            _apiService = apiService;
            _navigationService = navigationService;
        }

        public Guid ProjectId { get; private set; }
        public ObservableCollection<ProjectDependencyListItem> Dependencies { get; } = new();

        [ObservableProperty]
        public partial string Name { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string Description { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string CreatedAt { get; set; } = string.Empty;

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

        public async Task LoadAsync(Guid projectId)
        {
            ProjectId = projectId;
            await RefreshAsync();
        }

        public async Task RefreshAsync()
        {
            if (IsBusy || ProjectId == Guid.Empty)
            {
                return;
            }

            IsBusy = true;
            try
            {
                var result = await _apiService.GetProjectAsync(ProjectId);
                if (result.IsSuccess && result.Data is not null)
                {
                    await ApplyProjectAsync(result.Data);
                    HideMessage();
                }
                else
                {
                    ShowError(result.FailureReason ?? "获取项目详情失败");
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task RefreshDependenciesAsync()
        {
            if (IsBusy || ProjectId == Guid.Empty)
            {
                return;
            }

            IsBusy = true;
            try
            {
                var result = await _apiService.GetProjectAsync(ProjectId);
                if (result.IsSuccess && result.Data is not null)
                {
                    await ApplyProjectAsync(result.Data);
                    HideMessage();
                }
                else
                {
                    ShowError(result.FailureReason ?? "获取项目详情失败");
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task<bool> DeleteProjectAsync()
        {
            if (IsBusy || ProjectId == Guid.Empty)
            {
                return false;
            }

            IsBusy = true;
            try
            {
                var result = await _apiService.DeleteProjectAsync(ProjectId);
                if (result.IsSuccess)
                {
                    return true;
                }

                ShowError(result.FailureReason ?? "删除项目失败");
                return false;
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task RemoveDependencyAsync(long dependencyId)
        {
            if (IsBusy || ProjectId == Guid.Empty)
            {
                return;
            }

            IsBusy = true;
            try
            {
                var result = await _apiService.RemoveProjectDependencyAsync(ProjectId, dependencyId);
                if (result.IsSuccess)
                {
                    await RefreshAfterMutationAsync();
                }
                else
                {
                    ShowError(result.FailureReason ?? "删除项目依赖失败");
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task RefreshAfterMutationAsync()
        {
            var result = await _apiService.GetProjectAsync(ProjectId);
            if (result.IsSuccess && result.Data is not null)
            {
                await ApplyProjectAsync(result.Data);
                HideMessage();
            }
            else
            {
                ShowError(result.FailureReason ?? "刷新项目详情失败");
            }
        }

        private async Task ApplyProjectAsync(ProjectResponse project)
        {
            Name = project.Name ?? string.Empty;
            Description = project.Description ?? string.Empty;
            CreatedAt = project.CreatedAt == default ? "-" : project.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss");

            Dependencies.Clear();
            if (project.Dependencies is not null)
            {
                foreach (var dependency in project.Dependencies)
                {
                    var item = new ProjectDependencyListItem(dependency, NavigateVulnerabilityCommand);
                    await LoadMatchedVulnerabilitiesAsync(item);
                    Dependencies.Add(item);
                }
            }

            HasNoDependency = Dependencies.Count == 0;
        }

        private async Task LoadMatchedVulnerabilitiesAsync(ProjectDependencyListItem dependency)
        {
            var listResult = await _apiService.ListComponentVulnerabilitiesAsync(dependency.ComponentId);
            if (!listResult.IsSuccess || listResult.Data is null)
            {
                return;
            }

            foreach (var vulnerability in listResult.Data)
            {
                var detailResult = await _apiService.GetVulnerabilityAsync(vulnerability.Id);
                if (detailResult.IsSuccess && detailResult.Data is not null && IsDependencyAffected(dependency.Version, detailResult.Data))
                {
                    dependency.Vulnerabilities.Add(new ProjectDependencyVulnerabilityItem(detailResult.Data));
                }
            }
        }

        private static bool IsDependencyAffected(string version, VulnerabilityResponse vulnerability)
        {
            if (string.IsNullOrWhiteSpace(version) || vulnerability.AffectedVersions is null)
            {
                return false;
            }

            return vulnerability.AffectedVersions.Any(affectedVersion => IsVersionMatched(version, affectedVersion.VersionExpression));
        }

        private static bool IsVersionMatched(string version, string? versionExpression)
        {
            if (string.IsNullOrWhiteSpace(versionExpression))
            {
                return false;
            }

            try
            {
                var range = new SemanticVersioning.Range(versionExpression);
                return range.IsSatisfied(version);
            }
            catch (ArgumentException)
            {
                return false;
            }
        }

        [RelayCommand]
        private void NavigateVulnerability(ProjectDependencyVulnerabilityItem? vulnerability)
        {
            if (vulnerability is not null)
            {
                _navigationService.Navigate(typeof(VulnerabilityDetailPage), vulnerability.Id);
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

    public class ProjectDependencyListItem
    {
        public long Id { get; set; }
        public long ComponentId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
        public ObservableCollection<ProjectDependencyVulnerabilityItem> Vulnerabilities { get; } = new();
        public ICommand NavigateVulnerabilityCommand { get; }
        public bool HasVulnerabilities => Vulnerabilities.Count > 0;
        public string VulnerabilityButtonText => Vulnerabilities.Count.ToString();

        public ProjectDependencyListItem(DependencyResponse response, ICommand navigateVulnerabilityCommand)
        {
            Id = response.Id;
            ComponentId = response.ComponentId;
            Name = response.Name ?? string.Empty;
            Version = response.Version ?? string.Empty;
            NavigateVulnerabilityCommand = navigateVulnerabilityCommand;
        }
    }

    public class ProjectDependencyVulnerabilityItem
    {
        public Guid Id { get; set; }
        public string CveId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Severity { get; set; } = string.Empty;
        public string DisplayName => string.IsNullOrWhiteSpace(Title) ? CveId : $"{CveId} - {Title}";

        public ProjectDependencyVulnerabilityItem(VulnerabilityResponse response)
        {
            Id = response.Id;
            CveId = response.CVEId ?? string.Empty;
            Title = response.Title ?? string.Empty;
            Severity = response.Severity ?? string.Empty;
        }
    }
}
