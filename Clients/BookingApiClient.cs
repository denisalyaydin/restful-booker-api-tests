using System.Text;
using RestfulBooker.ApiTests.Models;
using RestSharp;

namespace RestfulBooker.ApiTests.Clients;

/// <summary>
/// Wraps all calls to the Restful Booker API, so the tests only describe
/// WHAT is tested and not HOW the HTTP request is built.
/// </summary>
public class BookingApiClient : IDisposable
{
    public const string DefaultBaseUrl = "https://restful-booker.herokuapp.com";
    public const string AdminUsername = "admin";
    public const string AdminPassword = "password123";

    private readonly RestClient _client;

    public BookingApiClient()
    {
        BaseUrl = Environment.GetEnvironmentVariable("BOOKER_BASE_URL") ?? DefaultBaseUrl;
        _client = new RestClient(new RestClientOptions(BaseUrl));
    }

    public string BaseUrl { get; }

    // ---------- Auth ----------

    public RestResponse<AuthResponse> CreateToken(string username, string password) =>
        _client.Execute<AuthResponse>(NewRequest("auth", Method.Post).AddJsonBody(new { username, password }));

    public string GetAdminToken()
    {
        var response = CreateToken(AdminUsername, AdminPassword);
        var token = response.Data?.Token;
        if (string.IsNullOrEmpty(token))
        {
            throw new InvalidOperationException($"Could not get an auth token. Response: {response.Content}");
        }

        return token;
    }

    // ---------- Booking ----------

    public RestResponse Ping() =>
        _client.Execute(NewRequest("ping", Method.Get));

    public RestResponse<CreateBookingResponse> CreateBooking(object booking) =>
        _client.Execute<CreateBookingResponse>(NewRequest("booking", Method.Post).AddJsonBody(booking));

    public RestResponse<Booking> GetBooking(int id) =>
        _client.Execute<Booking>(NewRequest($"booking/{id}", Method.Get));

    public RestResponse<List<BookingIdItem>> GetBookingIds(string? firstname = null, string? lastname = null)
    {
        var request = NewRequest("booking", Method.Get);
        if (firstname is not null)
        {
            request.AddQueryParameter("firstname", firstname);
        }

        if (lastname is not null)
        {
            request.AddQueryParameter("lastname", lastname);
        }

        return _client.Execute<List<BookingIdItem>>(request);
    }

    public RestResponse<Booking> UpdateBooking(int id, object booking, string? token)
    {
        var request = NewRequest($"booking/{id}", Method.Put).AddJsonBody(booking);
        AddTokenCookie(request, token);
        return _client.Execute<Booking>(request);
    }

    public RestResponse<Booking> UpdateBookingWithBasicAuth(int id, object booking, string username, string password)
    {
        var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}"));
        var request = NewRequest($"booking/{id}", Method.Put).AddJsonBody(booking);
        request.AddHeader("Authorization", $"Basic {credentials}");
        return _client.Execute<Booking>(request);
    }

    public RestResponse<Booking> PartialUpdateBooking(int id, object changes, string? token)
    {
        var request = NewRequest($"booking/{id}", Method.Patch).AddJsonBody(changes);
        AddTokenCookie(request, token);
        return _client.Execute<Booking>(request);
    }

    public RestResponse DeleteBooking(int id, string? token)
    {
        var request = NewRequest($"booking/{id}", Method.Delete);
        AddTokenCookie(request, token);
        return _client.Execute(request);
    }

    /// <summary>Sends any JSON body, e.g. invalid or incomplete data for negative tests.</summary>
    public RestResponse SendJson(Method method, string resource, object body) =>
        _client.Execute(NewRequest(resource, method).AddJsonBody(body));

    public void Dispose() => _client.Dispose();

    // ---------- Helpers ----------

    private static RestRequest NewRequest(string resource, Method method)
    {
        var request = new RestRequest(resource, method);
        request.AddHeader("Accept", "application/json");
        return request;
    }

    private void AddTokenCookie(RestRequest request, string? token)
    {
        if (token is not null)
        {
            request.AddCookie("token", token, "/", new Uri(BaseUrl).Host);
        }
    }
}
