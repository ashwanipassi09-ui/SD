
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SD.Views;

public partial class ServiceListPage : ContentPage
{
    private class Vendor
    {
        public string Name { get; set; } = "";
        public string Location { get; set; } = "";
        public string Category { get; set; } = "";
        public string Price { get; set; } = "";
        public int PriceValue { get; set; }
        public string Rating { get; set; } = "";
        public string Image { get; set; } = "";
    }

    private readonly List<Vendor> _vendors = new()
    {
        new Vendor
        {
            Name = "Royal Wedding Palace",
            Location = "Delhi, India",
            Category = "Wedding Venues",
            Price = "₹50,000",
            PriceValue = 50000,
            Rating = "4.8",
            Image = "venue.jpg"
        },
        new Vendor
        {
            Name = "Elegant Wedding Services",
            Location = "Noida, India",
            Category = "Decoration",
            Price = "₹25,000",
            PriceValue = 25000,
            Rating = "4.6",
            Image = "decoration.jpg"
        },
        new Vendor
        {
            Name = "Dream Wedding Photography",
            Location = "Delhi, India",
            Category = "Photography",
            Price = "₹15,000",
            PriceValue = 15000,
            Rating = "4.7",
            Image = "photography.jpg"
        },
        new Vendor
        {
            Name = "Royal Feast Catering",
            Location = "Noida, India",
            Category = "Catering",
            Price = "₹35,000",
            PriceValue = 35000,
            Rating = "4.5",
            Image = "catering.jpg"
        }
    };

    public ServiceListPage(string category)
    {
        InitializeComponent();

        CategoryTitle.Text = category;

        CategoryFilter.ItemsSource = new List<string>
        {
            "All Categories",
            "Wedding Venues",
            "Decoration",
            "Photography",
            "Catering"
        };

        CategoryFilter.SelectedIndex = 0;

        PriceFilter.ItemsSource = new List<string>
        {
            "Any Price",
            "₹20,000",
            "₹30,000",
            "₹50,000"
        };

        PriceFilter.SelectedIndex = 0;

        ApplyFilters();
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        ApplyFilters();
    }

    private void OnCategoryChanged(object sender, EventArgs e)
    {
        ApplyFilters();
    }

    private void OnPriceChanged(object sender, EventArgs e)
    {
        ApplyFilters();
    }

    private void OnClearFiltersClicked(object sender, EventArgs e)
    {
        SearchEntry.Text = "";
        CategoryFilter.SelectedIndex = 0;
        PriceFilter.SelectedIndex = 0;

        ApplyFilters();
    }

    private void ApplyFilters()
    {
        if (VendorContainer == null)
            return;

        string search = SearchEntry?.Text?.Trim() ?? "";

        string selectedCategory =
            CategoryFilter?.SelectedItem?.ToString() ?? "All Categories";

        string selectedPrice =
            PriceFilter?.SelectedItem?.ToString() ?? "Any Price";

        int maxPrice = selectedPrice switch
        {
            "₹20,000" => 20000,
            "₹30,000" => 30000,
            "₹50,000" => 50000,
            _ => int.MaxValue
        };

        var filteredVendors = _vendors.Where(v =>
            v.Name.Contains(search, StringComparison.OrdinalIgnoreCase) &&
            (selectedCategory == "All Categories" ||
             v.Category == selectedCategory) &&
            v.PriceValue <= maxPrice
        ).ToList();

        VendorContainer.Children.Clear();

        foreach (var vendor in filteredVendors)
        {
            // Vendor image
            var image = new Image
            {
                Source = ImageSource.FromFile(vendor.Image),
                HeightRequest = 190,
                Aspect = Aspect.AspectFill
            };

            // Vendor name
            var name = new Label
            {
                Text = vendor.Name,
                FontSize = 20,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#805333")
            };

            // Location
            var location = new Label
            {
                Text = $"📍 {vendor.Location}",
                FontSize = 14,
                TextColor = Color.FromArgb("#493323")
            };

            // Rating
            var rating = new Label
            {
                Text = $"⭐ {vendor.Rating} / 5",
                FontSize = 14,
                TextColor = Color.FromArgb("#493323")
            };

            // Price
            var price = new Label
            {
                Text = $"Starting from {vendor.Price}",
                FontSize = 15,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#805333")
            };

            // View Details button
            var button = new Button
            {
                Text = "View Details",
                BackgroundColor = Color.FromArgb("#805333"),
                TextColor = Colors.White,
                CornerRadius = 10
            };

            button.Clicked += async (sender, args) =>
            {
                await Navigation.PushAsync(
                    new ServiceDetailPage(
                        vendor.Name,
                        vendor.Category,
                        vendor.Price));
            };

            // Card layout
            var layout = new VerticalStackLayout
            {
                Padding = 15,
                Spacing = 10,
                Children =
                {
                    image,
                    name,
                    location,
                    rating,
                    price,
                    button
                }
            };

            // Card border
            var card = new Border
            {
                BackgroundColor = Colors.White,
                Stroke = Color.FromArgb("#E5D2C0"),
                StrokeShape = new RoundRectangle
                {
                    CornerRadius = 15
                },
                Padding = 5,
                Content = layout
            };

            VendorContainer.Children.Add(card);
        }

        ResultCount.Text = $"Results: {filteredVendors.Count}";
    }
}
