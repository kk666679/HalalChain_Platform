using System.Net.Http.Json;
using System.Text.Json;

namespace HalalChain.Platform.Api.Modules.Halal;

/// <summary>
/// HTTP client for the Tawheed evidence + Policy Engine service.
/// Sends verification requests to Tawheed and maps the deterministic verdict response.
/// </summary>
public sealed class TawheedHttpClient : ITawheedClient
{
    private readonly HttpClient _http;
    private readonly ILogger<TawheedHttpClient> _logger;

    public TawheedHttpClient(HttpClient http, ILogger<TawheedHttpClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<TawheedVerificationResult> RequestVerificationAsync(
        TawheedVerificationRequest request, CancellationToken ct = default)
    {
        try
        {
            _logger.LogInformation(
                "Requesting Tawheed verification for product {ProductId} ({Title}), jurisdiction={Jurisdiction}",
                request.ProductId, request.ProductTitle, request.Jurisdiction);

            var payload = new
            {
                jurisdiction = request.Jurisdiction,
                policy_version = request.PolicyVersion,
                certificate_number = NullIfWhiteSpace(request.CertificateNumber),
                certification_body = NullIfWhiteSpace(request.CertificationBody),
                ingredients = request.Ingredients.Length == 0 ? null : string.Join(", ", request.Ingredients),
                documents = string.IsNullOrWhiteSpace(request.Description)
                    ? null
                    : new[] { request.Description }
            };

            var response = await _http.PostAsJsonAsync(
                $"/v1/products/{Uri.EscapeDataString(request.ProductId.ToString())}/verify",
                payload,
                ct);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync(ct);
                _logger.LogWarning("Tawheed returned {StatusCode}: {Error}", response.StatusCode, error);
                return new TawheedVerificationResult
                {
                    Success = false,
                    Status = "Failed",
                    ErrorMessage = $"Tawheed returned {(int)response.StatusCode}: {error}"
                };
            }

            var envelope = await response.Content.ReadFromJsonAsync<TawheedVerifyEnvelope>(cancellationToken: ct);
            var result = envelope?.Result;
            if (result is null)
            {
                return new TawheedVerificationResult
                {
                    Success = false,
                    Status = "Failed",
                    ErrorMessage = "Tawheed response did not include a result payload."
                };
            }

            return new TawheedVerificationResult
            {
                Success = true,
                Status = "Completed",
                ComplianceStatus = result.Status,
                RiskScore = result.Risk?.OverallRisk ?? 0,
                ReasonCodes = result.ReasonCodes ?? [],
                MissingEvidence = result.MissingEvidence ?? [],
                RequiresHumanReview = result.RequiresHumanReview,
                AgentResults = MapEvidenceSignals(result.Verification)
            };
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to connect to Tawheed at {BaseUrl}", _http.BaseAddress);
            return new TawheedVerificationResult
            {
                Success = false,
                Status = "Failed",
                ErrorMessage = $"Connection failed: {ex.Message}"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during Tawheed verification for {ProductId}", request.ProductId);
            return new TawheedVerificationResult
            {
                Success = false,
                Status = "Failed",
                ErrorMessage = $"Unexpected error: {ex.Message}"
            };
        }
    }

    private static TawheedAgentResult[] MapEvidenceSignals(TawheedEvidenceSignals? verification)
    {
        if (verification is null) return [];

        return
        [
            CreateAgentResult("certificate", verification.CertificateVerification),
            CreateAgentResult("ingredient", verification.IngredientVerification),
            CreateAgentResult("supplier", verification.SupplierVerification),
            CreateAgentResult("document", verification.DocumentCompleteness, verification.Traceability),
        ];
    }

    private static TawheedAgentResult CreateAgentResult(string agentType, double confidence, double? secondary = null)
    {
        var summary = secondary is null
            ? $"{agentType} evidence score: {confidence:0.###}"
            : $"{agentType} evidence score: {confidence:0.###}, traceability: {secondary.Value:0.###}";
        return new TawheedAgentResult
        {
            AgentType = agentType,
            Status = "completed",
            Confidence = confidence,
            EvidenceTypes = [agentType],
            Summary = summary
        };
    }

    private static string? NullIfWhiteSpace(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value;

    private sealed class TawheedVerifyEnvelope
    {
        public TawheedVerificationApiResult? Result { get; set; }
    }

    private sealed class TawheedVerificationApiResult
    {
        public string? Status { get; set; }
        public TawheedEvidenceSignals? Verification { get; set; }
        public TawheedRiskSignals? Risk { get; set; }
        public string[]? MissingEvidence { get; set; }
        public string[]? ReasonCodes { get; set; }
        public bool RequiresHumanReview { get; set; }
        public string? PolicyVersion { get; set; }
        public string? Jurisdiction { get; set; }
        public DateTimeOffset? VerifiedAt { get; set; }
        public JsonElement? ProductId { get; set; }
    }

    private sealed class TawheedEvidenceSignals
    {
        public double IngredientVerification { get; set; }
        public double SupplierVerification { get; set; }
        public double CertificateVerification { get; set; }
        public double Traceability { get; set; }
        public double DocumentCompleteness { get; set; }
    }

    private sealed class TawheedRiskSignals
    {
        public double OverallRisk { get; set; }
    }
}
