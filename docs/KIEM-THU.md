# Kết quả và hướng dẫn kiểm thử

Bộ tự động đã chạy 85 ca, tất cả đạt trên SQL Server LocalDB instance Nhom4_QA, database kiểm thử mới Nhom4_Rebuild_Final_QA. Các ca thao tác qua form HTTP với anti-forgery token và đối chiếu bản ghi SQL sau từng bước. Kết quả chi tiết từng ca trong `docs/verification.json`.

## Phạm vi đã xác minh

| Nhóm | Nội dung |
|---|---|
| Database | Migration được áp dụng, đúng 7 bảng nghiệp vụ, dữ liệu khởi tạo 5/18/30/48/18/8, đủ 3 giảng viên |
| Đăng nhập | Đúng tài khoản; sai mật khẩu; không tồn tại; tài khoản khóa |
| Phân quyền | Khách phải đăng nhập; sinh viên nhận 403 ở trang quản trị; giảng viên không quản lý tài khoản; URL hồ sơ người khác nhận 404; đăng xuất mất quyền |
| Đề tài | Thêm/sửa qua form; ngày sai và bộ môn không tồn tại bị chặn; giữ lịch sử khi xóa; trang âm, quá cuối, pageSize 0/âm; giữ tham số lọc/sắp xếp khi chuyển trang |
| Bộ môn | Không trùng tên; không xóa bộ môn còn đề tài |
| Sinh viên | Admin thêm/sửa/xóa hồ sơ chưa có đăng ký; cập nhật tên hồ sơ đồng bộ tài khoản; version cũ bị chặn |
| Nộp hồ sơ | Đăng ký hợp lệ về Chờ duyệt; nộp trùng, đề tài chưa mở/đóng/tạm dừng/hết hạn, sinh viên ngừng hoạt động bị chặn |
| Hủy hồ sơ | Sinh viên hủy hồ sơ Chờ duyệt của mình, giữ lịch sử; đã có lịch hiệu lực không được hủy |
| Xét duyệt | Ghi trạng thái, ngày xử lý, nhận xét; không được nhảy thẳng từ Chờ duyệt sang Được giao |
| Lịch | Hồ sơ bị từ chối không được lập lịch; kết thúc trước bắt đầu/quá khứ bị chặn; trùng sinh viên/giảng viên/phòng 09:00–10:00 với 09:30–10:30 bị chặn; lịch hủy không cản lập lại; chỉ hoàn thành lịch đã kết thúc |
| Kết quả | Chưa bảo vệ/điểm >100 bị chặn; ghi kết quả đồng bộ hồ sơ; đủ 1 nhóm không giao thêm; vẫn giữ hồ sơ khác; đóng đề tài đạt chỉ tiêu |
| Thống kê | Mở được cả 10 loại truy vấn LINQ; số tổng hồ sơ dashboard khớp truy vấn SQL sau khi thay đổi dữ liệu |

Build cuối không có warning/error. `dotnet ef migrations has-pending-model-changes` xác nhận model khớp Migration. CSS `site.css`, `research-space.css` và JS `site.js` có hash giống bản giao diện được yêu cầu giữ lại. Các thay đổi View chỉ phục vụ namespace mới, Nhóm 4 và nút thao tác theo quyền; không thiết kế lại bố cục/màu/hiệu ứng.

## Tái hiện kiểm thử

Cần PowerShell 7, .NET SDK 10, SQL Server LocalDB và sqlcmd. Mỗi lần chạy dùng một tên database QA mới vì các ca kiểm thử có thay đổi dữ liệu. Không sử dụng database bài nộp hiện có.

Terminal thứ nhất, tại thư mục solution:

```powershell
SqlLocalDB create Nhom4_QA
SqlLocalDB start Nhom4_QA
dotnet tool restore
dotnet run --project .\Nhom4_QLDeTaiNCKH --launch-profile http -- --urls http://localhost:5170 --ConnectionStrings:DefaultConnection "Server=(localdb)\Nhom4_QA;Database=Nhom4_ThuNghiem_QA;Trusted_Connection=True;TrustServerCertificate=True"
```

Nếu Nhom4_QA đã tồn tại thì chỉ cần start. Khi server đã sẵn sàng, terminal thứ hai:

```powershell
pwsh -NoProfile -File .\scripts\Verify-App.ps1 -BaseUrl http://localhost:5170 -Server "(localdb)\Nhom4_QA" -Database Nhom4_ThuNghiem_QA
```

Script chỉ chấp nhận tên database kết thúc `_QA` hoặc `_TEST`. Cần tự đối chiếu database đó với Connection String của server đang chạy. Các tài khoản dùng trong kiểm thử là tài khoản mẫu, không phải dữ liệu thực.

Kết quả được ghi `artifacts/verification.json`; một ca sai sẽ dừng script và báo rõ tên ca. Các ca không giả lập EF provider và không dùng dữ liệu trong RAM thay cho SQL Server.

## Giới hạn và việc nhóm cần thực hiện

- Đây là kiểm thử tích hợp tuần tự; chưa phải đo tải hay kiểm thử nhiều client đồng thời, dù code có transaction, concurrency token và unique index để kiểm soát cạnh tranh.
- Mười báo cáo đã kiểm tra truy cập/truy vấn thành công; chưa đối chiếu thủ công mọi dòng kết quả của từng báo cáo trong mọi bộ lọc có thể có. Nhóm cần trình bày và giải thích công thức thống kê khi bảo vệ.
- Không có kiểm thử trực quan mới bằng trình duyệt; tài nguyên giao diện được giữ nguyên từ bản trước và được kiểm tra hash.
- Nhóm cần xác nhận tên/mã sinh viên trên các file phụ trách, lịch sử GitHub, báo cáo theo mẫu giảng viên và video minh chứng. Các nội dung cá nhân này không được tự tạo thay nhóm.
