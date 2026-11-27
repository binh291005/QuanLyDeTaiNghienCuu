using Microsoft.EntityFrameworkCore;
using Nhom4_QLDeTaiNCKH.Helpers;
using Nhom4_QLDeTaiNCKH.Models;

namespace Nhom4_QLDeTaiNCKH.Data;

/// <summary>Bộ dữ liệu theo mục 16. Chỉ tạo khi cả 7 bảng rỗng; không bù lại dữ liệu người dùng đã xóa.</summary>
public static class DemoData
{
    public static void Seed(ApplicationDbContext db)
    {
        using var transaction = db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable);
        if (db.TaiKhoans.Any() || db.BoMons.Any() || db.DeTais.Any() || db.SinhViens.Any()
            || db.HoSoDangKyDeTais.Any() || db.LichBaoVeDeCuongs.Any() || db.KetQuaGiaoDeTais.Any()) return;
        var today = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTimeOffset.UtcNow, "SE Asia Standard Time").Date;
        var departments = new[] { "Công nghệ phần mềm", "Hệ thống thông tin", "Mạng máy tính", "Trí tuệ nhân tạo", "An toàn thông tin" }
            .Select((name, i) => new BoMon { TenBoMon = name, MoTa = $"Bộ môn phụ trách nghiên cứu {name.ToLower()}. Dữ liệu minh họa.", EmailLienHe = $"bomon{i + 1}@example.test", TrangThai = true }).ToArray();
        db.BoMons.AddRange(departments);
        db.TaiKhoans.Add(new TaiKhoan { TenDangNhap = "admin", MatKhau = "admin123", HoTen = "Quản trị viên nhóm 4", Email = "admin@example.test", VaiTro = Roles.Admin, TrangThai = true });
        for (int i = 0; i < 3; i++)
            db.TaiKhoans.Add(new TaiKhoan { TenDangNhap = $"gv{i + 1:00}", MatKhau = "gv123456", HoTen = DanhMucBaoVe.GiangViens[i], Email = $"gv{i + 1:00}@example.test", VaiTro = Roles.GiangVien, TrangThai = true });
        string[] surnames = ["Nguyễn", "Trần", "Lê", "Phạm", "Hoàng"];
        string[] names = ["Minh Anh", "Gia Huy", "Thu Hà", "Đức Minh", "Bảo Ngọc", "Quốc Bảo"];
        var students = new List<SinhVien>();
        for (int i = 0; i < 30; i++)
        {
            var fullName = $"{surnames[i / 6]} {names[i % 6]}";
            var account = new TaiKhoan { TenDangNhap = $"sv{i + 1:00}", MatKhau = "sv123456", HoTen = fullName, Email = $"sv{i + 1:00}@example.test", VaiTro = Roles.SinhVien, TrangThai = i != 29 };
            var student = new SinhVien { TaiKhoan = account, HoTen = fullName, Email = account.Email, NgaySinh = new DateTime(2004 + i % 3, 1 + i % 12, 1 + i % 25), GioiTinh = i % 2 == 0 ? "Nữ" : "Nam", SoDienThoai = $"090000{i + 1:0000}", DiaChi = "Hà Nội (dữ liệu minh họa)", Nganh = "Công nghệ thông tin", DiemTrungBinh = 2.5 + i % 15 / 10d, LinhVucQuanTam = departments[i % 5].TenBoMon, KinhNghiemNghienCuu = "Lập trình ứng dụng và làm việc nhóm.", TrangThai = i != 28 };
            students.Add(student);
        }
        db.SinhViens.AddRange(students);
        string[] titles = [
            "Hệ thống quản lý đề tài nghiên cứu khoa học sinh viên",
            "Phân tích dữ liệu học tập và dự báo kết quả sinh viên",
            "Mạng cảm biến giám sát chất lượng không khí trong trường học",
            "Trợ lý tìm kiếm tài liệu tiếng Việt bằng mô hình ngôn ngữ",
            "Phát hiện email lừa đảo bằng học máy",
            "Ứng dụng đặt lịch sử dụng phòng thí nghiệm",
            "Phân tích và trực quan hóa dữ liệu tuyển dụng ngành CNTT",
            "Thiết bị IoT giám sát và cảnh báo chất lượng nước",
            "Nhận dạng bệnh trên lá cây bằng thị giác máy tính",
            "Xác thực văn bằng điện tử bằng chữ ký số",
            "Nền tảng kết nối các nhóm sinh viên nghiên cứu liên ngành",
            "Hệ thống gợi ý tài liệu thư viện theo lĩnh vực quan tâm",
            "Giám sát năng lượng trong khuôn viên trường bằng IoT",
            "Phân loại phản hồi sinh viên bằng xử lý ngôn ngữ tự nhiên",
            "Phát hiện truy cập bất thường trong hệ thống đào tạo",
            "Ứng dụng quản lý hoạt động tình nguyện của sinh viên",
            "Phân tích dữ liệu và đề xuất cải thiện chất lượng đào tạo",
            "Thiết kế mô hình mạng phòng thực hành an toàn"
        ];
        string[] topicStates = ["Đang mở đăng ký", "Đang mở đăng ký", "Chưa mở", "Tạm dừng", "Đã đóng", "Đang mở đăng ký"];
        var topics = titles.Select((title, i) => new DeTai {
            TenDeTai = title, BoMon = departments[i % 5], SoNhomToiDa = 3 + i % 3,
            LinhVucNghienCuu = departments[i % 5].TenBoMon, DiemTrungBinhToiThieu = 2.0 + i % 5 * 0.25,
            NgayBatDauDangKy = today.AddDays(i % 6 == 2 ? 7 : -120),
            HanDangKy = today.AddDays(i % 6 is 4 or 5 ? -7 : 30), TrangThai = topicStates[i % 6],
            MoTaDeTai = "Khảo sát bài toán, tổng hợp tài liệu, thiết kế giải pháp, xây dựng nguyên mẫu và đánh giá kết quả trên dữ liệu thử nghiệm.",
            YeuCauSinhVien = "Có kiến thức lập trình cơ bản, chủ động nghiên cứu tài liệu và báo cáo tiến độ hàng tuần."
        }).ToArray();
        db.DeTais.AddRange(topics);
        // Hai hồ sơ đã bảo vệ của đề tài này dùng để kiểm thử ngưỡng chỉ tiêu 1 nhóm.
        topics[13].SoNhomToiDa = 1;
        db.SaveChanges();
        var historicalTopics = topics.Where(t => t.TrangThai != "Chưa mở").ToArray();
        string[] dossierStates = [
            .. Enumerable.Repeat(TrangThaiHoSo.ChoDuyet, 12),
            .. Enumerable.Repeat(TrangThaiHoSo.DatXetDuyet, 8),
            .. Enumerable.Repeat(TrangThaiHoSo.ChoBaoVeDeCuong, 6),
            .. Enumerable.Repeat(TrangThaiHoSo.DaBaoVeDeCuong, 4),
            .. Enumerable.Repeat(TrangThaiHoSo.DuocGiaoDeTai, 5),
            .. Enumerable.Repeat(TrangThaiHoSo.KhongDuocGiaoDeTai, 3),
            .. Enumerable.Repeat(TrangThaiHoSo.KhongDatXetDuyet, 6),
            .. Enumerable.Repeat(TrangThaiHoSo.DaHuy, 4)
        ];
        int scheduleNumber = 0;
        for (int i = 0; i < dossierStates.Length; i++)
        {
            var state = dossierStates[i];
            var topic = historicalTopics[(i % 30 + i / 30 * 5) % historicalTopics.Length];
            if (i == 27) topic = topics[13];
            var submitted = today.AddDays(-90 + i % 10).AddHours(10);
            var dossier = new HoSoDangKyDeTai { SinhVien = students[i % 30], DeTai = topic, NgayNop = submitted, TrangThai = state, DeCuongSoBo = $"Đề cương minh họa: {topic.TenDeTai}. Mục tiêu: xây dựng và đánh giá nguyên mẫu. Phương pháp: khảo sát, phân tích, triển khai thử nghiệm.", GhiChu = "Dữ liệu minh họa nhóm 4.", NgayXuLy = state is TrangThaiHoSo.ChoDuyet or TrangThaiHoSo.DaHuy ? null : submitted.AddDays(2), NhanXetXetDuyet = state is TrangThaiHoSo.ChoDuyet or TrangThaiHoSo.DaHuy ? null : "Đã xem xét điều kiện sinh viên và nội dung đề cương." };
            if (state is TrangThaiHoSo.ChoBaoVeDeCuong or TrangThaiHoSo.DaBaoVeDeCuong or TrangThaiHoSo.DuocGiaoDeTai or TrangThaiHoSo.KhongDuocGiaoDeTai)
            {
                var upcoming = state == TrangThaiHoSo.ChoBaoVeDeCuong;
                var start = today.AddDays(upcoming ? (scheduleNumber == 0 ? -1 : scheduleNumber + 1) : -40 + scheduleNumber).AddHours(9);
                dossier.LichBaoVeDeCuongs.Add(new LichBaoVeDeCuong { ThoiGianBatDau = start, ThoiGianKetThuc = start.AddHours(1), HinhThucBaoVe = "Trực tiếp", DiaDiemHoacLienKet = DanhMucBaoVe.PhongHoc[scheduleNumber % DanhMucBaoVe.PhongHoc.Count], GiangVienPhanBien = DanhMucBaoVe.GiangViens[scheduleNumber % 3], TrangThai = upcoming ? "Đã lên lịch" : "Đã hoàn thành", GhiChu = "Chuẩn bị bản đề cương và slide trình bày." });
                if (state is TrangThaiHoSo.DuocGiaoDeTai or TrangThaiHoSo.KhongDuocGiaoDeTai)
                    dossier.KetQuaGiaoDeTai = new KetQuaGiaoDeTai { KetQua = state, DiemDanhGia = state == TrangThaiHoSo.DuocGiaoDeTai ? 85 : 45, NhanXet = state == TrangThaiHoSo.DuocGiaoDeTai ? "Đề cương đạt yêu cầu, đủ điều kiện triển khai." : "Cần điều chỉnh phạm vi và phương pháp nghiên cứu.", NgayCapNhat = start.AddDays(1) };
                scheduleNumber++;
            }
            db.HoSoDangKyDeTais.Add(dossier);
        }
        db.SaveChanges();
        transaction.Commit();
    }
}
