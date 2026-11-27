using Microsoft.AspNetCore.Mvc;
using Nhom4_QLDeTaiNCKH.Helpers;
using Nhom4_QLDeTaiNCKH.Models.ViewModels;
using Nhom4_QLDeTaiNCKH.Services;

namespace Nhom4_QLDeTaiNCKH.Controllers;

[PhanQuyen(Roles.Admin, Roles.GiangVien, Roles.SinhVien)]
public sealed class TroLyAIController(ResearchChatService chat, ILogger<TroLyAIController> logger) : Controller
{
    [HttpGet]
    public IActionResult Index() => RedirectToAction("Index", "DeTai", new { chat = "open" });

    [HttpPost]
    [ValidateAntiForgeryToken]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Ask(AiAssistantViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(model.Question) || model.Question.Trim().Length < 2)
            return BadRequest(new { error = "Vui lòng nhập câu hỏi từ 2 đến 1000 ký tự." });
        try
        {
            return Json(await chat.AnswerAsync(model.Question.Trim(), model.History, cancellationToken));
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return StatusCode(504, new { error = "Trợ lý đang phản hồi chậm. Bạn có thể thử câu hỏi ngắn hơn hoặc dùng các gợi ý bên dưới." });
        }
        catch (Exception ex) when (ex is HttpRequestException or System.Text.Json.JsonException or InvalidOperationException or KeyNotFoundException)
        {
            logger.LogWarning(ex, "Không thể nhận câu trả lời từ dịch vụ AI.");
            return StatusCode(503, new { error = "Chưa kết nối được mô hình AI. Hãy kiểm tra API Python và Ollama đã chạy, sau đó thử lại. Chatbot không dùng câu trả lời mẫu thay thế." });
        }
    }
}
