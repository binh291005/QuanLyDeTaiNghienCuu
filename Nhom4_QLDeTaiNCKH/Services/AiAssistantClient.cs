using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;

namespace Nhom4_QLDeTaiNCKH.Services;

public sealed record AiContextSource(string Name, string Content);
public sealed class AiChatMessage
{
    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.RegularExpression("^(user|assistant)$")]
    public string Role { get; set; } = "";
    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(2000)]
    public string Content { get; set; } = "";
}
public sealed record AiChatRequest(string Question, IReadOnlyList<AiContextSource> Sources, IReadOnlyList<AiChatMessage> History);

public sealed class AiSource
{
    public string Source { get; set; } = "";
    public string ChunkId { get; set; } = "";
    public string Text { get; set; } = "";
    public double Distance { get; set; }
}

public sealed class AiChatReply
{
    public string Answer { get; set; } = "";
    public string Status { get; set; } = "";
    public string? Model { get; set; }
    public List<AiSource> Sources { get; set; } = [];
}

public sealed class AiAssistantClient(HttpClient http, IMemoryCache cache)
{
    public async Task<bool> SupportsSourcesAsync(CancellationToken cancellationToken)
    {
        var key = $"ai-source-contract:{http.BaseAddress}";
        if (cache.TryGetValue(key, out bool supported)) return supported;
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(3));
        using var health = await http.GetAsync("health", timeout.Token);
        health.EnsureSuccessStatusCode();
        using var healthInfo = await JsonDocument.ParseAsync(await health.Content.ReadAsStreamAsync(timeout.Token), cancellationToken: timeout.Token);
        if (!healthInfo.RootElement.TryGetProperty("context_policy", out var policy) || policy.GetString() != "provided-sources-only-v1")
            throw new InvalidOperationException("API AI không đúng phiên bản nguồn NCKH. Khởi động lại api.py phiên bản 0.5.0 trở lên.");
        using var response = await http.GetAsync("openapi.json", timeout.Token);
        response.EnsureSuccessStatusCode();
        using var schema = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(timeout.Token), cancellationToken: timeout.Token);
        var request = schema.RootElement.GetProperty("paths").GetProperty("/api/chat").GetProperty("post")
            .GetProperty("requestBody").GetProperty("content").GetProperty("application/json").GetProperty("schema");
        if (request.TryGetProperty("$ref", out var reference))
        {
            var path = reference.GetString() ?? "";
            if (!path.StartsWith("#/")) return false;
            request = schema.RootElement;
            foreach (var segment in path[2..].Split('/')) request = request.GetProperty(segment.Replace("~1", "/").Replace("~0", "~"));
        }
        supported = request.TryGetProperty("properties", out var properties) && properties.TryGetProperty("sources", out _);
        cache.Set(key, supported, TimeSpan.FromMinutes(1));
        return supported;
    }

    public async Task<AiChatReply> AskAsync(
        string question,
        IReadOnlyList<AiContextSource> sources,
        IReadOnlyList<AiChatMessage> history,
        CancellationToken cancellationToken = default)
    {
        using var response = await http.PostAsJsonAsync(
            "api/chat",
            new AiChatRequest(question, sources, history),
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                "Dịch vụ AI trả về lỗi.",
                null,
                response.StatusCode);
        }

        var reply = await response.Content.ReadFromJsonAsync<AiChatReply>(
                   cancellationToken: cancellationToken)
               ?? throw new InvalidOperationException(
                   "Dịch vụ AI trả về dữ liệu không hợp lệ.");
        if (string.IsNullOrWhiteSpace(reply.Answer) || reply.Sources is null || reply.Sources.Count == 0
            || reply.Sources.Any(source => !sources.Any(allowed => allowed.Name == source.Source && allowed.Content == source.Text)))
            throw new InvalidOperationException("Phản hồi AI không có câu trả lời hoặc danh sách nguồn.");
        return reply;
    }
}



