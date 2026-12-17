
using Microsoft.Maui.Controls;
using SD.Models;
using SD.Services;

namespace SD.Views;

public partial class MyBookingsPage : ContentPage
{
    private readonly DatabaseService _databaseService;

    public MyBookingsPage()
    {
        InitializeComponent();
        _databaseService = new DatabaseService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadBookingsAsync();
    }

    private async Task LoadBookingsAsync()
    {
        try
        {
            var bookings = await _databaseService.GetBookingsAsync();

            BookingsList.ItemsSource = bookings;
            BookingCount.Text = $"Total Bookings: {bookings.Count}";
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private async void OnCancelBookingClicked(object sender, EventArgs e)
    {
        if (sender is not Button button ||
            button.CommandParameter is not Booking booking)
        {
            return;
        }

        bool confirm = await DisplayAlertAsync(
            "Cancel Booking",
            "Are you sure you want to cancel this booking?",
            "Yes, Cancel",
            "No");

        if (!confirm)
            return;

        try
        {
            await _databaseService.DeleteBookingAsync(booking);

            await LoadBookingsAsync();

            await DisplayAlertAsync(
                "Booking Cancelled",
                "Your booking has been deleted successfully.",
                "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }
}
