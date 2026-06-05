using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using CVEBoard_UI.Services;
using CommunityToolkit.Mvvm.DependencyInjection;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CVEBoard_UI.Pages;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class HomePage : Page
{
    private readonly NavigationService _navigationService = Ioc.Default.GetRequiredService<NavigationService>();
    public HomePage()
    {
        InitializeComponent();
    }

    private void UserButton_Click(object sender, RoutedEventArgs e)
    {
        _navigationService.Navigate(typeof(UserPage));
    }
    private void ProjectManagementButton_Click(object sender, RoutedEventArgs e)
    {
        _navigationService.Navigate(typeof(ProjectListPage));
    }

    private void DependencyManagementButton_Click(object sender, RoutedEventArgs e)
    {
        _navigationService.Navigate(typeof(DependencyListPage));
    }

    private void VulnerabilityManagementButton_Click(object sender, RoutedEventArgs e)
    {
        _navigationService.Navigate(typeof(VulnerabilityListPage));
    }

    private void GCButton_Click(object sender, RoutedEventArgs e)
    {
        GC.Collect();
    }
}
