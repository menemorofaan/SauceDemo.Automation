using SauceDemo.Automation.Api.Models;

namespace SauceDemo.Automation.Api.Clients.TestData;

public static class BookingDataFactory
{
    public static BookingDto CreateBooking(
        string firstname = "John",
        string lastname = "Doe",
        int price = 150)
    {
        return new BookingDto
        {
            Firstname = firstname,
            Lastname = lastname,
            TotalPrice = price,
            DepositPaid = true,
            BookingDates = new BookingDatesDto
            {
                Checkin = "2026-05-01",
                Checkout = "2026-05-10"
            }
        };
    }
}