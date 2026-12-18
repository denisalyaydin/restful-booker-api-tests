using System.Net;
using NUnit.Framework;

namespace RestfulBooker.ApiTests.Tests;

[TestFixture]
[Category("Smoke")]
public class HealthCheckTests : BaseTest
{
    [Test]
    public void Ping_ApiIsUp()
    {
        var response = Api.Ping();

        // The API documents 201 Created for /ping
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
    }
}
