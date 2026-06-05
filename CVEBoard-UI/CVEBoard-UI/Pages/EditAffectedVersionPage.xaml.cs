using CommunityToolkit.Mvvm.DependencyInjection;
using CVEBoard_UI.Models.DTO;
using CVEBoard_UI.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;

namespace CVEBoard_UI.Pages
{
    public sealed partial class EditAffectedVersionPage : Page
    {
        private EditAffectedVersionPageViewModel ViewModel => (EditAffectedVersionPageViewModel)DataContext;
        public bool IsUpdated => ViewModel.IsUpdated;

        public EditAffectedVersionPage()
        {
            InitializeComponent();
            DataContext = Ioc.Default.GetRequiredService<EditAffectedVersionPageViewModel>();
        }

        public void Initialize(Guid vulnerabilityId, List<AffectedVersionRequest> affectedVersions, int? replaceIndex, string versionExpression)
        {
            ViewModel.Initialize(vulnerabilityId, affectedVersions, replaceIndex, versionExpression);
        }

        public void SetParentDialog(ContentDialog dialog)
        {
            ViewModel.ParentDialog = dialog;
        }
    }
}
