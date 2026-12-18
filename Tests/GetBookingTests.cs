using System.Net;
using NUnit.Framework;
using RestfulBooker.ApiTests.Utils;

namespace RestfulBooker.ApiTests.Tests;

[TestFixture]
[Category("Read")]
public class GetBookingTests : BaseTest
{
    [Test]
    public void GetBookingIds_ReturnsNonEmptyList()
    {
        CreateBooking();

        var response = Api.GetBookingIds();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data, Is.Not.Empty);
        }
    }

    [Test]
    public void GetBookingIds_FilteredByName_ReturnsTheMatchingBooking()
    {
        var booking = TestData.ValidBooking();
        var id = CreateBooking(booking);

        var response = Api.GetBookingIds(booking.Firstname, booking.Lastname);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data!.Select(b => b.BookingId), Does.Contain(id));
        }
    }

    [Test]
    public void GetBookingIds_FilteredByUnknownName_ReturnsEmptyList()
    {
        var response = Api.GetBookingIds(lastname: "NoSuchLastName" + Guid.NewGuid().ToString("N"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data, Is.Empty);
        }
    }

    [Test]
    public void GetBooking_ExistingId_ReturnsAllFields()
    {
        var booking = TestData.ValidBooking();
        var id = CreateBooking(booking);

        var response = Api.GetBooking(id);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.ContentType, Does.Contain("application/json"));
            Assert.That(response.Data!.TotalPrice, Is.EqualTo(booking.TotalPrice));
            Assert.That(response.Data.DepositPaid, Is.EqualTo(booking.DepositPaid));
            Assert.That(response.Data.BookingDates.CheckIn, Is.EqualTo(booking.BookingDates.CheckIn));
            Assert.That(response.Data.BookingDates.CheckOut, Is.EqualTo(booking.BookingDates.CheckOut));
        }
    }

    [TestCase(999999999)]
    [TestCase(0)]
    [TestCase(-1)]
    public void GetBooking_NonExistingId_Returns404(int id)
    {
        var response = Api.GetBooking(id);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }
}
