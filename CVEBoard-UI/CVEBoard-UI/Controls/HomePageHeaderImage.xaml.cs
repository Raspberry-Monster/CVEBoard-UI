using CVEBoard_UI.Models.DTO;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text.Json;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CVEBoard_UI.Controls;

public sealed partial class HomePageHeaderImage : UserControl
{
    public HomePageHeaderImage()
    {
        InitializeComponent();
    }

    private async void UserControl_Loading(FrameworkElement sender, object args)
    {
        using var httpClient = new HttpClient();
        var response = await httpClient.GetStringAsync("https://cn.bing.com/HPImageArchive.aspx?format=js&idx=0&n=1");
        var imageUrl = JsonSerializer.Deserialize<BingImages>(response)?.Images?.FirstOrDefault()?.FullUrl;
        if (imageUrl != null)
        {
            var bitmapImage = new BitmapImage(new Uri(imageUrl));
            HeroImage.Source = bitmapImage;
        }
    }
}
