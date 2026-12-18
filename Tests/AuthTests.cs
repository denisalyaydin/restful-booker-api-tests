using System.Net;
using NUnit.Framework;
using RestfulBooker.ApiTests.Clients;

namespace RestfulBooker.ApiTests.Tests;

[TestFixture]
[Category("Auth")]
public class AuthTests : BaseTest
{
    [Test]
    public void CreateToken_WithValidCredentials_ReturnsToken()
    {
        var response = Api.CreateToken(BookingApiClient.AdminUsername, BookingApiClient.AdminPassword);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data!.Token, Is.Not.Null.And.Not.Empty);
        }
    }

    [TestCase("admin", "wrong-password")]
    [TestCase("wrong-user", "password123")]
    [TestCase("", "")]
    public void CreateToken_WithInvalidCredentials_ReturnsBadCredentialsAndNoToken(string username, string password)
    {
        var response = Api.CreateToken(username, password);

        // The API answers 200 with a "reason" instead of 401 – reported as API-BUG-08.
        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.Data!.Token, Is.Null);
            Assert.That(response.Data.Reason, Is.EqualTo("Bad credentials"));
        }
    }
}
