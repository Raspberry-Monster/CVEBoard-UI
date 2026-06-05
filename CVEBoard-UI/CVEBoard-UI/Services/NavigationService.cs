using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace CVEBoard_UI.Services
{
    public class NavigationService
    {
        private Frame? _frame;
        private readonly NavigationTransitionInfo _defaultTransitionInfo = new SlideNavigationTransitionInfo() { Effect = SlideNavigationTransitionEffect.FromRight };
        public Dictionary<string, Type> NavigationType = new()
        {
            { "HomePage", typeof(Pages.HomePage) },
            { "LoginPage", typeof(Pages.LoginPage) },
            { "UserPage", typeof(Pages.UserPage) },
            { "ProjectListPage", typeof(Pages.ProjectListPage) },
            { "ProjectDetailPage", typeof(Pages.ProjectDetailPage) },
            { "DependencyListPage", typeof(Pages.DependencyListPage) },
            { "VulnerabilityListPage", typeof(Pages.VulnerabilityListPage) },
            { "VulnerabilityDetailPage", typeof(Pages.VulnerabilityDetailPage) }
         };
        public void Initialize(Frame frame)
        {
            _frame = frame;
        }

        public void Navigate(Type pageType, object? parameter = null, bool clearNavigationStack = false)
        {
            if (_frame == null)
                throw new InvalidOperationException("NavigationService is not initialized with a Frame.");
            _frame.Navigate(pageType, parameter, _defaultTransitionInfo);
            if (clearNavigationStack)
            {
                _frame.BackStack.Clear();
            }
        }
        public void Navigate(string pageTypeString, object? parameter = null, bool clearNavigationStack = false)
        {
            if (_frame == null)
                throw new InvalidOperationException("NavigationService is not initialized with a Frame.");
            if (!NavigationType.TryGetValue(pageTypeString, out Type? pageType))
                throw new ArgumentException("Page Not Found.", nameof(pageTypeString));
            _frame.Navigate(pageType, parameter, _defaultTransitionInfo);
            if (clearNavigationStack)
            {
                _frame.BackStack.Clear();
            }
        }
    }
}
