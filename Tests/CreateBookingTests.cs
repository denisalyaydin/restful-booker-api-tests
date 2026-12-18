using System.Diagnostics;
using System.Net;
using NUnit.Framework;
using RestfulBooker.ApiTests.Utils;

namespace RestfulBooker.ApiTests.Tests;

[TestFixture]
[Category("Create")]
public class CreateBookingTests : BaseTest
{
    [Test]
    public void CreateBooking_WithValidData_ReturnsIdAndSameData()
    {
        var booking = TestData.ValidBooking();

        var response = Api.CreateBooking(booking);
        CleanUpIfCreated(response);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data!.BookingId, Is.GreaterThan(0));
            Assert.That(response.Data.Booking.Firstname, Is.EqualTo(booking.Firstname));
            Assert.That(response.Data.Booking.Lastname, Is.EqualTo(booking.Lastname));
            Assert.That(response.Data.Booking.TotalPrice, Is.EqualTo(booking.TotalPrice));
            Assert.That(response.Data.Booking.DepositPaid, Is.EqualTo(booking.DepositPaid));
            Assert.That(response.Data.Booking.BookingDates.CheckIn, Is.EqualTo(booking.BookingDates.CheckIn));
            Assert.That(response.Data.Booking.BookingDates.CheckOut, Is.EqualTo(booking.BookingDates.CheckOut));
            Assert.That(response.Data.Booking.AdditionalNeeds, Is.EqualTo(booking.AdditionalNeeds));
        }
    }

    [Test]
    public void CreateBooking_WithoutOptionalAdditionalNeeds_IsCreated()
    {
        var booking = TestData.ValidBooking();

        var response = Api.CreateBooking(new
        {
            firstname = booking.Firstname,
            lastname = booking.Lastname,
            totalprice = booking.TotalPrice,
            depositpaid = booking.DepositPaid,
            bookingdates = new { checkin = booking.BookingDates.CheckIn, checkout = booking.BookingDates.CheckOut }
        });
        CleanUpIfCreated(response);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
    }

    [Test]
    public void CreateBooking_CreatedBookingCanBeReadBack()
    {
        var booking = TestData.ValidBooking();
        var id = CreateBooking(booking);

        var response = Api.GetBooking(id);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data!.Firstname, Is.EqualTo(booking.Firstname));
            Assert.That(response.Data.Lastname, Is.EqualTo(booking.Lastname));
        }
    }

    [Test]
    public void CreateBooking_RespondsWithinThreeSeconds()
    {
        var stopwatch = Stopwatch.StartNew();

        var response = Api.CreateBooking(TestData.ValidBooking());
        stopwatch.Stop();
        CleanUpIfCreated(response);

        Assert.That(stopwatch.ElapsedMilliseconds, Is.LessThan(3000));
    }

    [Test]
    public void CreateBooking_WithMalformedJson_Returns400()
    {
        // A string passed to AddJsonBody is sent as-is: here it is broken JSON (missing closing brace).
        var response = Api.SendJson(RestSharp.Method.Post, "booking", "{\"firstname\": \"Ivan\",");
        CleanUpIfCreated(response);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }
}
