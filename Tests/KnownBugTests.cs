using System.Net;
using NUnit.Framework;
using RestfulBooker.ApiTests.Utils;
using RestSharp;

namespace RestfulBooker.ApiTests.Tests;

/// <summary>
/// These tests describe the CORRECT behaviour. They FAIL today because of the bugs
/// listed in docs/bug-reports.md. They run in a separate CI step, so the main suite stays green.
/// When a bug is fixed, its test starts passing.
/// </summary>
[TestFixture]
[Category("KnownBug")]
public class KnownBugTests : BaseTest
{
    private static object BookingWith(
        object? firstname = null, object? lastname = null, object? totalprice = null,
        string checkin = "2027-03-10", string checkout = "2027-03-15")
    {
        return new
        {
            firstname = firstname ?? "Ivan",
            lastname = lastname ?? "Petrov" + Random.Shared.Next(100_000, 999_999),
            totalprice = totalprice ?? 150,
            depositpaid = true,
            bookingdates = new { checkin, checkout },
            additionalneeds = "Breakfast"
        };
    }

    [Test]
    [Description("API-BUG-01")]
    public void CreateBooking_WithoutFirstname_ShouldReturn400()
    {
        var response = Api.SendJson(Method.Post, "booking", new
        {
            lastname = "Petrov",
            totalprice = 150,
            depositpaid = true,
            bookingdates = new { checkin = "2027-03-10", checkout = "2027-03-15" }
        });
        CleanUpIfCreated(response);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest)); // actual: 500
    }

    [Test]
    [Description("API-BUG-02")]
    public void CreateBooking_WithEmptyBody_ShouldReturn400()
    {
        var response = Api.SendJson(Method.Post, "booking", new { });
        CleanUpIfCreated(response);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest)); // actual: 500
    }

    [Test]
    [Description("API-BUG-03")]
    public void CreateBooking_WithNegativePrice_ShouldReturn400()
    {
        var response = Api.SendJson(Method.Post, "booking", BookingWith(totalprice: -100));
        CleanUpIfCreated(response);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest)); // actual: 200
    }

    [Test]
    [Description("API-BUG-04")]
    public void CreateBooking_WithTextPrice_ShouldReturn400()
    {
        var response = Api.SendJson(Method.Post, "booking", BookingWith(totalprice: "abc"));
        CleanUpIfCreated(response);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest)); // actual: 200, price saved as null
    }

    [Test]
    [Description("API-BUG-05")]
    public void CreateBooking_WithCheckoutBeforeCheckin_ShouldReturn400()
    {
        var response = Api.SendJson(Method.Post, "booking", BookingWith(checkin: "2027-03-15", checkout: "2027-03-10"));
        CleanUpIfCreated(response);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest)); // actual: 200
    }

    [Test]
    [Description("API-BUG-06")]
    public void CreateBooking_WithInvalidDate_ShouldReturn400()
    {
        var response = Api.SendJson(Method.Post, "booking", BookingWith(checkin: "2027-13-45"));
        CleanUpIfCreated(response);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest)); // actual: 200, saved as "0NaN-aN-aN"
    }

    [Test]
    [Description("API-BUG-07")]
    public void CreateBooking_WithEmptyNames_ShouldReturn400()
    {
        var response = Api.SendJson(Method.Post, "booking", BookingWith(firstname: "", lastname: ""));
        CleanUpIfCreated(response);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest)); // actual: 200
    }

    [Test]
    [Description("API-BUG-08")]
    public void CreateToken_WithWrongPassword_ShouldReturn401()
    {
        var response = Api.CreateToken("admin", "wrong-password");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized)); // actual: 200
    }

    [Test]
    [Description("API-BUG-09")]
    public void DeleteBooking_ThatWasAlreadyDeleted_ShouldReturn404()
    {
        var id = CreateBooking();
        Api.DeleteBooking(id, Token);

        var response = Api.DeleteBooking(id, Token);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound)); // actual: 405
    }

    [Test]
    [Description("API-BUG-09")]
    public void UpdateBooking_ThatDoesNotExist_ShouldReturn404()
    {
        var response = Api.UpdateBooking(999999999, TestData.ValidBooking(), Token);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound)); // actual: 405
    }

    [Test]
    [Description("API-BUG-10")]
    public void DeleteBooking_Successful_ShouldReturn200Or204()
    {
        var id = CreateBooking();

        var response = Api.DeleteBooking(id, Token);

        Assert.That(response.StatusCode, Is.AnyOf(HttpStatusCode.OK, HttpStatusCode.NoContent)); // actual: 201
    }

    [Test]
    [Description("API-BUG-11")]
    public void CreateBooking_Successful_ShouldReturn201()
    {
        var response = Api.CreateBooking(TestData.ValidBooking());
        CleanUpIfCreated(response);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created)); // actual: 200
    }
}
