using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Nhom4_QLDeTaiNCKH.Data;

namespace Nhom4_QLDeTaiNCKH.Services;

public sealed record ChatLink(string Label, string Url);
public sealed record ResearchChatReply(string Answer, string Mode, IReadOnlyList<ChatLink> Links);

public sealed class ResearchChatService(ApplicationDbContext db, AiAssistantClient ai)
{
    private sealed record TopicRow(int Id, string Name, string Field, string Status, DateTime Deadline,
        DateTime OpensAt, int Quota, int Assigned, string Department);

    private const string Rules = """
        Để đăng ký: sinh viên đăng nhập tài khoản đang hoạt động, hoàn thiện hồ sơ cá nhân, chọn đề tài và nộp đề cương.
        Đề tài chỉ nhận hồ sơ khi trạng thái Đang mở đăng ký, ngày hiện tại nằm trong thời gian đăng ký (tính cả hai ngày) và còn chỉ tiêu.
        Không được có hai hồ sơ đang xử lý cho cùng đề tài. Hồ sơ mới ở trạng thái Chờ duyệt.
        Sinh viên phải đáp ứng điểm trung bình tối thiểu của đề tài. Chỉ hồ sơ Đạt xét duyệt mới được lập lịch bảo vệ; chỉ hồ sơ đã bảo vệ mới được ghi nhận kết quả giao đề tài.
        Chỉ hủy hồ sơ Chờ duyệt hoặc Đạt xét duyệt, chưa có lịch bảo vệ và chưa có kết quả.
        Sinh viên xem hồ sơ, lịch và kết quả tại /HoSoSinhVien, sửa thông tin cá nhân tại /HoSoCaNhan.
        Chưa có quy định về quyền tham gia hoặc sử dụng đề tài của sinh viên trường khác. Không thể xác nhận được hay không được; cần hỏi đơn vị phụ trách đề tài.
        """;

    public async Task<ResearchChatReply> AnswerAsync(string question, IReadOnlyList<AiChatMessage> history, CancellationToken token)
    {
        var today = DateTime.Today;
        var rows = await db.DeTais.AsNoTracking().OrderBy(t => t.TenDeTai)
            .Select(t => new TopicRow(t.MaDeTai, t.TenDeTai, t.LinhVucNghienCuu, t.TrangThai,
                t.HanDangKy, t.NgayBatDauDangKy, t.SoNhomToiDa,
                t.HoSoDangKyDeTais.Count(h => h.TrangThai == "Được giao đề tài"),
                t.BoMon == null ? "" : t.BoMon.TenBoMon))
            .ToListAsync(token);

        var q = Normalize(question);
        var context = history.LastOrDefault(m => m.Role == "user") is { } last ? Normalize(last.Content) : "";
        var followUpList = Regex.IsMatch(q, @"\b(do la|nhung de tai nao|liet ke|ten de tai|danh sach|cho xem)\b");
        var asksList = followUpList || q.Contains("danh sach") || q.Contains("liet ke") || q.Contains("nhung de tai nao") || (q.Contains("de tai") && (q.Contains("het han") || q.Contains("qua han") || q.Contains("dang mo") || q.Contains("con han") || q.Contains("da dong") || q.Contains("chua mo") || q.Contains("tam dung")));
        var asksCount = q.Contains("bao nhieu") || q.Contains("so luong") || q.Contains("co may");
        var explicitState = Regex.IsMatch(q, @"\b(da dong|chua mo|tam dung|het han|qua han|dang mo|con han|nhan ho so)\b");
        var stateQuery = !explicitState && followUpList ? context : q;
        var closed = stateQuery.Contains("da dong");
        var unopened = stateQuery.Contains("chua mo");
        var paused = stateQuery.Contains("tam dung");
        var expired = stateQuery.Contains("het han") || stateQuery.Contains("qua han");
        var open = stateQuery.Contains("dang mo") || stateQuery.Contains("con han") || stateQuery.Contains("nhan ho so");

        // Multiple explicit states need interpretation; do not silently pick one.
        var stateCount = new[] { closed, unopened, paused, open }.Count(x => x);
        if ((expired || stateCount == 1) && stateCount <= 1 && (asksList || asksCount || followUpList))
        {
            var selected = rows.Where(t => (!closed || t.Status == "Đã đóng")
                && (!unopened || t.Status == "Chưa mở") && (!paused || t.Status == "Tạm dừng")
                && (!expired || t.Deadline.Date < today) && (!open || IsOpen(t, today))).ToList();
            var state = closed ? "ở trạng thái Đã đóng" : unopened ? "ở trạng thái Chưa mở"
                : paused ? "ở trạng thái Tạm dừng" : open ? "đang mở đăng ký và còn chỉ tiêu" : "đã hết hạn đăng ký";
            if (expired && stateCount == 1) state += " và đã hết hạn đăng ký";
            var answer = asksCount && !asksList
                ? $"Có {selected.Count} đề tài {state}."
                : selected.Count == 0 ? $"Hiện không có đề tài {state}."
                : $"Có {selected.Count} đề tài {state}:\n" + string.Join("\n", selected.Select((t, i) => $"{i + 1}. {t.Name} (mã {t.Id}, trạng thái {t.Status}, hạn {t.Deadline:dd/MM/yyyy})"));
            return new(answer, "SQL Server", selected.Select(t => new ChatLink(t.Name, $"/DeTai/Details/{t.Id}")).ToList());
        }

        if (!await ai.SupportsSourcesAsync(token))
            throw new InvalidOperationException("API Python chưa hỗ trợ sources. Hãy khởi động lại API AI.");

        var sql = new StringBuilder($"Dữ liệu trực tiếp từ SQL Server, ngày {today:dd/MM/yyyy}. Tổng số đề tài: {rows.Count}.\n");
        foreach (var t in rows)
            sql.AppendLine($"Mã {t.Id}: {t.Name}; bộ môn {t.Department}; lĩnh vực {t.Field}; trạng thái {t.Status}; hạn {t.Deadline:dd/MM/yyyy}; bắt đầu {t.OpensAt:dd/MM/yyyy}; chỉ tiêu {t.Quota}, đã giao {t.Assigned}; đủ điều kiện nhận hồ sơ: {(IsOpen(t, today) ? "Có" : "Không")}.");

        var reply = await ai.AskAsync(question,
            [new AiContextSource("Quy trình website NCKH", Rules), new AiContextSource("Dữ liệu đề tài SQL Server", sql.ToString())],
            history, token);
        var links = rows.Where(t => reply.Answer.Contains(t.Name, StringComparison.OrdinalIgnoreCase))
            .Select(t => new ChatLink(t.Name, $"/DeTai/Details/{t.Id}")).ToList();
        return new(reply.Answer, $"AI · {reply.Model ?? "NCKH"}", links);
    }

    private static bool IsOpen(TopicRow t, DateTime today) => t.Status == "Đang mở đăng ký"
        && t.OpensAt.Date <= today && t.Deadline.Date >= today && t.Assigned < t.Quota;

    private static string Normalize(string value) => new(value.ToLowerInvariant().Replace('đ', 'd')
        .Normalize(NormalizationForm.FormD)
        .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark).ToArray());
}

