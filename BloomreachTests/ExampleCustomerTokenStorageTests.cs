using System.Net;
using System.Text;
using ExampleApp;
using Newtonsoft.Json.Linq;

namespace BloomreachTests;

/// <summary>
/// Customer token storage of the example app (advanced auth): the token is requested for the customer that is
/// configured or identified last, never for a previous one.
/// </summary>
public class ExampleCustomerTokenStorageTests
{
    private const string Host = "https://api.example.com";
    private const string ProjectToken = "project-token";
    private const string PublicKey = "public-key";

    private TokenEndpoint _endpoint = null!;
    private CustomerTokenStorage _storage = null!;

    [SetUp]
    public void Setup()
    {
        _endpoint = new TokenEndpoint();
        _storage = new CustomerTokenStorage(_endpoint);
    }

    [TearDown]
    public void TearDown()
    {
        _endpoint.Dispose();
    }

    [Test]
    public void RetrieveJwtToken_RequestsTokenOnceForConfiguredCustomer()
    {
        _storage.Configure(Host, ProjectToken, PublicKey, Registered("alice"));

        Assert.That(_storage.RetrieveJwtToken(), Is.EqualTo("token-for-alice"));
        Assert.That(_storage.RetrieveJwtToken(), Is.EqualTo("token-for-alice"));
        Assert.That(_endpoint.Requests, Has.Count.EqualTo(1));
        var request = _endpoint.Requests[0];
        Assert.That(request.Uri, Is.EqualTo(new Uri($"{Host}/webxp/exampleapp/customertokens")));
        Assert.That((string?)request.Body["project_id"], Is.EqualTo(ProjectToken));
        Assert.That((string?)request.Body["kid"], Is.EqualTo(PublicKey));
        Assert.That((string?)request.Body["sub"]?["registered"], Is.EqualTo("alice"));
    }

    [Test]
    public void Configure_WithAnotherCustomer_RequestsTokenForNewCustomer()
    {
        _storage.Configure(Host, ProjectToken, PublicKey, Registered("alice"));
        _storage.RetrieveJwtToken();

        _storage.Configure(Host, ProjectToken, PublicKey, Registered("bob"));

        Assert.That(_storage.RetrieveJwtToken(), Is.EqualTo("token-for-bob"));
        Assert.That(_endpoint.RequestedCustomers, Is.EqualTo(new[] { "alice", "bob" }));
    }

    [Test]
    public void Configure_WithoutCustomer_ClearsPreviousCustomer()
    {
        _storage.Configure(Host, ProjectToken, PublicKey, Registered("alice"));
        _storage.RetrieveJwtToken();

        _storage.Configure(Host, ProjectToken, PublicKey, customerIds: null);

        Assert.That(_storage.RetrieveJwtToken(), Is.Null);
        Assert.That(_endpoint.RequestedCustomers, Is.EqualTo(new[] { "alice" }));
    }

    [Test]
    public void SetCustomerIds_AfterConfigureWithoutCustomer_RequestsTokenRightAway()
    {
        _storage.Configure(Host, ProjectToken, PublicKey, customerIds: null);
        Assert.That(_storage.RetrieveJwtToken(), Is.Null);

        _storage.SetCustomerIds(Registered("alice"));

        Assert.That(_storage.RetrieveJwtToken(), Is.EqualTo("token-for-alice"));
    }

    [Test]
    public void SetCustomerIds_WithAnotherCustomer_RequestsTokenForNewCustomer()
    {
        _storage.Configure(Host, ProjectToken, PublicKey, Registered("alice"));
        _storage.RetrieveJwtToken();

        _storage.SetCustomerIds(Registered("bob"));

        Assert.That(_storage.RetrieveJwtToken(), Is.EqualTo("token-for-bob"));
        Assert.That(_endpoint.RequestedCustomers, Is.EqualTo(new[] { "alice", "bob" }));
    }

    [Test]
    public void RetrieveJwtToken_CustomerChangedWhileLoading_DoesNotKeepPreviousCustomersToken()
    {
        _storage.Configure(Host, ProjectToken, PublicKey, Registered("alice"));
        _endpoint.BeforeResponse = () => _storage.SetCustomerIds(Registered("bob"));

        Assert.That(_storage.RetrieveJwtToken(), Is.Null);
        Assert.That(_storage.RetrieveJwtToken(), Is.EqualTo("token-for-bob"));
        Assert.That(_endpoint.RequestedCustomers, Is.EqualTo(new[] { "alice", "bob" }));
    }

    private static Dictionary<string, string> Registered(string id) => new() { { "registered", id } };

    private sealed record TokenRequest(Uri? Uri, JObject Body);

    /// <summary>Answers every token request with "token-for-{registered}".</summary>
    private sealed class TokenEndpoint : HttpMessageHandler
    {
        public List<TokenRequest> Requests { get; } = new();
        public IEnumerable<string?> RequestedCustomers => Requests.Select(r => (string?)r.Body["sub"]?["registered"]);

        /// <summary>Runs once, while the first following request is being answered.</summary>
        public Action? BeforeResponse { get; set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var body = JObject.Parse(request.Content!.ReadAsStringAsync(cancellationToken).Result);
            Requests.Add(new TokenRequest(request.RequestUri, body));
            var beforeResponse = BeforeResponse;
            BeforeResponse = null;
            beforeResponse?.Invoke();
            var registered = (string?)body["sub"]?["registered"];
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent($"{{\"customer_token\":\"token-for-{registered}\"}}", Encoding.UTF8, "application/json")
            });
        }
    }
}
