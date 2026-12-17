
using Microsoft.Maui.Controls;

namespace SD.Views;

public partial class ExplorePage : ContentPage
{
    public ExplorePage()
    {
        InitializeComponent();
    }

    private async void OnVenueClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ServiceListPage("Wedding Venues"));
    }

    private async void OnDecorationClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ServiceListPage("Decoration"));
    }

    private async void OnPhotographyClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ServiceListPage("Photography"));
    }

    private async void OnCateringClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ServiceListPage("Catering"));
    }

    private async void OnMyBookingsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new MyBookingsPage());
    }
}
