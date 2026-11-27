# Blueprint UX/UI — Hệ thống quản lý đề tài NCKH

> Phạm vi: thiết kế cho ứng dụng ASP.NET Core MVC .NET 10 hiện có. Routes, Controller, ViewModel, phân quyền và dữ liệu EF Core hiện hữu là nguồn sự thật; nội dung dưới đây không tự tạo quy tắc nghiệp vụ hoặc thông tin trường/đơn vị.

## PHẦN 1 — Người dùng, nhu cầu và mục tiêu UX/UI

| Nhóm | Nhu cầu chính | Rủi ro UX cần giảm | Chỉ số trải nghiệm |
|---|---|---|---|
| Sinh viên | Tìm đề tài phù hợp, hiểu điều kiện, nộp đúng, biết hồ sơ đang ở đâu | Điều kiện mơ hồ; gửi trùng; không biết bước tiếp theo | Tìm được đề tài; hoàn tất nộp; theo dõi trạng thái mà không cần hỏi hỗ trợ |
| Giảng viên phụ trách | Duyệt hồ sơ, lên lịch và ghi nhận kết quả theo quy trình | Danh sách dài; thao tác nhầm trạng thái; trùng lịch | Thời gian xử lý mỗi hồ sơ; số lỗi nghiệp vụ; hồ sơ quá hạn chưa xử lý |
| Admin | Quản lý tài khoản, bộ môn và dữ liệu được phân quyền | Nhồi mọi tác vụ vào dashboard; xóa nhầm; thiếu phản hồi validation | Hoàn tất CRUD; tìm bản ghi; xác nhận thao tác nguy hiểm |

Nguyên tắc xuyên suốt: ưu tiên tác vụ theo vai trò, trình bày trạng thái bằng **nhãn chữ + màu + biểu tượng khi phù hợp**, đặt điều kiện/hạn đăng ký gần nút hành động, xác nhận thao tác khó hoàn tác, cung cấp focus/keyboard, thiết kế mobile trước cho form và bảng. Không hiển thị dữ liệu hồ sơ riêng tư cho người không có quyền.

## PHẦN 2 — Ba concept tổng thể

1. **Academic Workspace (đề xuất chọn):** nền sáng ấm, navy cho khung tin cậy, xanh rêu cho hành động nghiên cứu, điểm nhấn xanh lá dịu. Public discovery và workspace nội bộ dùng chung typography/token nhưng khác mật độ thông tin. Cân bằng học thuật và thao tác nghiệp vụ.
2. **Research Journal:** bố cục biên tập kiểu tạp chí, serif cho tiêu đề, hình minh họa nghiên cứu. Tạo cá tính nhưng khó duy trì đồng nhất trong CRUD/dashboard, tiêu đề dài dễ chiếm chỗ.
3. **Institutional Control Center:** navy/blue, sidebar dày đặc, bảng và thống kê nổi bật. Hiệu quả cho quản trị, nhưng trang tìm đề tài sinh viên dễ có cảm giác quá nặng và hành chính.

**Chọn Academic Workspace**: giữ cảm giác đáng tin cậy nhưng không biến hệ thống thành trang quảng bá; có thể mở rộng từ danh sách đề tài tới công cụ nội bộ. Dùng sidebar chỉ cho workspace quản trị; header gọn cho sinh viên.

## PHẦN 3 — Bảng màu và Typography

### Năm bảng màu

| Token | A. Academic Forest (chọn) | B. Navy Campus | C. Indigo Lab | D. Slate & Teal | E. Blue Paper |
|---|---|---|---|---|---|
| Primary | `#1F5C4A` | `#174A7E` | `#4338A8` | `#176B68` | `#245B9E` |
| Secondary | `#17324D` | `#102A43` | `#24345B` | `#203B4A` | `#183B5B` |
| Accent | `#C58A3A` | `#D49A42` | `#D89053` | `#C28B45` | `#C3833A` |
| Background | `#F5F7F4` | `#F4F7FA` | `#F6F6FB` | `#F3F7F6` | `#F4F7FB` |
| Surface | `#FFFFFF` | `#FFFFFF` | `#FFFFFF` | `#FFFFFF` | `#FFFFFF` |
| Primary text | `#17251F` | `#172635` | `#1E2438` | `#172A2A` | `#17283A` |
| Secondary text | `#53665D` | `#55697A` | `#596177` | `#536966` | `#566A7D` |
| Border | `#DCE5DE` | `#DCE5EC` | `#E1E2ED` | `#DCE7E5` | `#DCE5EF` |
| Success | `#237A4B` | `#237A4B` | `#237A4B` | `#237A4B` | `#237A4B` |
| Warning | `#8A4B08` | `#8A4B08` | `#8A4B08` | `#8A4B08` | `#8A4B08` |
| Danger | `#B42318` | `#B42318` | `#B42318` | `#B42318` | `#B42318` |
| CTA chính | `#1F5C4A` | `#174A7E` | `#4338A8` | `#176B68` | `#245B9E` |

Nhãn trạng thái dùng token có nền nhạt và chữ đậm đủ tương phản: Đang mở/Đạt xét duyệt `#237A4B`; Chờ duyệt `#8A4B08`; Tạm dừng `#8A4B08`; Không đạt `#B42318`; Đã đóng `#53665D`; Đã hủy nền `#FDECEC`, chữ `#8E3434`. Trạng thái phải luôn có chữ, không chỉ có màu.

### Năm bộ typography

Kích thước theo thứ tự desktop H1/H2/H3; mobile H1/H2/H3; body desktop/mobile. Line-height body 1.55–1.65.

| Bộ | Heading / Body / Button | Cỡ desktop | Cỡ mobile | Weight / line-height | Lý do |
|---|---|---|---|---|---|
| A (chọn) | Be Vietnam Pro / Be Vietnam Pro / Be Vietnam Pro | 40/30/22px | 32/25/20px | 400–700; heading 700–750; 1.2 heading, 1.6 body | Hỗ trợ dấu tiếng Việt tốt, hiện đại, nhất quán |
| B | Inter / Inter / Inter | 40/30/22px | 32/25/20px | 400–700; 1.2/1.6 | Gọn và rõ trên bảng dashboard; kiểm tra render tiếng Việt trên môi trường |
| C | Roboto / Roboto / Roboto | 40/30/22px | 32/25/20px | 400–700; 1.25/1.6 | Phổ biến, thân thiện, fallback rộng |
| D | Noto Sans / Noto Sans / Noto Sans | 40/30/22px | 32/25/20px | 400–700; 1.25/1.65 | Coverage tiếng Việt tốt, đọc nội dung dài |
| E | Be Vietnam Pro / Noto Sans / Be Vietnam Pro | 42/30/22px | 32/25/20px | heading 700; body 400–600; 1.2/1.65 | Heading có cá tính, thân bài tối ưu độ rõ |

Dùng font button 600, không dùng chữ in hoa toàn bộ hoặc tracking dày. Cỡ tối thiểu 14px cho nội dung, chú thích không dưới 12px. **Chọn A** để giảm thay đổi so với font hiện có và bảo đảm giao diện tiếng Việt; khai báo fallback `system-ui, sans-serif`, chỉ tải một lần và kiểm tra khi offline.

## PHẦN 4 — Năm Hero Banner

| Concept | Nội dung và bố cục | Visual / chuyển động | Mobile / lý do |
|---|---|---|---|
| 1. Bắt đầu hành trình (chọn) | H1 “Khám phá đề tài nghiên cứu — bắt đầu hành trình học thuật của bạn”; subheadline nói rõ tìm, nộp và theo dõi; CTA “Khám phá đề tài”, phụ “Hướng dẫn đăng ký”; trái chữ, phải minh họa | Sơ đồ kết nối đề tài → hồ sơ → bảo vệ bằng SVG; không tự chạy hoặc chỉ chuyển động nhẹ | Chuyển thành một cột, visual dưới CTA; hiểu ngay giá trị và hành động |
| 2. Bản đồ nghiên cứu | H1 “Tìm hướng nghiên cứu phù hợp với bạn”; CTA “Tìm đề tài”; phụ “Xem quy trình”; bố cục bản đồ lĩnh vực | Các nhánh lĩnh vực minh họa, không giả dữ liệu | Ẩn nhánh phụ, giữ headline và CTA; phù hợp khám phá |
| 3. Từ ý tưởng đến đề cương | H1 “Mỗi đề tài là một câu hỏi đáng khám phá”; CTA “Xem đề tài đang mở”; phụ “Theo dõi hồ sơ”; bố cục typographic | Timeline 3 bước, không mô phỏng tiến độ thật | Timeline xếp dọc; phù hợp chất học thuật |
| 4. Cửa sổ cơ hội | H1 “Chọn đề tài, nắm rõ hạn đăng ký”; CTA “Lọc theo hạn”; phụ “Tìm hiểu cách đăng ký”; nội dung nhấn điều kiện | Lịch tĩnh/illustration; không hiển thị ngày giả | Hình minh họa ẩn hoặc xuống dưới; tăng rõ hạn nhưng cần dữ liệu thật mới nêu con số |
| 5. Không gian học thuật | H1 “Kết nối câu hỏi của bạn với nghiên cứu”; CTA “Khám phá đề tài”; phụ “Đăng nhập”; chia đôi | Hình khối trừu tượng/svg, không ảnh stock doanh nghiệp | Bố cục dọc và font 30–32px; giàu nhận diện nhưng ít trực diện hơn |

Chọn concept 1: nội dung xác định rõ hệ thống quản lý/đăng ký, hành động chính và cách theo dõi; hình ảnh biểu diễn quy trình chứ không quảng cáo dịch vụ. Chuyển động tuân `prefers-reduced-motion`.

## PHẦN 5 — Trang chủ từ Header tới Footer

Trang khám phá hiện có dữ liệu/filter ở `DeTai/Index`; đây là trang mặc định hiện tại. Dùng trang này làm discovery landing có dữ liệu thật thay vì tạo danh sách giả. `Home/Index` hiện là placeholder; nếu được dùng làm route công khai, dùng cùng ViewModel/Controller thực sau khi xác định route, không đưa dữ liệu cứng.

1. **Header / Navigation** — Mục tiêu: nhận diện nhanh và đi đúng vai trò. Logo/tên trung tính “Không gian nghiên cứu”; Sinh viên: Đề tài, Hồ sơ của tôi, Hồ sơ cá nhân; Giảng viên: Đề tài, Xét duyệt, Lịch bảo vệ, Kết quả, Thống kê; Admin: Tài khoản, Bộ môn, các module được cấp quyền. Desktop header sticky, mobile menu gọn; hiện có session role nên điều hướng dựa role hiện hữu, không thay thế kiểm tra quyền ở Controller. Focus, tên accessible, active link và skip link.
2. **Hero** — H1 theo concept 1; mô tả tìm kiếm, đăng ký trực tuyến, theo dõi xét duyệt và lịch. Visual SVG trang trí; CTA trỏ anchor danh sách và hướng dẫn. Mobile một cột. Một H1, không dùng ảnh nền nặng.
3. **Tìm kiếm đề tài** — Form GET hiện hỗ trợ tên đề tài/bộ môn, bộ môn, lĩnh vực, trạng thái, ĐTB, còn hạn, sort và paging. Đặt ô tìm + submit nổi bật; bộ lọc nâng cao collapse; chip/summary điều kiện đang áp dụng và xóa bộ lọc. Giữ query khi phân trang (`_Pager`/route values). Không auto-submit khi thay đổi select để tránh mất cơ hội rà soát; nhãn luôn gắn input, mobile chỉ mở filter phụ theo thao tác.
4. **Đề tài đang mở** — Grid card phân cấp thông tin + tùy chọn compact list. Ưu tiên trạng thái, tên, bộ môn/lĩnh vực, điều kiện ĐTB, nhóm tối đa, hạn đăng ký; nút xem chi tiết và chỉ hiện Đăng ký khi `IsRegistrationOpenNow` và quy tắc server cho phép. Mẫu bố cục khác: (a) featured + grid; (b) sidebar filters + list; (c) grid 2/3 cột; (d) list so sánh; (e) segmented grid/list. Mobile thành list 1 cột, CTA full-width; không dùng màu làm trạng thái duy nhất.
5. **Quy trình đăng ký** — Stepper 7 bước: đăng nhập → hoàn thiện hồ sơ → chọn đề tài → nộp → theo dõi xét duyệt → xem lịch bảo vệ → xem kết quả. Gắn liên kết tới route hiện hữu; lịch/kết quả của sinh viên hiển thị từ hồ sơ chính chủ khi đã có dữ liệu. Mobile timeline dọc; không tuyên bố thời hạn/thủ tục chưa có trong quy định.
6. **Hồ sơ của tôi** — Chỉ truy vấn/hiển thị bằng route và dữ liệu tài khoản hiện hành. Chưa đăng nhập: CTA Login; đăng nhập chưa có hồ sơ: empty-state + link đề tài; có hồ sơ: ngày nộp, trạng thái, nhận xét nếu ViewModel/Controller cho phép, lịch và kết quả nếu có. Không render từ dữ liệu người khác.
7. **Hướng dẫn / FAQ** — Accordion bàn phím truy cập được, trả lời dựa nghiệp vụ xác nhận: chỉ nộp khi đang mở, đã bắt đầu và chưa hết hạn; nộp cần đăng nhập; một hồ sơ đang xử lý/đề tài không được trùng; chỉ Chờ duyệt được xét; chỉ Đạt xét duyệt mới có lịch; chỉ đã bảo vệ đề cương mới ghi kết quả. Các câu về lịch cụ thể/hủy hồ sơ phải trỏ tới quy định và quyền thực tế, không suy đoán.
8. **Footer** — Tên hệ thống và link route thật (đề tài, hồ sơ/đăng nhập, hướng dẫn); chỉ thêm đơn vị/liên hệ khi được cung cấp; năm dùng `DateTime.Now.Year`. Mobile xếp dọc; không tạo địa chỉ/điện thoại.

## PHẦN 6 — Màn hình Sinh viên

| Màn hình | Mục tiêu / dữ liệu / CTA | Desktop → mobile; form / trạng thái | Quyền, wireframe, Razor |
|---|---|---|---|
| Đăng nhập (`Account/Login`) | Xác thực theo ViewModel hiện có; vai trò, tên đăng nhập, mật khẩu, ReturnUrl; CTA đăng nhập | Khung đơn giữa trang → full-width; validation tại trường và summary, loading/disabled khi submit; error không tiết lộ dữ liệu nhạy cảm | Chỉ gửi POST theo anti-forgery hiện hữu. Wireframe: brand → tiêu đề → form → hỗ trợ. Razor Tag Helpers, validation partial hiện có |
| Hồ sơ cá nhân (`HoSoCaNhan/Index`, `Edit`) | Xem/sửa thông tin của tài khoản hiện tại; CTA cập nhật | Hai cột thông tin/nhãn → một cột; required/format theo DataAnnotation; success/error | Controller xác định chính chủ. Không hiển thị mật khẩu. Wireframe: tiêu đề → thông tin → nút sửa. Giữ ViewModel hiện tại |
| Danh sách đề tài (`DeTai/Index`) | Tìm/lọc/sort/paging theo query hiện có; CTA chi tiết/đăng ký | Grid 3→2→1 cột; filter nâng cao collapse; empty/error/loading phù hợp | Đề tài chưa đủ điều kiện không có CTA nộp; query giữ khi paging. Razor model `DeTaiIndexViewModel` |
| Chi tiết đề tài (`DeTai/Details`) | Hiểu mô tả, bộ môn, lĩnh vực, điều kiện, hạn, số nhóm, trạng thái | Nội dung chính + panel điều kiện desktop; panel xếp dọc mobile; CTA đăng ký chỉ theo điều kiện | Không hứa chỗ/đạt điều kiện nếu server không xác nhận. `DeTai` model hiện tại |
| Nộp hồ sơ (`HoSoSinhVien/Create`) | Xem lại đề tài, điền form `NopHoSoViewModel`, nộp | Nội dung đề tài và form; mobile form một cột; validation, confirm trước gửi, chống double-submit | Sinh viên đăng nhập; kiểm tra server vẫn bắt buộc. Wireframe: đề tài → checklist điều kiện → form → xác nhận. Không đổi service/controller |
| Hồ sơ đã nộp (`HoSoSinhVien/Index`) | Xem hồ sơ của mình, lọc status, chuyển trang | Bảng desktop → card/scroll hợp lý mobile; empty-state CTA đề tài | Query `Own()` giới hạn chính chủ. Không có dữ liệu giả. Model `HoSoIndexViewModel` |
| Chi tiết/theo dõi (`HoSoSinhVien/Details`) | Timeline trạng thái, nhận xét được phép, lịch và kết quả liên quan | Summary trên cùng, timeline rồi metadata; mobile timeline dọc | Chỉ hồ sơ chính chủ; hủy chỉ khi Controller/service cho phép và trạng thái phù hợp, xác nhận modal. Dùng `HoSoDangKyDeTai` hiện có |
| Lịch bảo vệ | Hiện chưa có route lịch riêng phía sinh viên; lịch nằm trong quan hệ ở trang chi tiết hồ sơ | Đề xuất lịch agenda/calendar read-only, gắn hồ sơ chính chủ, responsive list | Không tạo Action/route mới khi chưa có đặc tả; hướng triển khai khả thi là liên kết `HoSoSinhVien/Details` tới lịch đã include. Nêu trạng thái chưa hỗ trợ riêng |
| Kết quả giao đề tài | Hiện chưa có route kết quả riêng phía sinh viên; quan hệ kết quả có trong chi tiết hồ sơ | Kết quả chỉ hiển thị khi đã bảo vệ và được công bố; empty/pending khác nhau | Không lộ kết quả hồ sơ khác. Dùng dữ liệu hồ sơ chính chủ; nếu cần màn riêng phải bổ sung controller/authorization sau khi được duyệt |

Mỗi màn hình cần có title + một H1, focus rõ, Error summary, trạng thái đang tải khi có async submit và empty state có bước tiếp theo. Không thêm validation phía client thay thế validation server.

## PHẦN 7 — Dashboard Giảng viên và Admin

### Giảng viên

Workspace dùng sidebar có nhóm “Đề tài”, “Hồ sơ”, “Lịch bảo vệ”, “Kết quả”, “Thống kê”; topbar tài khoản/thông báo nghiệp vụ nếu có; breadcrumb; nội dung giới hạn chiều rộng. Dashboard `ThongKe/Dashboard` dùng chỉ số thật sẵn có: tổng đề tài, đang mở, chờ duyệt, đạt xét duyệt, lịch sắp tới, được giao. Liên kết mỗi widget tới danh sách xử lý; không biến dashboard thành trang CRUD.

Bảng xét duyệt: tên sinh viên, đề tài/bộ môn, ngày nộp, trạng thái, action xem chi tiết. Tìm kiếm/lọc/sort/paging theo tham số của `HoSoDangKyDeTai/Index`; filter không tự submit; badge có chữ; CTA duyệt/từ chối chỉ khi Chờ duyệt. Modal xác nhận có tên hồ sơ, lý do/nhận xét theo ViewModel, nút hủy/tiếp tục. Conflict/không hợp lệ giải thích cách khôi phục; không cho ép trạng thái bằng client. Lịch bảo vệ chỉ tạo với hồ sơ đạt xét duyệt; tránh trùng bằng validation server hiện hữu; kết quả chỉ khi hồ sơ đã bảo vệ.

### Admin

Tách các trang module: Tài khoản, Bộ môn, Sinh viên (nếu được phân quyền), Đề tài, thống kê. Dashboard là điểm tổng hợp/shortcut, không chứa toàn bộ form. Data table có tìm/lọc/phân trang, badge, thêm/sửa/xem; xóa dùng confirm nêu tác động; validation nằm cạnh trường; empty/error state chỉ ra CTA khả dụng. Giữ permission attributes/controller check; ẩn link theo role chỉ hỗ trợ UX.

### Layout workspace

Desktop sidebar cố định/thu gọn theo breakpoint; laptop có thể collapse; tablet off-canvas có nút mở rõ aria; mobile một cột, bảng thành card hoặc scroll có nhãn. Topbar không quá 2 tầng; breadcrumb có `aria-label`. Chỉ đưa thống kê mà ViewModel/Controller trả về.

## PHẦN 8 — Design System / component

| Component | Chức năng / cấu trúc | Trạng thái, responsive và accessibility |
|---|---|---|
| Header / Sidebar | Logo, điều hướng theo vai trò; nhóm link | Active + `aria-current`; keyboard; sidebar mobile off-canvas |
| Breadcrumb | Định vị route | Landmark riêng, link theo cấp, trang hiện tại text |
| Button | Primary, secondary, danger, text | Hover/focus/active/disabled/loading; icon có accessible label; vùng chạm ≥44px |
| Input / Select / Textarea | Nhãn, control, help/error | Label programmatic; `aria-describedby`; validation textual; focus nhìn thấy |
| Search / Advanced Filter | Keyword và filter tùy chọn | GET, giữ query/page state; mobile disclosure với `aria-expanded`; clear có nhãn |
| Research Topic Card | Tên, bộ môn/lĩnh vực, điều kiện, hạn, status, action | Title link, badge có text; CTA điều kiện rõ; một cột trên mobile |
| Data Table | Danh sách có header, sort, actions | `<table>` semantic; responsive scroll/card; sort trạng thái; không dựa màu |
| Pagination | Trang hiện tại, tổng trang, prev/next | Giữ filters/sort; `aria-label`, trạng thái disabled; target đủ lớn |
| Status Badge | Nhận diện trạng thái hồ sơ/đề tài | Palette nhất quán + text; không chỉ icon/màu |
| Modal / Confirm | Xác nhận thao tác nhạy cảm | Focus trap, Escape/close, focus return; tiêu đề và hậu quả rõ; mobile full-width |
| Toast | Phản hồi thành công/thất bại | role status/alert phù hợp; không tự biến mất quá nhanh; vẫn có thông báo inline |
| Empty State | Không có bản ghi | Giải thích đúng ngữ cảnh + CTA hợp quyền; không giả số liệu |
| Loading Skeleton | Mô phỏng vùng đang tải | `aria-busy`, chỉ dùng khi async thật; giảm chuyển động |
| Validation Message | Lỗi gắn field + summary | Mô tả cách sửa; focus tới summary khi submit lỗi |
| Stepper/Timeline | Quy trình / tiến độ hồ sơ | Bước hiện tại được đọc bằng text và semantic; mobile dọc |
| Statistic Card / Dashboard Widget | Chỉ số và liên kết tác vụ | Tên + số + định nghĩa; không chỉ màu; keyboard link rõ |

Token chọn: `--color-primary #1F5C4A`, `--color-navy #17324D`, `--color-accent #C58A3A`, `--color-bg #F5F7F4`, `--color-surface #FFFFFF`, `--color-text #17251F`, `--color-muted #53665D`, `--color-border #DCE5DE`; radius 10/16px; shadow thấp; focus ring 3px tương phản. Đo contrast thực tế theo WCAG 2.2 AA cho cặp foreground/background trước phát hành.

## PHẦN 9 — Sitemap, điều hướng và wireframe

```text
Công khai
└── Đề tài / khám phá (DeTai/Index)
	└── Chi tiết đề tài (DeTai/Details)
		└── Đăng nhập nếu cần (Account/Login)
			└── Nộp hồ sơ (HoSoSinhVien/Create)

Sinh viên [đăng nhập + kiểm tra server]
├── Hồ sơ cá nhân (HoSoCaNhan/Index → Edit)
├── Hồ sơ của tôi (HoSoSinhVien/Index)
│   └── Chi tiết / timeline / lịch / kết quả (HoSoSinhVien/Details)
└── Đề tài → chi tiết → nộp

Giảng viên [role check]
├── Dashboard / thống kê (ThongKe/Dashboard, Index)
├── Đề tài (DeTai)
├── Xét duyệt (HoSoDangKyDeTai/Index → Details → Review)
├── Lịch bảo vệ (LichBaoVeDeCuong/Index → Create/Edit)
└── Kết quả (KetQuaGiaoDeTai/Index → Create)

Admin [role check]
├── Dashboard theo quyền
├── Tài khoản (TaiKhoan)
├── Bộ môn (BoMon)
├── Sinh viên (SinhVien)
└── Đề tài / các danh sách được phân quyền
```

Wireframe discovery desktop: `Header → Breadcrumb/page context → Hero 7/5 (message/illustration) → Discovery summary → Search/filter → Results count/sort → Topic grid/list → Pagination → Stepper → My application state → FAQ → Footer`. Mobile: `Header/menu → Hero text → CTA → Search → Filter disclosure → topic cards one-column → pagination → timeline → application prompt → FAQ → footer`.

Wireframe staff: `Sidebar | Topbar → Breadcrumb → H1 + primary action → KPI row → filter panel → data table → pagination`; detail `Breadcrumb → status/identity → student + topic summary → timeline/evidence → actions only legal for current state → feedback`. Student details `Back link → title/status → next-step notice → timeline → review/date/result if authorized → allowed actions`.

## PHẦN 10 — Hướng dẫn triển khai trong MVC .NET 10

1. Giữ `_Layout.cshtml` làm shell; thêm nav tới Action có thật, theo role, nhưng tuyệt đối giữ `[AuthorizeRole]`/Controller validation. Breadcrumb dùng route hiện tại, `ViewData["Title"]`; SEO chỉ trang công khai.
2. `Views/DeTai/Index.cshtml` là trang discovery hiện có và có `DeTaiIndexViewModel`; dùng Razor Tag Helpers cho GET filters, sort, paging. `Views/Home/Index.cshtml` hiện placeholder và `HomeController` không cung cấp danh sách; không gắn dữ liệu mẫu. Không đổi route mặc định nếu chưa xác nhận yêu cầu.
3. Mỗi trang giữ ViewModel hiện hữu; nếu cần thêm dữ liệu thì đề xuất thay đổi controller/VM riêng, không dùng ViewBag để giả domain data. Không đổi Entity/DbContext/database trong phạm vi visual redesign.
4. Token/component CSS tập trung `wwwroot/css/site.css` hoặc stylesheet module hiện có; tránh CSS/JS inline. Dùng Bootstrap hiện có, không thêm CDN/thư viện mới. JavaScript `site.js` chỉ cho disclosure, confirm/loading và hỗ trợ reduced-motion; không implement authorization.
5. Dùng `_ValidationScriptsPartial.cshtml` và anti-forgery như các POST hiện có. Server-side ModelState/service là kết luận cuối cùng; xử lý conflict nghiệp vụ bằng thông báo dễ hiểu.
6. Không tạo route giả cho lịch/kết quả riêng sinh viên; hiển thị quan hệ dữ liệu trong chi tiết hồ sơ hoặc thiết kế route mới sau khi bổ sung yêu cầu, controller và policy.
7. Title/meta description và canonical/indexing chỉ cho trang công khai; hồ sơ, tài khoản, dashboard cần `noindex`/không đưa dữ liệu cá nhân vào meta.

Ảnh hưởng: đổi Layout/CSS tác động toàn bộ module; kiểm tra toàn bộ forms, tables, alert và dialog trước khi phát hành. Đổi view chỉ nên đổi markup/classes, giữ names, asp-for, route, validation, hidden concurrency/version fields và anti-forgery.

## PHẦN 11 — Checklist

- **Responsive:** 1440/1024/768/390/375px; không tràn ngang ngoài bảng có chủ đích; menu, filter, modal, table dùng được touch.
- **A11y:** một H1; thứ bậc heading; skip link; landmarks; keyboard-only; focus visible/return; label/error; contrast WCAG 2.2 AA; trạng thái không chỉ màu; reduced motion; zoom 200%.
- **Validation:** client hỗ trợ, server quyết định; required/format/range; summary; giữ input hợp lệ sau lỗi; chống double-submit; message rõ khi conflict.
- **AuthZ/privacy:** kiểm tra Controller/service; sinh viên chỉ dữ liệu chính mình; không suy luận quyền từ việc ẩn nút; không index trang cá nhân; không lộ chi tiết hồ sơ qua URL khác.
- **Nghiệp vụ:** chỉ đăng ký khi mở + đã bắt đầu + chưa hết hạn; không hồ sơ xử lý trùng; mới nộp = Chờ duyệt; chỉ Chờ duyệt mới xét; kết quả xét duyệt chỉ Đạt/Không đạt; chỉ Đạt mới lên lịch; chống trùng lịch theo rule; chỉ sau bảo vệ mới ghi kết quả. Bài test phải xác nhận các giới hạn server, không chỉ UI.
- **UI states:** loading, empty, error, success, disabled, expired, closed, canceled; status text luôn đi cùng màu.
- **SEO/performance:** H1 duy nhất, title/meta, internal links công khai; không index private; SVG tối ưu; giảm JS; tránh CLS; không animation nặng; fallback font.

## PHẦN 12 — Đánh giá mục tiêu thiết kế

| Tiêu chí | Điểm mục tiêu /10 | Nâng cấp nếu <8 |
|---|---:|---|
| UX/UI | 9 | Kiểm thử prototype với sinh viên/giảng viên, điều chỉnh hierarchy |
| Dễ sử dụng | 9 | Đo task completion, cải thiện nhãn bộ lọc và trạng thái rỗng |
| Hoàn thành tác vụ | 9 | Kiểm thử luồng nộp → duyệt → lịch → kết quả và chặn transition sai |
| Sáng tạo | 8 | Duy trì minh họa nghiên cứu có tính hệ thống, tránh trang trí lấn nội dung |
| Responsive | 9 | Test thiết bị thật, đặc biệt bảng/modal ở 375–390px |
| Accessibility | 8 | Audit contrast/screen reader/keyboard và kiểm tra từng state |
| Nhất quán | 9 | Dùng chung tokens, badge, spacing và review component toàn module |
| Triển khai thực tế | 9 | Rà soát route/ViewModel hiện hữu; bổ sung màn hình chưa có chỉ sau khi duyệt scope |

Điểm là mục tiêu theo blueprint, không phải kết quả audit tự động; cần usability test, keyboard/screen-reader review và đối chiếu quy định nghiệp vụ trước nghiệm thu.
