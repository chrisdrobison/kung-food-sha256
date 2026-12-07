using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace KungFood.Integration.Tests.Passkeys;

// A browser tab as far as the API can tell: it keeps cookies and sends the request header our own page sends.
// The session cookie is Secure, which a plain-http client would drop, so this jar keeps whatever it is given.
internal sealed class Browser : IDisposable
{
    private readonly CookieJar _jar = new(new SocketsHttpHandler { UseCookies = false });
    private readonly HttpClient _http;

    public Browser(Uri baseAddress)
    {
        _http = new HttpClient(_jar) { BaseAddress = baseAddress, Timeout = TimeSpan.FromSeconds(60) };
        Origin = baseAddress.GetLeftPart(UriPartial.Authority);
    }

    public string Origin { get; }

    public IReadOnlyDictionary<string, string> Cookies => _jar.Cookies;

    public List<string> LastSetCookies => _jar.LastSetCookies;

    public void SetCookies(IReadOnlyDictionary<string, string> cookies) => _jar.Replace(cookies);

    public Task<HttpResponseMessage> Get(string path) => _http.GetAsync(path);

    public Task<HttpResponseMessage> Post(string path, object? body = null, bool withRequestHeader = true)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, path);
        if (withRequestHeader)
            request.Headers.Add("X-KF-Request", "1");
        if (body is string json)
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        else if (body is not null)
            request.Content = JsonContent.Create(body);
        return _http.SendAsync(request);
    }

    public void Dispose() => _http.Dispose();

    private sealed class CookieJar(HttpMessageHandler inner) : DelegatingHandler(inner)
    {
        public Dictionary<string, string> Cookies { get; } = [];

        public List<string> LastSetCookies { get; private set; } = [];

        public void Replace(IReadOnlyDictionary<string, string> cookies)
        {
            Cookies.Clear();
            foreach (var cookie in cookies)
                Cookies[cookie.Key] = cookie.Value;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (Cookies.Count > 0)
                request.Headers.Add("Cookie", string.Join("; ", Cookies.Select(c => $"{c.Key}={c.Value}")));

            var response = await base.SendAsync(request, cancellationToken);

            LastSetCookies = response.Headers.TryGetValues("Set-Cookie", out var values) ? [.. values] : [];
            foreach (var setCookie in LastSetCookies)
                Store(setCookie);
            return response;
        }

        private void Store(string setCookie)
        {
            var parts = setCookie.Split(';', StringSplitOptions.TrimEntries);
            var pair = parts[0].Split('=', 2);
            var expired = parts.Any(p => p.StartsWith("expires=", StringComparison.OrdinalIgnoreCase)
                && DateTimeOffset.TryParse(p["expires=".Length..], out var at) && at < DateTimeOffset.UtcNow);

            if (pair[1].Length == 0 || expired)
                Cookies.Remove(pair[0]);
            else
                Cookies[pair[0]] = pair[1];
        }
    }
}
