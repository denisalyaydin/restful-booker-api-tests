using System.Net;
using NUnit.Framework;
using RestfulBooker.ApiTests.Clients;
using RestfulBooker.ApiTests.Utils;

namespace RestfulBooker.ApiTests.Tests;

[TestFixture]
[Category("Update")]
public class UpdateBookingTests : BaseTest
{
    [Test]
    public void UpdateBooking_WithToken_ReplacesAllFields()
    {
        var id = CreateBooking();
        var updated = TestData.ValidBooking();
        updated.Firstname = "Georgi";
        updated.TotalPrice = 300;
        updated.DepositPaid = false;
        updated.AdditionalNeeds = "Late checkout";

        var response = Api.UpdateBooking(id, updated, Token);
        var stored = Api.GetBooking(id).Data!;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(stored.Firstname, Is.EqualTo("Georgi"));
            Assert.That(stored.Lastname, Is.EqualTo(updated.Lastname));
            Assert.That(stored.TotalPrice, Is.EqualTo(300));
            Assert.That(stored.DepositPaid, Is.False);
            Assert.That(stored.AdditionalNeeds, Is.EqualTo("Late checkout"));
        }
    }

    [Test]
    public void UpdateBooking_WithBasicAuth_ReturnsUpdatedBooking()
    {
        var id = CreateBooking();
        var updated = TestData.ValidBooking();
        updated.Firstname = "Maria";

        var response = Api.UpdateBookingWithBasicAuth(
            id, updated, BookingApiClient.AdminUsername, BookingApiClient.AdminPassword);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data!.Firstname, Is.EqualTo("Maria"));
        }
    }

    [Test]
    public void UpdateBooking_WithoutToken_Returns403AndDoesNotChangeData()
    {
        var original = TestData.ValidBooking();
        var id = CreateBooking(original);
        var updated = TestData.ValidBooking();
        updated.Firstname = "Hacker";

        var response = Api.UpdateBooking(id, updated, token: null);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
            Assert.That(Api.GetBooking(id).Data!.Firstname, Is.EqualTo(original.Firstname));
        }
    }

    [Test]
    public void UpdateBooking_WithInvalidToken_Returns403()
    {
        var id = CreateBooking();

        var response = Api.UpdateBooking(id, TestData.ValidBooking(), token: "invalid-token-123");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
    }

    [Test]
    public void UpdateBooking_WithWrongBasicAuthCredentials_Returns403()
    {
        var id = CreateBooking();

        var response = Api.UpdateBookingWithBasicAuth(id, TestData.ValidBooking(), "wrong", "wrong");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
    }

    [Test]
    public void UpdateBooking_WithMissingFields_Returns400()
    {
        var id = CreateBooking();

        var response = Api.UpdateBooking(id, new { firstname = "OnlyFirstName" }, Token);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [Test]
    public void PartialUpdateBooking_ChangesOnlyTheSentFields()
    {
        var original = TestData.ValidBooking();
        var id = CreateBooking(original);

        var response = Api.PartialUpdateBooking(id, new { totalprice = 999, additionalneeds = "Dinner" }, Token);
        var stored = Api.GetBooking(id).Data!;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(stored.TotalPrice, Is.EqualTo(999));
            Assert.That(stored.AdditionalNeeds, Is.EqualTo("Dinner"));
            // Fields that were not sent must stay the same
            Assert.That(stored.Firstname, Is.EqualTo(original.Firstname));
            Assert.That(stored.Lastname, Is.EqualTo(original.Lastname));
            Assert.That(stored.BookingDates.CheckIn, Is.EqualTo(original.BookingDates.CheckIn));
        }
    }

    [Test]
    public void PartialUpdateBooking_WithoutToken_Returns403()
    {
        var id = CreateBooking();

        var response = Api.PartialUpdateBooking(id, new { totalprice = 1 }, token: null);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
    }
}
