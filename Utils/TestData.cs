using RestfulBooker.ApiTests.Models;

namespace RestfulBooker.ApiTests.Utils;

public static class TestData
{
    /// <summary>A valid booking with a unique last name, so tests do not clash with other users of the public API.</summary>
    public static Booking ValidBooking() => new()
    {
        Firstname = "Ivan",
        Lastname = "Petrov" + Random.Shared.Next(100_000, 999_999),
        TotalPrice = 150,
        DepositPaid = true,
        BookingDates = new BookingDates { CheckIn = "2027-03-10", CheckOut = "2027-03-15" },
        AdditionalNeeds = "Breakfast"
    };
}
