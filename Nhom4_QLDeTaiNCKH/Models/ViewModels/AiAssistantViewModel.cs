using System.ComponentModel.DataAnnotations;

namespace Nhom4_QLDeTaiNCKH.Models.ViewModels;

public sealed class AiAssistantViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập câu hỏi.")]
    [MinLength(2, ErrorMessage = "Câu hỏi cần ít nhất 2 ký tự.")]
    [StringLength(1000, ErrorMessage = "Câu hỏi tối đa 1000 ký tự.")]
    public string Question { get; set; } = "";

    [MaxLength(6)]
    public List<Nhom4_QLDeTaiNCKH.Services.AiChatMessage> History { get; set; } = [];

}
