
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace SD.Views;

public partial class ServiceDetailPage : ContentPage
{
    private readonly string _vendorName;
    private readonly string _category;
    private readonly string _price;

    public ServiceDetailPage(string vendorName, string category, string price)
    {
        InitializeComponent();

        _vendorName = vendorName;
        _category = category;
        _price = price;

        LoadVendorDetails();

        BookButton.Clicked += async (sender, args) =>
        {
            await Navigation.PushAsync(
                new BookingPage(_vendorName, _category, _price));
        };
    }

    private void LoadVendorDetails()
    {
        VendorName.Text = _vendorName;
        VendorCategory.Text = _category;
        VendorPrice.Text = _price;

        string imageName = _category switch
        {
            "Wedding Venues" => "venue.jpg",
            "Decoration" => "decoration.jpg",
            "Photography" => "photography.jpg",
            "Catering" => "catering.jpg",
            _ => "venue.jpg"
        };

        VendorImage.Source = ImageSource.FromFile(imageName);

        VendorDescription.Text = _category switch
        {
            "Wedding Venues" =>
                "Celebrate your special day at a beautiful wedding venue with elegant interiors and memorable arrangements.",

            "Decoration" =>
                "Make your wedding unforgettable with beautiful floral decorations, creative themes and premium stage setups.",

            "Photography" =>
                "Capture every special moment with professional wedding photography and cinematic memories.",

            "Catering" =>
                "Enjoy delicious food and excellent catering arrangements for your wedding guests.",

            _ =>
                "Discover premium wedding services for your special day."
        };

        IncludedServices.Text =
            "✓ Professional service\n" +
            "✓ Custom wedding arrangements\n" +
            "✓ Customer support\n" +
            "✓ Quality assurance";
    }
}
