using System.Net;
using FluentAssertions;
using HalalChain.Platform.Http;
using HalalChain.Platform.Http.Abstractions;
using HalalChain.Platform.Http.Models;
using HalalChain.Platform.Http.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace HalalChain.Platform.Tests;

public sealed class SemanticSearchFallbackTests
{
    [Fact]
    public async Task SemanticSearchAsync_WhenApiIsUnavailable_ReturnsOfflineFailure()
    {
        var sender = new PlatformApiSender(
            new HttpClient(new FailingHandler()) { BaseAddress = new Uri("http://localhost") },
            new StubTokenAccessor());
        var client = new PlatformApiClient(sender, NullLogger<PlatformApiClient>.Instance);

        var result = await client.SemanticSearchAsync("coconut", topK: 5);

        result.IsSuccess.Should().BeFalse();
        result.Status.Should().Be(ApiStatus.Offline);
        result.Data.Should().BeNull();
    }

    private sealed class FailingHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => throw new HttpRequestException("search API unavailable");
    }

    private sealed class StubTokenAccessor : IPlatformTokenAccessor
    {
        public Task<string?> GetAccessTokenAsync(CancellationToken ct = default) => Task.FromResult<string?>(null);
        public Task<bool> IsAuthenticatedAsync(CancellationToken ct = default) => Task.FromResult(false);
    }
}