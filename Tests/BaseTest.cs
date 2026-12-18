using System.Net;
using System.Text.Json;
using NUnit.Framework;
using RestfulBooker.ApiTests.Clients;
using RestfulBooker.ApiTests.Models;
using RestfulBooker.ApiTests.Utils;
using RestSharp;

namespace RestfulBooker.ApiTests.Tests;

/// <summary>
/// Gets an auth token once per test class and deletes every booking
/// the tests created, so the public API is left clean.
/// </summary>
public abstract class BaseTest
{
    private readonly List<int> _createdBookingIds = new();

    protected BookingApiClient Api { get; private set; } = null!;

    protected string Token { get; private set; } = null!;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        Api = new BookingApiClient();
        Token = Api.GetAdminToken();
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        foreach (var id in _createdBookingIds)
        {
            Api.DeleteBooking(id, Token);
        }

        Api.Dispose();
    }

    /// <summary>Creates a booking (valid by default) and returns its id.</summary>
    protected int CreateBooking(Booking? booking = null)
    {
        var response = Api.CreateBooking(booking ?? TestData.ValidBooking());
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);

        var id = response.Data!.BookingId;
        _createdBookingIds.Add(id);
        return id;
    }

    /// <summary>If the API created a booking (even when it should not have), remember it for clean-up.</summary>
    protected void CleanUpIfCreated(RestResponse response)
    {
        if (response.StatusCode != HttpStatusCode.OK || string.IsNullOrEmpty(response.Content))
        {
            return;
        }

        try
        {
            using var json = JsonDocument.Parse(response.Content);
            if (json.RootElement.ValueKind == JsonValueKind.Object &&
                json.RootElement.TryGetProperty("bookingid", out var id))
            {
                _createdBookingIds.Add(id.GetInt32());
            }
        }
        catch (JsonException)
        {
            // Not JSON – nothing was created.
        }
    }
}
