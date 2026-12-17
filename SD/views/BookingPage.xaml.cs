using System;
using Microsoft.Maui.Controls;
using SD.Models;
using SD.Services;

namespace SD.Views;

public partial class BookingPage : ContentPage
{
    private readonly DatabaseService _databaseService;
    private readonly string _vendorName;
    private readonly string _category;
    private readonly string _price;

    // 👇 Line 26 wale call se exactly match karta hai
    public BookingPage(string vendorName, string category, string price)
    {
        InitializeComponent();

        _databaseService = new DatabaseService();

        _vendorName = vendorName;
        _category = category;
        _price = price;

        SelectedService.Text = _vendorName;
        VendorCategory.Text = _category;
        VendorPrice.Text = _price;

        WeddingDate.MinimumDate = DateTime.Today;
        WeddingDate.Date = DateTime.Today.AddMonths(3);
    }

    private async void OnSubmitBookingClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(CustomerName.Text) ||
            string.IsNullOrWhiteSpace(PhoneNumber.Text) ||
            string.IsNullOrWhiteSpace(GuestCount.Text))
        {
            await DisplayAlertAsync("Missing Details", "Please fill in all fields.", "OK");
            return;
        }

        if (!int.TryParse(GuestCount.Text, out int guests) || guests <= 0)
        {
            await DisplayAlertAsync("Invalid Guests", "Enter a valid number of guests.", "OK");
            return;
        }

        var booking = new Booking
        {
            CustomerName = CustomerName.Text.Trim(),
            PhoneNumber = PhoneNumber.Text.Trim(),
            WeddingDate = WeddingDate.Date ?? DateTime.Today,
            GuestCount = guests,
            SelectedService = _vendorName
        };

        try
        {
            await _databaseService.SaveBookingAsync(booking);
            await DisplayAlertAsync("Booking Saved", "Your booking has been saved successfully.", "OK");

            CustomerName.Text = "";
            PhoneNumber.Text = "";
            GuestCount.Text = "";
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Database Error", ex.Message, "OK");
        }
    }
}