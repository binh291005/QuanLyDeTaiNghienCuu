# Chatbot mini nghiên cứu

## Cập nhật 27/11/2026 (thay thế mô tả luồng trả lời cũ bên dưới)

- Giữ mô hình `llama3.2:1b` theo lựa chọn người dùng. Không tải mô hình mới.
- Tra cứu trạng thái dùng SQL trực tiếp: Đã đóng, Chưa mở, Tạm dừng, đang nhận hồ sơ, hết hạn. Đã đóng là giá trị trạng thái; hết hạn là điều kiện ngày, không được đánh đồng. Kết quả hiển thị cả trạng thái từng đề tài.
- Câu hỏi nối tiếp dùng câu hỏi người dùng gần nhất; trạng thái nêu rõ ở câu hỏi mới thay thế trạng thái cũ. Câu hỏi nhiều trạng thái chuyển sang mô hình để diễn giải.
- Câu hỏi mở gửi mô hình với quy trình và dữ liệu SQL, kèm hội thoại gần đây. API Python 0.5.0 giữ nguyên các nguồn website gửi, không lọc bỏ quy trình và không trộn kho RAG lịch sử vào nguồn website. Chế độ RAG chỉ áp dụng cho client không gửi nguồn.
- Client xác minh `context_policy=provided-sources-only-v1` tại `/health` và kiểm tra tên/nội dung nguồn phản hồi. API cũ bị từ chối để tránh âm thầm dùng sai dữ liệu sau restart.
- Đổi phiên bản khóa sessionStorage để loại hội thoại cũ có câu trả lời sai sau khi tải giao diện mới.
- Đã đồng bộ `AiBackend/api.py` với `E:/Project/PycharmProjects/RAG/projectNET/rag_chroma/api.py`, có sao lưu file ngoài workspace. Tiến trình Python đang chạy cần Ctrl+C và chạy lại để nạp file; không tự dừng tiến trình của người dùng.
- Kiểm chứng: build 0 lỗi/0 cảnh báo; 5 kiểm thử Python dùng mô hình giả lập đạt (hợp đồng API và chọn nguồn, không chứng minh độ chính xác LLM); `scripts/Verify-ChatStates.ps1` đối chiếu SQL qua HTTP đạt: 4 Đã đóng, 3 Chưa mở, 3 Tạm dừng, cả câu hỏi nối tiếp và lịch sử trước đó hỏi đang mở. Số lượng phụ thuộc dữ liệu hiện tại.

Sau khi cập nhật, dừng/chạy lại website trong Visual Studio và API Python bằng lệnh cũ. Kiểm tra `http://127.0.0.1:8000/health` hiển thị `version: 0.5.0` và `context_policy` như trên. Các lỗi được chứng minh ở lượt này là sai nhánh lọc trạng thái và sai cách chọn nguồn, không phải việc khởi động lại tự làm mô hình quên dữ liệu SQL.

Kiểm thử trạng thái với website đang chạy:

```powershell
pwsh -File .\scripts\Verify-ChatStates.ps1 -BaseUrl http://localhost:5255
```

Các mốc và mô tả sau đây là bản ghi của phiên bản cũ, không mô tả cơ chế 0.5.0.

## Giao diện

Khung chat được gắn trong layout chung, góc dưới bên phải, giữ tông Academic Navy. Người chưa đăng nhập thấy lời mời đăng nhập; tài khoản đã đăng nhập gửi câu hỏi qua POST JSON mà không tải lại trang. Menu Trợ lý AI mở khung chat. Đường dẫn cũ `/TroLyAI` chuyển về danh sách đề tài với chat mở.

Có câu hỏi gợi ý, Enter gửi, Shift+Enter xuống dòng, trạng thái chờ, nút dừng yêu cầu, thu gọn, xóa trò chuyện và liên kết mở đề tài. Hội thoại tối đa 16 tin nhắn được giữ trong sessionStorage theo tài khoản và tab, không gửi lịch sử sang mô hình. Chuyển sang tài khoản khác hoặc khách xóa hội thoại của tài khoản trước. Các câu hỏi hiện được xử lý độc lập, chưa hỗ trợ suy luận theo hội thoại nhiều lượt.

## Tốc độ và nguồn trả lời

`ResearchChatService` trả lời trực tiếp các nhóm câu hỏi về đăng ký, hủy hồ sơ, quy trình, lịch bảo vệ và trạng thái; tìm đề tài theo từ khóa trên tên/lĩnh vực/bộ môn. Nhánh “đang mở” kiểm tra thời gian đăng ký, trạng thái và số hồ sơ đã được giao so với chỉ tiêu. Danh sách được truy vấn mới, không cache câu trả lời để tránh dùng thông tin hết hạn. Hiển thị tối đa 5 đề tài và liên kết chi tiết.

Đây là nhánh tra cứu và hướng dẫn theo quy tắc, không phải sinh câu trả lời tự do bằng LLM. Tìm kiếm hiện là đối chiếu từ khóa đơn giản, không phải tư vấn cá nhân hóa theo hồ sơ/điểm của người đang đăng nhập.

API Python đang chạy ở cổng 8000 được kiểm tra ngày 05/11/2026: schema của POST `/api/chat` chỉ có `question`, không có `sources`. Vì vậy không tiếp tục gửi câu hỏi NCKH vào endpoint RAG lịch sử này. Trường dữ liệu gửi thêm từ .NET chưa đảm bảo được Python sử dụng.

Trước khi dùng nhánh AI mở rộng, client đọc OpenAPI của `/api/chat` để xác nhận hỗ trợ `sources` và cache khả năng này 1 phút. Nếu chưa hỗ trợ, trợ lý nêu phạm vi hỗ trợ và gợi ý câu hỏi. Nhánh tra cứu trực tiếp vẫn hoạt động khi Python tắt. Phản hồi mô hình chỉ được chấp nhận khi có câu trả lời và nguồn thuộc bộ nguồn đã gửi. Hiện nhánh mô hình chỉ cung cấp quy tắc nghiệp vụ chung; dữ liệu đề tài được xử lý ở nhánh tra cứu trực tiếp.

Muốn dùng AI sinh câu trả lời tự do, cần cập nhật chính backend Python: nhận `sources`, dùng nội dung NCKH làm ngữ cảnh, trả nguồn tương ứng, và không truy xuất kho lịch sử cho câu hỏi của website này. Mã Python không nằm trong workspace nên lượt này không sửa tiến trình Python đang chạy.

Thời gian chờ mô hình được cấu hình qua `AiService:TimeoutSeconds` (mặc định 40 giây, giới hạn 5–120); phía giao diện dừng sau 45 giây. Kiểm tra hợp đồng OpenAPI có timeout riêng 3 giây. Đây là giới hạn chờ, không phải cam kết tốc độ suy luận. Nút Dừng hủy HTTP request, không cam kết mô hình bên Python giải phóng tài nguyên nếu Python chưa xử lý hủy.

## Xác minh ngày 05/11/2026

- Build .NET thành công: 0 lỗi, 0 cảnh báo; hai file JavaScript qua `node --check`.
- `scripts/Verify-Chat.ps1`: widget trong layout; 5 phản hồi; 3 trường hợp câu hỏi không hợp lệ trả 400; thiếu CSRF trả 400; đường dẫn cũ mở widget.
- Lượt đo cuối trên localhost: cách đăng ký 44 ms, hủy hồ sơ 7 ms, đề tài đang mở 33 ms, IoT 5 ms; câu hỏi ngoài phạm vi 58 ms (gồm kiểm tra hợp đồng Python). Các số này là thời gian HTTP của lần đo cục bộ, không đại diện tốc độ LLM hay tải đồng thời.
- Trình duyệt: gửi bằng Enter, chọn gợi ý, gửi liên tiếp, thu gọn/mở lại, giữ tin nhắn khi đổi trang; không có lỗi console trong lượt kiểm tra.
- Khung chat vừa màn hình, không gây tràn ngang ở 375, 768, 1024, 1440px; kiểm tra hình ảnh thêm ở 390px.
- Ảnh: `artifacts/ui/chat-desktop.jpg`, `artifacts/ui/chat-mobile.jpg`.
- Chạy trên cổng riêng 5266; dừng tiến trình kiểm thử sau khi hoàn thành.

Chạy lại với website đang mở (chỉ đăng nhập/đọc/tra cứu, không sửa dữ liệu nghiệp vụ):

```powershell
pwsh -File .\scripts\Verify-Chat.ps1 -BaseUrl http://localhost:5255
```

Script mặc định dùng admin mẫu trong README. Nếu tài khoản mẫu đã đổi, truyền `-Username`, `-Password`, `-Role` của tài khoản kiểm thử hợp lệ. Không ghi mật khẩu thực vào mã nguồn.
