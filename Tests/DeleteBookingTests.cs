using System.Net;
using NUnit.Framework;

namespace RestfulBooker.ApiTests.Tests;

[TestFixture]
[Category("Delete")]
public class DeleteBookingTests : BaseTest
{
    [Test]
    public void DeleteBooking_WithToken_DeletesTheBooking()
    {
        var id = CreateBooking();

        var deleteResponse = Api.DeleteBooking(id, Token);
        var getResponse = Api.GetBooking(id);

        using (Assert.EnterMultipleScope())
        {
            // The API documents 201 for a successful delete (200/204 would be standard) – see API-BUG-10.
            Assert.That(deleteResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(getResponse.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }
    }

    [Test]
    public void DeleteBooking_WithoutToken_Returns403AndBookingStillExists()
    {
        var id = CreateBooking();

        var deleteResponse = Api.DeleteBooking(id, token: null);
        var getResponse = Api.GetBooking(id);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(deleteResponse.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
            Assert.That(getResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }
    }

    [Test]
    public void DeleteBooking_WithInvalidToken_Returns403()
    {
        var id = CreateBooking();

        var response = Api.DeleteBooking(id, token: "invalid-token-123");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
    }
}
