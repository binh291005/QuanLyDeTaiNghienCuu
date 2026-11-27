# Thiết kế cơ sở dữ liệu

Database nghiệp vụ duy nhất: Nhom4_QLDeTaiNCKH_5255 trên LocalDB mặc định `(localdb)\MSSQLLocalDB`. Cấu trúc được quản lý bằng EF Core 10 Migration, không dùng SQL thay các chức năng CRUD.

```mermaid
erDiagram
    TaiKhoan ||--o| SinhVien : "liên kết"
    BoMon ||--o{ DeTai : "phụ trách"
    SinhVien ||--o{ HoSoDangKyDeTai : "nộp"
    DeTai ||--o{ HoSoDangKyDeTai : "tiếp nhận"
    HoSoDangKyDeTai ||--o{ LichBaoVeDeCuong : "lập lịch"
    HoSoDangKyDeTai ||--o| KetQuaGiaoDeTai : "kết quả"
```

| Bảng | Khóa chính | Khóa ngoại |
|---|---|---|
| TaiKhoan | MaTaiKhoan | Không |
| BoMon | MaBoMon | Không |
| DeTai | MaDeTai | MaBoMon bắt buộc |
| SinhVien | MaSinhVien | MaTaiKhoan cho phép null, duy nhất nếu có |
| HoSoDangKyDeTai | MaHoSo | MaSinhVien, MaDeTai bắt buộc |
| LichBaoVeDeCuong | MaLichBaoVeDeCuong | MaHoSo bắt buộc |
| KetQuaGiaoDeTai | MaKetQuaGiaoDeTai | MaHoSo bắt buộc, duy nhất |

TaiKhoan.TenDangNhap và BoMon.TenBoMon có unique index. Quan hệ SinhVien–TaiKhoan cho phép hồ sơ chưa liên kết tài khoản để quản trị viên nhập trước. Khi xóa tài khoản, khóa ngoại tùy chọn được đặt null; Controller vẫn chặn xóa tài khoản đang có sinh viên để bảo toàn thông tin.

Không xóa bộ môn còn đề tài, đề tài còn hồ sơ hoặc sinh viên còn hồ sơ. Cấu hình Restrict tại database bổ sung cho kiểm tra Controller. Hồ sơ bị hủy và lịch bị hủy được cập nhật trạng thái thay vì xóa.

Filtered unique index trên (MaSinhVien, MaDeTai) chỉ áp dụng cho bốn trạng thái đang xử lý: Chờ duyệt, Đạt xét duyệt, Chờ bảo vệ đề cương, Đã bảo vệ đề cương. Sinh viên có thể nộp lại sau trạng thái kết thúc phù hợp, giữ hồ sơ lịch sử.

Filtered unique index trên MaHoSo của lịch áp dụng cho lịch chưa hủy: mỗi hồ sơ chỉ có một lịch hiệu lực, nhưng có thể giữ nhiều lịch đã hủy. Index khoảng thời gian hỗ trợ truy vấn chống trùng. Transaction Serializable bảo vệ kiểm tra và ghi trước các yêu cầu đồng thời.

Cột Guid Version trên SinhVien và HoSoDangKyDeTai là concurrency token, được cập nhật khi entity thay đổi. Đây là cột kỹ thuật bổ sung vào hai bảng, không phải entity ngoài đề bài.

Tên trường, kiểu SQL, Required/Nullable và độ dài chuỗi đầy đủ nằm trong `Migrations/InitialSchema` và snapshot. `__EFMigrationsHistory` là bảng EF quản lý schema, không chứa nghiệp vụ.
