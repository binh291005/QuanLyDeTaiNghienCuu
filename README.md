# Nhom4 QLDeTaiNCKH

Bản xây dựng lại theo đề tài 31 ASP.NET Core 10 MVC: một project, một database SQL Server dùng chung, 5 module và 7 bảng nghiệp vụ. Giữ giao diện Research Space của bản trước. Project, solution và namespace dùng tên `Nhom4_QLDeTaiNCKH` theo yêu cầu người dùng.

## Chạy trên Windows

Cần .NET SDK 10 và SQL Server Express LocalDB. Mở PowerShell tại thư mục chứa solution:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\Start.ps1
```

Lệnh chỉ bỏ qua execution policy cho tiến trình chạy script này, không đổi chính sách hệ thống. Script tạo/khởi động LocalDB mặc định `MSSQLLocalDB`, khôi phục công cụ EF, chạy Migration, tạo dữ liệu mẫu khi database rỗng rồi mở server. Truy cập **http://localhost:5255**. Dừng bằng Ctrl+C.

Chỉ tạo database và dữ liệu, chưa mở website:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\Start.ps1 -InitializeOnly
```

Có thể mở `Nhom4_QLDeTaiNCKH.slnx` bằng Visual Studio hỗ trợ .NET 10 và chọn profile `http`; Ứng dụng kết nối vào instance đã được chuẩn bị. Nếu đây là lần đầu trên máy, chạy script `Start.ps1` một lần để tạo instance và database. LocalDB sẽ tự khởi động instance khi kết nối.

```powershell
dotnet run --project .\Nhom4_QLDeTaiNCKH --launch-profile http
```

## Database và Migration

LocalDB instance: `(localdb)\MSSQLLocalDB` (instance mặc định). Database: `Nhom4_QLDeTaiNCKH_5255`. Ứng dụng tự chạy Migration và tạo dữ liệu mẫu khi database rỗng; có thể chạy trực tiếp bằng Visual Studio. Bản này dùng database mới; không xóa/chỉnh sửa database của các bản trước.

Nếu dùng SQL Server khác, sửa `ConnectionStrings:DefaultConnection` trong `Nhom4_QLDeTaiNCKH/appsettings.json`, rồi:

```powershell
dotnet tool restore
dotnet restore
dotnet ef database update --project .\Nhom4_QLDeTaiNCKH
dotnet run --project .\Nhom4_QLDeTaiNCKH -- --initialize-only true
```

`Migrations/InitialSchema` tạo 7 bảng, khóa chính/ngoại, index và cột Version kiểm soát cập nhật đồng thời. EF tạo thêm bảng kỹ thuật `__EFMigrationsHistory` để theo dõi Migration; bảng này không phải bảng nghiệp vụ thứ tám. Không còn `EnsureCreated` hay SQL ALTER TABLE thủ công trong ứng dụng.

`Database/001_CreateSchema.sql` là script idempotent sinh từ Migration, dùng để tham khảo hoặc triển khai schema bằng SQL Server Management Studio trên database mới/rỗng. Dữ liệu mẫu được tạo bởi `Data/DemoData.cs` khi khởi động, không nằm trong SQL schema. Nên dùng lệnh Migration ở trên để cài đặt.

Không chạy Migration của bản này trực tiếp lên database bản cũ vốn chưa có lịch sử Migration. Nếu cần giữ dữ liệu cũ, cần lập kế hoạch chuyển dữ liệu riêng; bản này không tự xóa hoặc gắn lịch sử Migration giả cho database cũ.

Trong cấu hình, `Database:AutoMigrate` điều khiển tự chạy Migration lúc mở website; `Database:SeedDemoData` điều khiển nạp dữ liệu. Seed chỉ chạy khi cả 7 bảng nghiệp vụ rỗng, trong một transaction. Không tái tạo bản ghi đã bị người dùng xóa và không nhân đôi khi mở lại.

## Tài khoản kiểm thử

| Vai trò | Tài khoản | Mật khẩu |
|---|---|---|
| Admin | admin | admin123 |
| Giảng viên phụ trách | gv01, gv02, gv03 | gv123456 |
| Sinh viên hoạt động | sv01 đến sv28 | sv123456 |
| Tài khoản mở, sinh viên ngừng hoạt động | sv29 | sv123456 |
| Tài khoản sinh viên đã khóa | sv30 | sv123456 |

Chọn đúng vai trò tại form đăng nhập. Mật khẩu mẫu được giữ dạng văn bản cho phạm vi bài tập; mã hóa mật khẩu thuộc phần nâng cao không bắt buộc trong đề. Tên/email/số điện thoại trong bộ mẫu là dữ liệu minh họa.

## Dữ liệu mới

5 bộ môn, 18 đề tài, 30 sinh viên có tài khoản tương ứng, 1 Admin, 3 giảng viên, 48 hồ sơ, 18 lịch bảo vệ, 8 kết quả gồm cả được giao và không được giao.

Có đề tài chưa mở, đang nhận hồ sơ, tạm dừng, đã đóng và hết hạn. Có đủ 8 trạng thái hồ sơ. Phòng và giảng viên trong dữ liệu mẫu lấy trực tiếp từ `DanhMucBaoVe`, khớp danh mục trên form. Có một lịch chờ hoàn thành đã qua giờ và các lịch sắp tới để minh họa thao tác; chỉ lịch đã kết thúc mới được hoàn thành. Đề tài số 14 có chỉ tiêu 1 và hai hồ sơ đã bảo vệ để kiểm tra cảnh báo/chặn vượt chỉ tiêu.

## Module và luồng nghiệp vụ

| Module | Code chính |
|---|---|
| 1 Tài khoản, đăng nhập, phân quyền, bộ môn | AccountController, TaiKhoanController, BoMonController, AuthorizeRoleAttribute |
| 2 Đề tài, tìm kiếm, lọc, sắp xếp, phân trang | DeTaiController, DeTaiFormViewModel, DeTaiIndexViewModel |
| 3 Sinh viên, hồ sơ cá nhân, nộp/hủy/theo dõi | SinhVienController, HoSoCaNhanController, HoSoSinhVienController, HoSoSinhVienService |
| 4 Tiếp nhận, xét duyệt, quản lý trạng thái | HoSoDangKyDeTaiController, TrangThaiHoSo |
| 5 Lịch, kết quả, dashboard và 10 loại thống kê | LichBaoVeDeCuongController, KetQuaGiaoDeTaiController, ThongKeController |

Luồng: Chờ duyệt → Đạt xét duyệt → Chờ bảo vệ đề cương → Đã bảo vệ đề cương → Được giao/Không được giao. Nhánh từ chối và hủy giữ lại lịch sử. Quyền kiểm tra tại Controller, sinh viên chỉ đọc/sửa dữ liệu chính chủ. LINQ thực hiện lọc, phân trang và kiểm tra nghiệp vụ trên SQL Server.

Các thao tác nộp/hủy, xét duyệt, lập/sửa/hủy/hoàn thành lịch và ghi nhận kết quả dùng transaction; index chống hai hồ sơ đang xử lý của cùng sinh viên/đề tài và hai lịch hiệu lực của cùng hồ sơ. Kiểm tra trùng lịch dùng điều kiện `lich.BatDau < KetThucMoi && lich.KetThuc > BatDauMoi` theo sinh viên, giảng viên và phòng. Ghi nhận kết quả kiểm tra chỉ tiêu trong transaction, không xóa hồ sơ còn lại.

## Kiểm thử lại

Trợ lý nghiên cứu hiện nằm trong khung chat mini góc phải trên các trang. Các câu hỏi thường gặp và danh sách đề tài được tra cứu trực tiếp, không cần chờ mô hình AI. Xem `docs/CHATBOT.md` về phạm vi trả lời, API Python và cách kiểm thử.

Kiểm tra giao diện và các trang theo ba vai trò trên ứng dụng đang chạy (chỉ đăng nhập và đọc, không thay đổi dữ liệu nghiệp vụ):

```powershell
pwsh -File .\scripts\Verify-UI.ps1 -BaseUrl http://localhost:5255
```

Kết quả hoàn thiện giao diện ngày 05/11/2026: xem `docs/UI-Verification-2026-11-05.md`. Script dùng tài khoản mẫu, nên cần dữ liệu demo còn các tài khoản tương ứng.

Xem `docs/KIEM-THU.md`. Script `scripts/Verify-App.ps1` thao tác dữ liệu thực qua HTTP; chỉ chạy trên database QA mới, không chạy trên dữ liệu dùng để bảo vệ. Kết quả máy đọc nằm trong `artifacts/verification.json` sau khi chạy; bản ghi kết quả bàn giao nằm trong `docs/verification.json`.

## Thông tin nhóm còn cần xác nhận

Người dùng đã chọn tên project Nhóm 4. Chưa có mã lớp và danh sách phân công 5 thành viên được xác nhận. `docs/PHAN-CONG.md` để các mục này trống; các thông tin tác giả mã nguồn kế thừa được giữ nguyên để đối chiếu, không coi đó là xác nhận đóng góp cho bản xây dựng lại. Cần nhóm cập nhật đúng người thực hiện, mã sinh viên và Git commit thực tế trước khi nộp. Không tự tạo lịch sử GitHub, báo cáo cá nhân hoặc video bảo vệ.
