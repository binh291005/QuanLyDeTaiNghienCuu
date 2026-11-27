# Hoàn thiện giao diện ngày 05/11/2026

Tiếp tục giao diện Research Space / Academic Navy hiện có trong mã nguồn.

## Thay đổi

- Bổ sung CSS cho thanh kết quả, tiêu đề bộ lọc và khung thông tin thời gian đăng ký.
- Sửa chiều rộng workspace khi có sidebar; bảng rộng cuộn trong vùng riêng và nhận focus bàn phím.
- Sửa nhóm nút lọc bị tràn ở màn hình 1024px, bố cục header và form trên mobile.
- Đánh dấu sidebar theo trang đang xem; phân biệt Dashboard và Thống kê, hỗ trợ liên kết có fragment.
- Đồng bộ mốc đóng menu với Bootstrap navbar-expand-xxl (1400px); mở dropdown không đóng menu cha.
- Sửa lỗi JavaScript Invalid URL do dropdown có cả button và anchor. Lỗi này trước đây dừng các xử lý nằm phía sau trong site.js.
- Giữ bộ lọc nâng cao mở sau khi áp dụng điều kiện.
- Dùng chung phân trang, giữ query, thu gọn số trang, đánh dấu trang hiện tại và thay liên kết bị vô hiệu bằng span.
- Giữ name/value của nút gửi POST, chặn gửi lặp theo form, khôi phục trạng thái khi quay lại trang. Spinner có màu hiển thị rõ.
- Thêm nút hiện/ẩn mật khẩu đăng nhập, tên nhóm vai trò, H1 cho đăng ký, nhãn thao tác đề tài.
- Ẩn nút đăng ký trên thẻ đề tài khi đã đủ nhóm; Controller vẫn kiểm tra điều kiện nghiệp vụ.
- Tôn trọng chế độ giảm chuyển động.

## Kiểm tra đã thực hiện

- `dotnet build --no-restore`: thành công, 0 cảnh báo, 0 lỗi.
- `node --check Nhom4_QLDeTaiNCKH/wwwroot/js/site.js`: thành công.
- `scripts/Verify-UI.ps1`: 42 kiểm tra đạt, gồm đăng nhập Admin / Giảng viên / Sinh viên, đọc các trang tương ứng, bộ lọc đang áp dụng, trạng thái rỗng, phân trang và anchor duy nhất.
- Trình duyệt thực: danh sách đề tài, Dashboard, tài khoản và lịch bảo vệ ở 375, 768, 1024, 1440px: 16/16 trường hợp không tràn ngang trang. Bảng dữ liệu có thể cuộn ngang trong khung riêng.
- Kiểm tra thêm trang danh sách và đăng nhập 390px, nút hiện mật khẩu, áp dụng bộ lọc và giữ trạng thái mở.
- Menu 1280px: mở dropdown Công việc giữ menu cha mở, chọn Dashboard điều hướng thành công và sidebar đánh dấu Tổng quan.
- Tab kiểm tra cuối không ghi nhận lỗi JavaScript.
- Ảnh: `artifacts/ui/dashboard-desktop.jpg`.

## Phạm vi và cách chạy

Ứng dụng đã chạy tại `http://localhost:5255` với SQL Server LocalDB hiện có. Trong môi trường sandbox, LocalDB báo lỗi truy cập registry; chạy ngoài sandbox kết nối thành công, không cần sửa connection string hay cài lại SQL Server.

Smoke test sử dụng tài khoản demo trong README. Chạy lại khi ứng dụng đã khởi động:

```powershell
pwsh -File .\scripts\Verify-UI.ps1
```

Lượt này không chạy lại bộ kiểm thử ghi/xóa dữ liệu nghiệp vụ `Verify-App.ps1`, không đo tải đồng thời và không kiểm chứng chất lượng câu trả lời của dịch vụ Python AI. Không coi kiểm tra tải trang là kiểm chứng toàn bộ nghiệp vụ.
