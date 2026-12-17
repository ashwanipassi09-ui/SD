using Microsoft.Maui.Controls;
using SD.Views;

namespace SD;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnExploreClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new ExplorePage());
    }

    private async void OnVenueClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new ExplorePage());
    }

    private async void OnDecorationClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new ExplorePage());
    }

    private async void OnPhotographyClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new ExplorePage());
    }

    private async void OnCateringClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new ExplorePage());
    }
}