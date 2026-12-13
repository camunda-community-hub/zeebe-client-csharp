using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using NUnit.Framework;

namespace Zeebe.Client.Impl.Builder;

[TestFixture]
public class CamundaCloudTokenProviderTest
{
    [SetUp]
    public void Init()
    {
        _requestUri = "https://local.de";
        _clientId = "ID";
        _clientSecret = "SECRET";
        _audience = "AUDIENCE";
        TokenStoragePath = Path.GetTempPath() + ".zeebe/";
        TokenProvider = new CamundaCloudTokenProviderBuilder()
            .UseAuthServer(_requestUri)
            .UseClientId(_clientId)
            .UseClientSecret(_clientSecret)
            .UseAudience(_audience)
            .UsePath(TokenStoragePath)
            .Build();

        MessageHandlerStub = new HttpMessageHandlerStub();
        TokenProvider.SetHttpMessageHandler(MessageHandlerStub);
        ExpiresIn = 3600;
        Token = "REQUESTED_TOKEN";
    }

    [TearDown]
    public void CleanUp()
    {
        Directory.Delete(TokenStoragePath, true);
        TokenProvider.Dispose();
    }

    private HttpMessageHandlerStub MessageHandlerStub { get; set; }
    private CamundaCloudTokenProvider TokenProvider { get; set; }
    private string TokenStoragePath { get; set; }
    private static long ExpiresIn { get; set; }
    private static string Token { get; set; }

    private static string _requestUri;
    private static string _clientId;
    private static string _clientSecret;
    private static string _audience;

    private class HttpMessageHandlerStub : HttpMessageHandler
    {
        private bool _disposed;
        public int RequestCount { get; set; }

        public HttpStatusCode ResponseStatusCode { get; set; } = HttpStatusCode.OK;

        /// <summary>
        ///     Body which is returned instead of the default access token response. May be null.
        /// </summary>
        public string ResponseBody { get; set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            CheckDisposed();
            Assert.AreEqual(request.RequestUri, _requestUri);
            var content = await request.Content.ReadAsStringAsync();
            var queryString = HttpUtility.ParseQueryString(content);
            Assert.AreEqual(queryString["client_id"], _clientId);
            Assert.AreEqual(queryString["client_secret"], _clientSecret);
            Assert.AreEqual(queryString["audience"], _audience);

            RequestCount++;
            var responseBody = ResponseBody ?? @"{
                    ""access_token"":""" + Token + @""",
                    ""token_type"":""bearer"",
                    ""expires_in"": " + ExpiresIn + @",
                    ""refresh_token"":""IwOGYzYTlmM2YxOTQ5MGE3YmNmMDFkNTVk"",
                    ""scope"":""create""}";
            var responseMessage = new HttpResponseMessage(ResponseStatusCode)
            {
                Content = new StringContent(responseBody)
            };

            return responseMessage;
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            _disposed = true;
        }

        private void CheckDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException("HttpMessageHandlerStub");
            }
        }
    }

    [Test]
    public async Task ShouldRequestCredentials()
    {
        // given

        // when
        var token = await TokenProvider.GetAccessTokenForRequestAsync();

        // then
        Assert.AreEqual("REQUESTED_TOKEN", token);
        Assert.AreEqual(1, MessageHandlerStub.RequestCount);
    }

    [Test]
    public async Task ShouldNotThrowObjectDisposedExceptionWhenTokenExpires()
    {
        // given
        ExpiresIn = 0;
        _ = await TokenProvider.GetAccessTokenForRequestAsync();

        // when
        await Assert.DoesNotThrowAsync(async () => await TokenProvider.GetAccessTokenForRequestAsync());

        // then
        Assert.AreEqual(2, MessageHandlerStub.RequestCount);
    }

    [TestCase(HttpStatusCode.Unauthorized)]
    [TestCase(HttpStatusCode.BadRequest)]
    public async Task ShouldThrowHttpRequestExceptionOnErrorResponse(HttpStatusCode statusCode)
    {
        // given
        const string errorResponse =
            @"{""error"":""invalid_client"",""error_description"":""Wrong client credentials""}";
        MessageHandlerStub.ResponseStatusCode = statusCode;
        MessageHandlerStub.ResponseBody = errorResponse;

        // when
        var exception = Assert.ThrowsAsync<HttpRequestException>(async () =>
            await TokenProvider.GetAccessTokenForRequestAsync());

        // then
        Assert.AreEqual(statusCode, exception.StatusCode);
        Assert.IsTrue(exception.Message.Contains(((int)statusCode).ToString()),
            $"expected that the status code is part of the message '{exception.Message}'");
        Assert.IsTrue(exception.Message.Contains(errorResponse),
            $"expected that the error response is part of the message '{exception.Message}'");
        Assert.AreEqual(1, MessageHandlerStub.RequestCount);
        Assert.IsEmpty(Directory.GetFiles(TokenStoragePath), "expected that no token is persisted on failure");
    }

    [Test]
    public async Task ShouldRequestNewTokenAfterFailedRequest()
    {
        // given
        MessageHandlerStub.ResponseStatusCode = HttpStatusCode.Unauthorized;
        MessageHandlerStub.ResponseBody = @"{""error"":""invalid_client""}";
        Assert.ThrowsAsync<HttpRequestException>(async () => await TokenProvider.GetAccessTokenForRequestAsync());

        // when
        MessageHandlerStub.ResponseStatusCode = HttpStatusCode.OK;
        MessageHandlerStub.ResponseBody = null;
        var token = await TokenProvider.GetAccessTokenForRequestAsync();

        // then
        Assert.AreEqual("REQUESTED_TOKEN", token);
        Assert.AreEqual(2, MessageHandlerStub.RequestCount);
    }
}