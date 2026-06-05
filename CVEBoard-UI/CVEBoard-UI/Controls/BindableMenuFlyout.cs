using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Collections;
using System.Reflection;
using System.Windows.Input;

namespace CVEBoard_UI.Controls
{
    public class BindableMenuFlyout : MenuFlyout
    {
        public static readonly DependencyProperty ItemsSourceProperty = DependencyProperty.Register(
            nameof(ItemsSource),
            typeof(IEnumerable),
            typeof(BindableMenuFlyout),
            new PropertyMetadata(null, OnItemsSourceChanged));

        public static readonly DependencyProperty CommandProperty = DependencyProperty.Register(
            nameof(Command),
            typeof(ICommand),
            typeof(BindableMenuFlyout),
            new PropertyMetadata(null, OnItemsSourceChanged));

        public static readonly DependencyProperty TextMemberPathProperty = DependencyProperty.Register(
            nameof(TextMemberPath),
            typeof(string),
            typeof(BindableMenuFlyout),
            new PropertyMetadata(string.Empty, OnItemsSourceChanged));

        public IEnumerable? ItemsSource
        {
            get => (IEnumerable?)GetValue(ItemsSourceProperty);
            set => SetValue(ItemsSourceProperty, value);
        }

        public ICommand? Command
        {
            get => (ICommand?)GetValue(CommandProperty);
            set => SetValue(CommandProperty, value);
        }

        public string TextMemberPath
        {
            get => (string)GetValue(TextMemberPathProperty);
            set => SetValue(TextMemberPathProperty, value);
        }

        private static void OnItemsSourceChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
        {
            if (dependencyObject is BindableMenuFlyout flyout)
            {
                flyout.RebuildItems();
            }
        }

        private void RebuildItems()
        {
            Items.Clear();
            if (ItemsSource is null)
            {
                return;
            }

            foreach (var item in ItemsSource)
            {
                Items.Add(new MenuFlyoutItem
                {
                    Text = GetItemText(item),
                    Command = Command,
                    CommandParameter = item
                });
            }
        }

        private string GetItemText(object item)
        {
            if (string.IsNullOrWhiteSpace(TextMemberPath))
            {
                return item.ToString() ?? string.Empty;
            }

            var property = item.GetType().GetProperty(TextMemberPath, BindingFlags.Public | BindingFlags.Instance);
            return property?.GetValue(item)?.ToString() ?? string.Empty;
        }
    }
}
