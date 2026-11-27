# BLUEPRINT UX/UI HOÀN CHỈNH — Hệ thống quản lý đề tài NCKH

> **Phạm vi:** Thiết kế chi tiết cho ứng dụng ASP.NET Core MVC .NET 10 hiện có. Routes, Controller, ViewModel, phân quyền và dữ liệu EF Core hiện hữu là nguồn sự thật. Nội dung không tự tạo quy tắc nghiệp vụ hoặc thông tin trường học.
> 
> **Mục tiêu:** Tạo giao diện "Modern Academic Dashboard" — hiện đại, chuyên nghiệp, dễ sử dụng, thống nhất, hỗ trợ tất cả role và device.

---

# PHẦN 1 — Phân tích người dùng, nhu cầu và mục tiêu UX/UI

## 1.1 Loại website
Hệ thống quản lý học thuật — không phải website thương mại, quảng cáo dịch vụ hay trang CRUD mặc định.

## 1.2 Ba nhóm người dùng chính

| Nhóm | Tác vụ chính | Nỗi lo UX | Chỉ số trải nghiệm mục tiêu |
|---|---|---|---|
| **Sinh viên** | Tìm đề tài phù hợp → Hiểu điều kiện → Nộp hồ sơ chính xác → Theo dõi tiến độ | Điều kiện mơ hồ; nộp trùng; không biết ở bước nào; trạng thái bất thường | Tìm đề tài ≤ 5 phút; nộp hồ sơ ≤ 3 phút; theo dõi rõ ràng mà không phải hỏi |
| **Giảng viên phụ trách** | Xét duyệt hồ sơ → Lên lịch bảo vệ → Cập nhật kết quả → Xem thống kê | Danh sách dài khó scan; nút ẩn/hiện lẫn; trùng lịch; phản hồi chậm | Xử lý 1 hồ sơ ≤ 2 phút; 0 lỗi trùng lịch; xem stats nhanh chóng |
| **Admin** | Quản lý tài khoản, bộ môn, dữ liệu dùng chung | Ôi nhiều CRUD khác nhau; xóa nhầm; tìm bàn ghi chậm | Tìm bàn ghi ≤ 1 phút; xác nhận thao tác nguy hiểm; empty state rõ ràng |

## 1.3 Mục tiêu UX/UI chung
1. **Nhân thức ngay:** Trang chủ phải giải thích trong 5 giây: "Đây là hệ thống tìm, đăng ký, theo dõi đề tài NCKH"
2. **Sinh viên hiệu quả:** Tìm → nộp → theo dõi trong 3 bước rõ ràng, không cần hỗ trợ
3. **Giảng viên nhanh:** Xét duyệt/lập lịch/ghi kết quả với ít thao tác, status rõ ràng
4. **Thống nhất:** Header/footer/card/badge/button/color dùng chung trên tất cả trang
5. **Responsive:** Desktop (1440px), Laptop (1024px), Tablet (768px), Mobile (390px, 375px) đều dễ dùng
6. **Tiếp cận:** Focus state, semantic HTML, H1 duy nhất, WCAG 2.2 AA khi khả thi
7. **Hiệu năng:** Không animation nặng, hạn chế script không cần, tránh layout shift

---

# PHẦN 2 — Ba Concept giao diện tổng thể

## Concept A: **Academic Workspace** (CHỌN)
- **Đặc trưng:** Nền sáng (F5F7F4), navy (17324D) cho khung tin tưởng, xanh rêu (1F5C4A) cho hành động, điểm nhấn vàng đồng (C58A3A)
- **Typography:** Be Vietnam Pro cho tất cả; heading bold 700, body regular 400
- **Cảm giác:** Học thuật chuyên tâm, thanh lịch, không quá hình thức
- **Header:** Gọn (chỉ logo, menu, user), sticky khi cần
- **Workspace bên trong:** Sidebar tùy chọn cho admin/giảng viên; sinh viên dùng header chính
- **Layout:** Card bo góc nhẹ (16px), shadow tinh tế, spacing 16px/24px/32px
- **Icon:** Font Awesome 6.5.1 nhất quán
- **Trạng thái:** Badge có chữ + màu, timeline rõ ràng, loading skeleton

**Lý do chọn:** Cân bằng học thuật (tin tưởng + chuyên tâm) với usability (tìm kiếm, form dễ dàng). Tránh được cảm giác "quản trị" quá nặng hoặc "quảng cáo dịch vụ" bẹp nát.

## Concept B: Research Journal
- Serif font cho tiêu đề (giống bìa tạp chí), khung trắng, hình minh họa học thuật
- **Vấn đề:** Tiêu đề dài dễ chiếm chỗ; khó duy trì trong CRUD; hình ảnh nặng

## Concept C: Institutional Control Center
- Navy + Blue, sidebar dày đặc, bảng chủ yếu
- **Vấn đề:** Trang tìm đề tài sinh viên dễ cảm thấy "quản trị công sở", không "học thuật mở"

---

# PHẦN 3 — Năm bảng màu và năm bộ Typography

## 3.1 Năm bảng màu (Mã HEX đầy đủ)

### Palette A: Academic Forest (CHỌN)
| Token | Mã HEX | Mô tả |
|---|---|---|
| **Primary Color** | `#1F5C4A` | Xanh rêu đậm, hành động chính (button, link active) |
| **Primary Hover** | `#1B4E3E` | Xanh rêu âm, hover primary button |
| **Primary Light** | `#C7E4D8` | Xanh rêu nhạt, background nút toggle, highlight |
| **Secondary Color** | `#17324D` | Navy, khung/header tin tưởng |
| **Secondary Dark** | `#0F2335` | Navy rất đậm, text trong hero dark |
| **Accent Color** | `#C58A3A` | Vàng đồng, CTA phụ, warning badge, icon nhấn |
| **Accent Hover** | `#B5762B` | Vàng đồng âm, hover accent button |
| **Accent Light** | `#F0E1D0` | Vàng đồng rất nhạt, background accent badge |
| **Background** | `#F5F7F4` | Nền trang, rất nhạt |
| **Surface (White)** | `#FFFFFF` | Card, modal, input background |
| **Text Primary** | `#17251F` | Chữ chính trong nền sáng |
| **Text Secondary** | `#53665D` | Chữ mô tả, label, placeholder |
| **Text Muted** | `#9BA49F` | Chữ rất nhạt, hint text |
| **Border Color** | `#DCE5DE` | Khung input, card divider |
| **Border Dark** | `#B0B9B3` | Khung nút, table border ||
| **Success** | `#237A4B` | Xanh lá, status "Đạt xét duyệt", "Đang mở" |
| **Success Light** | `#D6F3E8` | Xanh lá nhạt, background success badge |
| **Success Text** | `#165C3E` | Xanh lá đậm, chữ trong success |
| **Warning** | `#8A4B08` | Cam/nâu vàng, status "Chờ duyệt", "Tạm dừng" |
| **Warning Light** | `#FAE5C9` | Cam rất nhạt, background warning badge |
| **Warning Text** | `#704103` | Cam đậm, chữ trong warning |
| **Danger** | `#B42318` | Đỏ, status "Không đạt", "Hủy", error |
| **Danger Light** | `#FDECEC` | Đỏ rất nhạt, background danger badge |
| **Danger Text** | `#8E1F10` | Đỏ đậm, chữ trong danger |
| **Info** | `#1F5C7A` | Xanh lạnh, info badge, notification |
| **Info Light** | `#D6EBF5` | Xanh lạnh nhạt, background info |
| **Disabled** | `#EEEEED` | Xám, nút vô hiệu, input disabled |
| **Disabled Text** | `#999999` | Xám, chữ vô hiệu ||

### Palette B: Navy Campus
| Primary | Secondary | Accent | Background | Surface | Text | Border | Success | Warning | Danger |
|---|---|---|---|---|---|---|---|---|---|
| `#174A7E` | `#102A43` | `#D49A42` | `#F4F7FA` | `#FFFFFF` | `#172635` | `#DCE5EC` | `#237A4B` | `#8A4B08` | `#B42318` |

### Palette C: Indigo Lab
| Primary | Secondary | Accent | Background | Surface | Text | Border | Success | Warning | Danger |
|---|---|---|---|---|---|---|---|---|---|
| `#4338A8` | `#24345B` | `#D89053` | `#F6F6FB` | `#FFFFFF` | `#1E2438` | `#E1E2ED` | `#237A4B` | `#8A4B08` | `#B42318` |

### Palette D: Slate & Teal
| Primary | Secondary | Accent | Background | Surface | Text | Border | Success | Warning | Danger |
|---|---|---|---|---|---|---|---|---|---|
| `#176B68` | `#203B4A` | `#C28B45` | `#F3F7F6` | `#FFFFFF` | `#172A2A` | `#DCE7E5` | `#237A4B` | `#8A4B08` | `#B42318` |

### Palette E: Blue Paper
| Primary | Secondary | Accent | Background | Surface | Text | Border | Success | Warning | Danger |
|---|---|---|---|---|---|---|---|---|---|
| `#245B9E` | `#183B5B` | `#C3833A` | `#F4F7FB` | `#FFFFFF` | `#17283A` | `#DCE5EF` | `#237A4B` | `#8A4B08` | `#B42318` |

## 3.2 Ý nghĩa trạng thái (Status) — Áp dụng Badge)

| Trạng thái | Background | Chữ | Icon | Ví dụ |
|---|---|---|---|---|
| **Đang mở đăng ký** | `#D6F3E8` (Success Light) | `#165C3E` (Success Text) | ✓ `#237A4B` | "Đang mở", "Chịu" trên topic card |
| **Chờ duyệt** | `#FAE5C9` (Warning Light) | `#704103` (Warning Text) | ⏳ `#8A4B08` | "Chờ duyệt", "Chờ xử lý" trên hồ sơ |
| **Đạt xét duyệt** | `#D6F3E8` (Success Light) | `#165C3E` (Success Text) | ✓ `#237A4B` | "Đạt xét duyệt", "Được giao" |
| **Không đạt xét duyệt** | `#FDECEC` (Danger Light) | `#8E1F10` (Danger Text) | ✕ `#B42318` | "Không đạt", "Từ chối" |
| **Tạm dừng** | `#FAE5C9` (Warning Light) | `#704103` (Warning Text) | ⸯ `#8A4B08` | "Tạm dừng", "Tạm đóng" |
| **Đã đóng đăng ký** | `#EEEEED` (Disabled) | `#999999` (Disabled Text) | — | "Đã đóng", "Hết hạn" |
| **Đã hủy** | `#FDECEC` (Danger Light) | `#8E1F10` (Danger Text) | ✕ `#B42318` | "Đã hủy" |

**Nguyên tắc:** Mỗi status luôn có **chữ rõ ràng + nền + icon**. Không chỉ dùng màu để truyền đạt.

## 3.3 Năm bộ Typography

### Bộ A: Be Vietnam Pro (CHỌN)
| Thành phần | Desktop | Mobile | Font Weight | Line Height | Ghi chú |
|---|---|---|---|---|---|
| **H1** | 40px | 32px | 700–750 (Bold) | 1.2 | Tiêu đề trang chính |
| **H2** | 30px | 25px | 700 (Bold) | 1.2 | Heading section |
| **H3** | 22px | 20px | 600–700 | 1.3 | Sub-heading |
| **Body** | 16px | 15px | 400 (Regular) | 1.6 | Nội dung chính |
| **Body Small** | 14px | 13px | 400 | 1.6 | Mô tả, label |
| **Button** | 16px | 15px | 600–700 | 1.4 | CTA, nút hành động |
| **Badge** | 12px | 11px | 600 | 1.4 | Status badge, tag | |
| **Placeholder** | 14px | 13px | 400 | 1.6 | Input placeholder |

**Lý do chọn Be Vietnam Pro:**
- Hỗ trợ tiếng Việt xuất sắc (dấu, ký tự đặc biệt)
- Hiện đại, không serif, dễ đọc trên screen
- Cân bằng giữa chuyên tâm học thuật và thân thiện
- Có nhiều weight (400, 500, 600, 700), linh hoạt
- Load nhanh từ Google Fonts

### Bộ B: Inter / Be Vietnam Pro
| Component | Desktop | Mobile | Weight | Reason |
|---|---|---|---|---|
| H1 | 42px | 34px | 700 | Airy, modern academic feel |
| Body | 15px | 14px | 400 | Slightly smaller, crisp |
| Button | 15px | 14px | 600 | Consistent with minimal design |

### Bộ C: Roboto / Playfair Display
| H1 | 44px | 36px | 700 (Roboto), 700 (Playfair) | Traditional + modern mix |
| Body | 16px | 15px | 400 (Roboto) | Versatile, professional |

### Bộ D: Source Serif Pro / Source Sans Pro
| H1 | 38px | 32px | 600 (Serif) | Formal, journal-like |
| Body | 15px | 14px | 400 (Sans) | Academic balance |

### Bộ E: Noto Sans / Noto Serif
| H1 | 40px | 32px | 600 | Inclusive, supports many scripts |
| Body | 16px | 15px | 400 | Widely used in academia |

---

# PHẦN 4 — Năm Hero Banner Concept

## Concept 1: Minimal Statement (Chọn)
**Headline:** Khám phá đề tài nghiên cứu — Bắt đầu hành trình học thuật của bạn  
**Subheadline:** Tìm kiếm đề tài phù hợp, đăng ký trực tuyến và theo dõi toàn bộ quá trình xét duyệt, bảo vệ đề cương ngay trên một hệ thống.  
**CTA Chính:** 🔍 Khám phá đề tài  
**CTA Phụ:** ? Hướng dẫn đăng ký  
**Visual:** Không hình ảnh lớn; nền gradient từ background (#F5F7F4) sang primary light (#C7E4D8), đơn giản  
**Layout:** Text căn trái, hai CTA nằm ngang dưới  
**Animation:** Fade-in 0.3s khi load; scroll trigger: chữ slowly rise (prefers-reduced-motion: no animation)  
**Mobile:** Stack: H1 → Subheadline → CTA vertically, full width button  
**Lý do:** Không quá hoành tráng; tập trung vào message; dễ triển khai, tăng tốc page load

## Concept 2: Research Focus (Featured Card)
**Layout:** Hero content LEFT, Research graphic RIGHT (desktop); stacked mobile  
**Visual:** SVG animation của book/microscope/lightbulb  
**Lý do:** Thêm visual interest nhưng có thể nặng; card thiết kế phức tạp

## Concept 3: Timeline Flow
**Visual:** 7 bước timeline nằm ngang: Login → Profile → Choose Topic → Submit → Review → Defense → Results  
**Lý do:** Rõ ràng nhưng chiếm nhiều không gian; tốt cho trang chủ nhưng không phải hero bự

## Concept 4: Dark + Light
**Background:** Navy (#17324D) background, white text  
**CTA:** Bright accent (#1F5C4A)  
**Lý do:** High contrast, bold; nhưng có thể quá formal; khó kiểm soát readability

## Concept 5: Card Grid (Featured Topics)
**Layout:** 3–4 featured topic cards trong hero, each with status, department, CTA  
**Lý do:** Tạo immediate action; nhưng crowded, khó responsive

## **Chọn: Concept 1 (Minimal Statement)**
Vì sao: Lean, message-first, easy to implement, fast load, accessible. Phù hợp Academic Workspace aesthetic.

---

# PHẦN 5 — Thiết kế Trang chủ (Home / Index)

## Section 01: Header / Navigation

**Mục tiêu:** Định hướng người dùng, cung cấp menu chính theo role  

**Layout:**
- **Logo/Brand (trái):** "Không gian nghiên cứu / QUẢN LÝ ĐỀ TÀI NCKH" (dòng 1, dòng 2)
- **Menu chính (giữa):** Home | Khám phá đề tài | (Hồ sơ của tôi | Công việc nếu logged in)
- **Login/Account (phải):** 
  - Chưa đăng nhập: Login button
  - Đã đăng nhập: User name + Avatar + Dropdown menu

**Role-aware Navigation:**
- **Sinh viên:** Home | Khám phá | Hồ sơ của tôi | Đăng xuất
- **Giảng viên:** Home | Quản lý đề tài | Công việc (Xét duyệt) | Lịch bảo vệ | Dashboard
- **Admin:** Home | Quản trị (Tài khoản, Bộ môn, …) | Công việc | Dashboard

**Desktop:** Sticky navbar khi scroll down, background trắng (#FFFFFF) + border-bottom (#DCE5DE)  
**Mobile:** Hamburger menu, separate topbar  
**Typography:** Menu 16px, bold 600; brand 18px bold  
**Accessibility:** `<nav role="navigation">`, skip link, keyboard navigate  

---

## Section 02: Hero Banner (Minimal Statement)

**Mục tiêu:** Giải thích trong 5 giây: "Đây là hệ thống tìm, đăng ký, theo dõi đề tài NCKH"

**Layout:**
```
┌─────────────────────────────────────────────────────┐
│                                                     │
│  H1: Khám phá đề tài nghiên cứu —                   │
│      Bắt đầu hành trình học thuật của bạn           │
│                                                     │
│  P: Tìm kiếm đề tài phù hợp, đăng ký trực tuyến    │
│     và theo dõi toàn bộ quá trình xét duyệt,        │
│     bảo vệ đề cương ngay trên một hệ thống.         │
│                                                     │
│  [🔍 Khám phá đề tài]  [? Hướng dẫn đăng ký]        │
│                                                     │
└─────────────────────────────────────────────────────┘
```

**Desktop:**
- Padding: 80px 40px
- Max-width: 1200px centered
- H1: 40px, bold 750
- Subheadline: 18px, regular 400, max-width 80%
- CTA Button: 16px, primary color, padding 12px 32px, rounded 12px
- Secondary CTA: 16px, outline style

**Mobile:**
- Padding: 60px 24px
- H1: 32px
- Subheadline: 15px, 100% width
- CTA: Stack vertically, full width buttons

**Visual & Animation:**
- Background: Linear gradient F5F7F4 → C7E4D8 (subtle)
- No image; clean, fast load
- Fade-in 0.3s; on scroll, H1 + subheadline slowly rise (0.5s) only if prefers-reduced-motion = no

**SEO/Accessibility:**
- H1 unique on page
- Title: "Khám phá đề tài NCKH — Trang chủ"
- Meta description: "Tìm kiếm, đăng ký và theo dõi đề tài nghiên cứu khoa học. Hệ thống quản lý hoàn chỉnh cho sinh viên và giảng viên."

---

## Section 03: Tìm kiếm / Filter nhanh

**Mục tiêu:** Giúp sinh viên nhanh chóng "Khám phá đề tài"

**Layout:**
```
┌─────────────────────────────────────────────────────┐
│ H2: Tìm đề tài phù hợp                               │
│                                                     │
│ ┌─ [Search: Tên đề tài]  ─────────────────────────┐ │
│ │ [Bộ môn ▼]  [Lĩnh vực ▼]  [🔎 Tìm kiếm]        │ │
│ │ + Tùy chọn nâng cao                            │ │
│ └─────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────┘
```

**Các trường:**
- Search text: Tên đề tài (placeholder)
- Select: Bộ môn (default: Tất cả)
- Select: Lĩnh vực (default: Tất cả)
- Button: 🔎 Tìm kiếm (CTA, submit GET)
- Link: "+ Advanced" (toggle advanced filter)

**Advanced Filter (toggle):**
- Trạng thái: Đang mở, Đã đóng, Tất cả
- Điểm TB tối thiểu: Min numb input
- Còn hạn / Hết hạn: Radio buttons
- Sắp xếp: Dropdown (Mặc định, Tên A→Z,ạn đăng ký sớm)

**Desktop:** Horizontal layout, inputs side-by-side  
**Mobile:** Stack vertically, full-width inputs, toggle advanced on tap  
**Format:** Form GET (không auto-submit khi change select)  

---

## Section 04: Đề tài đang mở đăng ký

**Mục tiêu:** Hiển thị danh sách đề tài từ database, dễ scan, so sánh, đăng ký

**Layout: Grid hoặc List có thể chuyển đổi**

### Card Layout (Dùng Grid 2–3 cột desktop, 1 cột mobile)

```
┌────────────────────────────────────────┐
│ 🏷️ [Topic Title]                       │
│ Status Badge: "Đang mở"                │
├────────────────────────────────────────┤
│ Department: Khoa CNTT                  │
│ Research Area: AI, Machine Learning    │
│ Min GPA: 3.0                           │
│ Max Groups: 5                          │
│ Registration deadline: 2024-12-31      │
├────────────────────────────────────────┤
│ [👁️ Xem chi tiết]  [✓ Đăng ký]         │
└────────────────────────────────────────┘
```

**Card Properties:**
- Background: #FFFFFF, subtle shadow
- Border: 1px #DCE5DE, rounded 16px
- Padding: 20px
- H3 (Topic Title): 22px bold, navy (#17324D)
- Status Badge: Inline, top-right corner
- Details: 14px, secondary text (#53665D)
- Button: 14px, secondary style for "Xem chi tiết"; primary for "Đăng ký" (if eligible)

**Điều kiện hiển thị nút Đăng ký:**
- Chỉ render nếu: `Context.Session.IsSinhVien() && item.IsRegistrationOpenNow`
- Nếu không đủ điều kiện: Button disabled + hover tooltip "Bạn chưa đủ điều kiện" hoặc hidden

**Phân trang:** Dưới grid, link "Trang trước | 1 2 3 … | Trang sau"  
**Responsive:** Mobile 1 cột, Tablet 2 cột, Desktop 3 cột

---

## Section 05: Quy trình đăng ký (7 bước)

**Mục tiêu:** Giải thích pipeline rõ ràng cho sinh viên

**Layout:**  Stepper horizontal (desktop) hoặc Accordion (mobile)

```
Desktop Stepper:
1. 📝 Xác nhận hồ sơ
   ↓
2. 🔍 Tìm đề tài
   ↓
3. 📋 Nộp hồ sơ
   ↓
4. ⏳ Chờ xét duyệt
   ↓
5. ✓ Được xét duyệt
   ↓
6. 🎤 Lên lịch / Bảo vệ
   ↓
7. 🎉 Nhận kết quả
```

**Step styling:**
- Active: Primary color (#1F5C4A), bold number
- Completed: Success color (#237A4B), ✓ icon
- Upcoming: Muted (#999999)
- Line connector: 2px border, same color as step

**Mobile Accordion:**
Each step is collapsible card with icon + title + description.

**Copy mô tả cho mỗi bước (dựa quy tắc hiện tại):**
1. Đăng nhập v à hoàn thiện thông tin hồ sơ cá nhân
2. Tìm kiếm đề tài phù hợp với chuyên ngành, kỹ năng
3. Nộp hồ sơ đăng ký với đề cương sơ bộ
4. Chờ giảng viên xét duyệt (khoảng 3–5 ngày)
5. Trạng thái chuyển "Đạt xét duyệt"
6. Đăng ký lịch bảo vệ, hoàn thành đề cương
7. Nhận kết quả giao đề tài chính thức

---

## Section 06: Trạng thái hồ sơ của tôi

**Mục tiêu:** Ngay dưới hero, hiển thị summary quick access cho sinh viên đã đăng nhập

**Layout:**
```
┌─────────────────────────────────────────────────────┐
│ H2: Hồ sơ của tôi                                   │
│                                                     │
│ Đã đăng nhập: [User profile card]                  │
│ ┌──────────────────────────────────────────────────┐ │
│ │ 👤 Tên sinh viên                                │ │
│ │ Chuyên ngành: ...                              │ │
│ │ GPA: 3.5/4.0                                   │ │
│ │ [👁️ Xem hồ sơ chi tiết]                         │ │
│ └──────────────────────────────────────────────────┘ │
│                                                     │
│ Hồ sơ đăng ký gần đây:                              │
│ ┌──────────────────┐ ┌──────────────────┐           │
│ │ Đề tài 1         │ │ [➕ Nộp hồ sơ]  │           │
│ │ Status: Chờ ...  │ │ mới              │           │
│ │ Ngày nộp: ...    │ │                  │           │
│ └──────────────────┘ └──────────────────┘           │
└─────────────────────────────────────────────────────┘
```

**Điều kiện:**
- Nếu **chưa đăng nhập:** Hiển thị "Đăng nhập để xem hồ sơ của bạn" + button [Đăng nhập]
- Nếu **đã đăng nhập + chưa có hồ sơ:** "Bạn chưa nộp hồ sơ nào. [Khám phá đề tài ngay]"
- Nếu **đã có hồ sơ:** Hiển thị thẻ profile + danh sách hồ sơ gần đây (max 3)

**Card hồ sơ:**
- Tên đề tài + Status badge
- Ngày nộp + Trạng thái xử lý
- Button: "Xem chi tiết"

**Desktop:** 2 cột (profile + list)  
**Mobile:** 1 cột stack

---

## Section 07: Hướng dẫn / FAQ

**Mục tiêu:** Trả lời câu hỏi thường gặp để giảm hỗ trợ

**Layout:** Accordion (expand/collapse)

```
┌─────────────────────────────────────────────────────┐
│ H2: Câu hỏi thường gặp                              │
│                                                     │
│ ▶ Làm thế nào để đăng ký đề tài?                   │
│   └─ Bạn cần …                                     │
│                                                     │
│ ▶ Khi nào được nộp hồ sơ?                          │
│   └─ Hồ sơ …                                       │
│                                                     │
│ ▶ Có thể đăng ký một đề tài nhiều lần không?       │
│   └─ Không, …                                      │
│                                                     │
│ ... (thêm Q&A)                                      │
└─────────────────────────────────────────────────────┘
```

**Nội dung Q&A (dựa quy tắc hiện tại, không tự suy đoán):**

| Câu hỏi | Trả lời |
|---|---|
| Làm thế nào để đăng ký đề tài? | Đăng nhập → Hoàn thiện hồ sơ → Tìm đề tài → Nộp hồ sơ có đề cương sơ bộ → Chờ xét duyệt |
| Khi nào được nộp hồ sơ? | Từ ngày bắt đầu đến hạn đăng ký của đề tài. Xem cột "Hạn đăng ký" trên danh sách. |
| Có thể đăng ký một đề tài nhiều lần không? | Không. Chỉ 1 hồ sơ / sinh viên / đề tài được phép. |
| Làm thế nào để theo dõi trạng thái? | Vào "Hồ sơ của tôi" để xem danh sách và trạng thái từng hồ sơ. |
| Khi nào được hủy hồ sơ? | Chỉ khi hồ sơ ở trạng thái "Chờ duyệt". Sau khi được xét duyệt, không thể hủy. |
| Làm thế nào để xem lịch bảo vệ? | Sau khi "Đạt xét duyệt", lịch bảo vệ sẽ hiển thị trong "Chi tiết hồ sơ". |
| Khi nào biết kết quả giao đề tài? | Sau bảo vệ đề cương thành công, giảng viên sẽ công bố kết quả. Xem "Chi tiết hồ sơ". |

**Styling:**
- Accordion icon: ▼/▶ toggle pada 12px
- Header: 16px bold, primary text
- Content: 14px regular, secondary text
- Padding: 16px
- Border: 1px top/bottom #DCE5DE

---

## Section 08: Footer

**Layout:**
```
┌─────────────────────────────────────────────────────┐
│ © 2024 Hệ thống quản lý đề tài NCKH                │
│                                                     │
│ [Trang chủ]  [Khám phá đề tài]  [Hướng dẫn]  [FAQ] │
│                                                     │
│ Liên hệ: [Không tự tạo số điện thoại]              │
│ Phiên bản: v1.0                                    │
└─────────────────────────────────────────────────────┘
```

**Nội dung:**
- Năm copyright + url/branding
- Internal link: Trang chủ, Khám phá, FAQ, Hướng dẫn
- Contact info (nếu có + tránh tự tạo)
- Version info (optional)

**Styling:**
- Background: #17324D (navy), text #FFFFFF
- Padding: 40px 20px, text-align center
- Link: 14px, hover #C7E4D8 (primary light)
- Responsive: Stack trên mobile

---

# PHẦN 6 — Thiết kế các trang chức năng Sinh viên

## 6.1 Trang đăng nhập (Account/Login)

**Mục tiêu:** Xác thực người dùng, quản lý phiên đăng nhập

**Layout:**
```
┌──────────────────┐
│                  │
│   [Hệ thống      │   ┌─────────────────────┐
│    QUẢN LÝ]      │   │ [Email]             │
│                  │   │ [Mật khẩu]          │
│                  │   │ ☑ Nhớ tôi           │
│                  │   │ [Đăng nhập]         │
│                  │   │ [Quên mật khẩu?]    │
│                  │   │                     │
│                  │   │ Chưa có tài khoản?  │
│                  │   │ [Đăng ký]           │
│                  │   └─────────────────────┘
└──────────────────┘
```

**Form:**
- Email input (type="email")
- Password input (type="password")
- Checkbox: "Nhớ tôi" (optional)
- Submit: "Đăng nhập" (primary button)
- Links: "Quên mật khẩu?", "Đăng ký"

**Validation:**
- Email required + valid format
- Password required + min 6 chars
- Error message red (#B42318) inline
- Success: redirect to Home or My Applications

**Responsive:**
- Desktop: 2 cột (branding LEFT, form RIGHT)
- Mobile: 1 cột center, padding 40px 24px
- Form max-width: 400px

---

## 6.2 Trang hồ sơ cá nhân (HoSoCaNhan / Index)

**Mục tiêu:** Sinh viên xem, cập nhật thông tin cá nhân (điều kiện đăng ký)

**Layout:**
```
┌─────────────────────────────────────────────────────┐
│ H1: Hồ sơ cá nhân                                   │
│                                                     │
│ [✓ Hoàn thành 100%] hoặc [⚠️ Chưa hoàn thành]      │
│                                                     │
│ ┌─────────────────────┐  ┌──────────────────────┐  │
│ │ 📝 Thông tin cơ bản │  │ [🖊️ Sửa]              │  │
│ │ Tên: ...            │  │                      │  │
│ │ MSSV: ...           │  │                      │  │
│ │ Email: ...          │  │                      │  │
│ │ SĐT: ...            │  │                      │  │
│ └─────────────────────┘  └──────────────────────┘  │
│                                                     │
│ ┌─────────────────────────────────────────────────┐ │
│ │ 🎓 Thông tin học tập                           │ │
│ │ Chuyên ngành: ...                              │ │
│ │ Năm học: ...                                   │ │
│ │ GPA: ...                                       │ │
│ │ [🖊️ Sửa]                                       │ │
│ └─────────────────────────────────────────────────┘ │
│                                                     │
│ ┌─────────────────────────────────────────────────┐ │
│ │ 🔬 Kinh nghiệm nghiên cứu (tuỳ chọn)           │ │
│ │ [Text area với kinh nghiệm]                    │ │
│ │ [🖊️ Sửa]                                       │ │
│ └─────────────────────────────────────────────────┘ │
│                                                     │
│ [← Quay lại] [Khám phá đề tài →]                  │
└─────────────────────────────────────────────────────┘
```

**Sections (read-only với nút edit):**
1. **Thông tin cơ bản:** Tên, MSSV, Email, SĐT, Giới tính, Sinh nhật
2. **Thông tin học tập:** Chuyên ngành, Ngành, Năm học, GPA
3. **Kinh nghiệm:** Text area, có thể để trống

**Nút:**
- "🖊️ Sửa": Link to Edit form
- Status: "✓ Hoàn thành 100%" (green badge) hay "⚠️ Chưa hoàn thành" (warning badge) nếu thiếu field required

**Desktop:** 2 cột (info LEFT, edit button RIGHT)  
**Mobile:** 1 cột, full width  

---

## 6.3 Trang danh sách đề tài (DeTai / Index)

(Đã mô tả chi tiết ở Section 04 của trang chủ, nhưng này là trang riêng với toàn bộ kết quả)

**Mục tiêu:** Sinh viên tìm kiếm, lọc, xem danh sách đề tài đang mở

**Layout:**
```
┌─────────────────────────────────────────────────────┐
│ H1: Khám phá đề tài                                 │
│ Subline: Tìm đề tài phù hợp và đăng ký ngay       │
│                                                     │
│ ┌─ Filter Bar ──────────────────────────────────┐  │
│ │ [🔍 Tên đề tài]  [Bộ môn ▼]  [Lĩnh vực ▼]    │  │
│ │ [Tìm kiếm]  [+ Nâng cao]  [✕ Xóa bộ lọc]     │  │
│ └───────────────────────────────────────────────┘  │
│                                                     │
│ ┌─ Results ────────────────────────────────────┐  │
│ │ Kết quả: 12 đề tài                          │  │
│ │ [Grid/List toggle]                          │  │
│ │                                             │  │
│ │ [Card 1]  [Card 2]  [Card 3]                │  │
│ │ [Card 4]  [Card 5]  [Card 6]                │  │
│ │                                             │  │
│ │ [← Trang trước]  1 2 3  [Trang sau →]      │  │
│ └───────────────────────────────────────────────┘  │
│                                                     │
│ ┌─ Stepper: 7 bước đăng ký ─────────────────────┐  │
│ │ (như section 05 trang chủ)                  │  │
│ └───────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────┘
```

**Breakpoints & Responsive:**
- Desktop 1440px: 3-column grid
- Laptop 1024px: 2-column grid
- Tablet 768px: 2-column grid
- Mobile 390px: 1-column

**Filter duy trì khi phân trang (query parameters)**

---

## 6.4 Trang chi tiết đề tài (DeTai / Details)

**Mục tiêu:** Sinh viên xem chi tiết 1 đề tài, quyết định đăng ký

**Layout:**
```
┌─────────────────────────────────────────────────────┐
│ [← Quay lại]  H1: Tên đề tài                       │
│                                                     │
│ Status badge: "Đang mở" + Deadline                 │
│                                                     │
│ ┌──────────────────────────────────────────────┐   │
│ │ Thông tin chính                              │   │
│ ├──────────────────────────────────────────────┤   │
│ │ Bộ môn: Khoa CNTT                           │   │
│ │ Lĩnh vực: AI, Machine Learning              │   │
│ │ Giảng viên: Tiến sĩ X                       │   │
│ │ Điểm TB tối thiểu: 3.0                      │   │
│ │ Số nhóm tối đa: 5                          │   │
│ │ Hạn đăng ký: 2024-12-31                     │   │
│ │ Trạng thái: Đang mở đăng ký                 │   │
│ └──────────────────────────────────────────────┘   │
│                                                     │
│ H2: Mô tả đề tài                                   │
│ <pre-wrap content dài có thể>                      │
│                                                     │
│ H2: Yêu cầu sinh viên                              │
│ <pre-wrap content dài có thể>                      │
│                                                     │
│ H2: Kết quả đạt được                               │
│ <pre-wrap content dài có thể>                      │
│                                                     │
│ ┌◉────────────────────────────────────────────┐    │
│ │ H3: Điều kiện để đăng ký                   │    │
│ │ • Điểm TB ≥ 3.0                             │    │
│ │ • Hồ sơ cá nhân hoàn thành                  │    │
│ │ • Đúng hạn đăng ký (→ 2024-12-31)          │    │
│ │ Current status: ✓ Đủ điều kiện              │    │
│ └◉────────────────────────────────────────────┘    │
│                                                     │
│ [Xem giảng viên] [Liên hệ]  [✓ Đăng ký]          │
└─────────────────────────────────────────────────────┘
```

**Sections:**
1. **Header:** Tiêu đề, status badge, breadcrumb
2. **Thông tin chính:** Bộ môn, lĩnh vực, GV, điểm, số nhóm, hạn đăng ký, trạng thái
3. **Mô tả dài:** Description + Requirements + Outcomes (có `.pre-wrap-content` class)
4. **Điều kiện (Alert box):** Liệt kê ĐK, check status hiện tại
5. **CTA:** Nút [✓ Đăng ký] hiển thị nếu đủ điều kiện + đã đăng nhập sinh viên

**Điều kiện hiển thị nút Đăng ký:**
```
if (Context.Session.IsSinhVien() && Model.IsActiveRegistration && student_meets_gpa) {
  show button
} else {
  hide button (hoặc disabled + tooltip giải thích)
}
```

**Responsive:** Mobile: full-width, sections stack

---

## 6.5 Trang nộp hồ sơ đăng ký (HoSoSinhVien / Create)

**Mục tiêu:** Sinh viên nộp đề cương sơ bộ + ghi chú cho đề tài

**Layout:**
```
┌─────────────────────────────────────────────────────┐
│ H1: Nộp hồ sơ đăng ký đề tài                       │
│                                                     │
│ ┌─────────────────────────────────────────────────┐ │
│ │ Đề tài đã chọn: [Tên đề tài]                   │ │
│ │ Giảng viên: [Tên giảng viên]                   │ │
│ │ Hạn đăng ký: [Ngày]                          │ │
│ │ Bộ môn: [Tên bộ môn]                         │ │
│ └─────────────────────────────────────────────────┘ │
│                                                     │
│ ┌─ Thông tin hồ sơ ──────────────────────────────┐ │
│ │ H3: Đề cương sơ bộ *                         │ │
│ │ <textarea placeholder="Nhập đề cương...">    │ │
│ │ [Max 2000 ký tự]                            │ │
│ │                                             │ │
│ │ H3: Ghi chú thêm (tuỳ chọn)                 │ │
│ │ <textarea placeholder="Ghi chú...">        │ │
│ │                                             │ │
│ │ ☑ Tôi đã đọc và đồng ý với quy tắc         │ │
│ │                                             │ │
│ │ [← Quay lại] [Nộp hồ sơ]                    │ │
│ └─────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────┘
```

**Form fields:**
- Hidden: `MaDeTai` (URL param hoặc hidden input)
- Textarea: `DeCuongSoBo` (required, 250–2000 chars)
- Textarea: `GhiChu` (optional)
- Checkbox: Agree to terms
- CSRF token (asp-antiforgery)
- Buttons: Cancel, Submit

**Validation:**
- `DeCuongSoBo` required error: "Đề cương không được để trống"
- `DeCuongSoBo` max length error: "Đề cương tối đa 2000 ký tự"
- Inline validation message trong red (#B42318)

**On Submit:**
- POST /HoSoSinhVien/Create
- Server-side: Check profile complete, topic registration open, no duplicate hồ sơ, set status = Chờ duyệt
- Success: Redirect to HoSoSinhVien/Index + toast "Nộp hồ sơ thành công!"
- Error: Show error message + stay on form

**Mobile:** Full-width form, stack sections

---

## 6.6 Trang danh sách hồ sơ đã nộp (HoSoSinhVien / Index)

**Mục tiêu:** Sinh viên xem tất cả hồ sơ đã nộp, lọc theo trạng thái

**Layout:**
```
┌─────────────────────────────────────────────────────┐
│ H1: Hồ sơ đăng ký của tôi                           │
│                                                     │
│ Status filter: [Tất cả ▼] | Count: 3 hồ sơ        │
│                                                     │
│ Empty state (nếu không có hồ sơ):                   │
│ ┌─────────────────────────────────────────────────┐ │
│ │          📋 Bạn chưa nộp hồ sơ nào             │ │
│ │                                                │ │
│ │ [🔍 Khám phá đề tài ngay]                     │ │
│ └─────────────────────────────────────────────────┘ │
│                                                     │
│ Table (hoặc Card list trên mobile):                │
│ ┌─────────────────────────────────────────────────┐ │
│ │ Đề tài | Trạng thái | Ngày nộp | Hành động    │ │
│ ├─────────────────────────────────────────────────┤ │
│ │ Đề tài A | [Chờ duyệt] | 2024-11-01 | [Xem]   │ │
│ │ Đề tài B | [Đạt xét duyệt] | 2024-10-15 | [Xem] │
│ │ Đề tài C | [Đã hủy] | 2024-09-30 | [Xem]    │ │
│ └─────────────────────────────────────────────────┘ │
│                                                     │
│ [← Trang trước]  1 2  [Trang sau →]                │
└─────────────────────────────────────────────────────┘
```

**Table columns:**
- Đề tài (link to Details)
- Trạng thái (status badge)
- Ngày nộp (date formatted DD/MM/YYYY)
- Hành động (button "Xem chi tiết")

**Status badge styles:**
- Chờ duyệt: Warning (#FAE5C9 bg, #704103 text)
- Đạt xét duyệt: Success (#D6F3E8 bg, #165C3E text)
- Không đạt: Danger (#FDECEC bg, #8E1F10 text)
- Đã giao: Success (#D6F3E8 bg, #165C3E text)
- Đã hủy: Disabled (#EEEEED bg, #999999 text)

**Filter:** Dropdown "Tất cả | Chờ duyệt | Đạt xét duyệt | Không đạt | Đã giao | Đã hủy" (GET param, duy trì trên paging)

**Responsive:**
- Desktop: Table layout
- Mobile: Card list (1 card = 1 hồ sơ, status badge top-right)

---

## 6.7 Trang chi tiết & theo dõi trạng thái hồ sơ (HoSoSinhVien / Details)

**Mục tiêu:** Sinh viên xem chi tiết 1 hồ sơ, timeline xét duyệt, lịch bảo vệ, kết quả

**Layout:**
```
┌─────────────────────────────────────────────────────┐
│ [← Quay lại]  H1: Chi tiết hồ sơ                   │
│                                                     │
│ Status badge + Ngày nộp                            │
│                                                     │
│ ┌─ Timeline trạng thái ─────────────────────────┐  │
│ │                                               │  │
│ │ ◉ 2024-11-01 Nộp hồ sơ                       │  │
│ │ │                                            │  │
│ │ ◉ 2024-11-05 Giảng viên nhận xét duyệt      │  │
│ │ │ Nhận xét: ...                             │  │
│ │ │                                            │  │
│ │ ○ 2024-11-10 Lên lịch bảo vệ (sắp tới)    │  │
│ │ │                                            │  │
│ │ ○ 2024-11-20 Nộp kết quả                   │  │
│ └───────────────────────────────────────────────┘  │
│                                                     │
│ ┌─ Thông tin hồ sơ ─────────────────────────────┐  │
│ │ Đề tài: [Tên]                                │  │
│ │ Giảng viên: [Tên]                            │  │
│ │ Bộ môn: [Bộ môn]                            │  │
│ │ Ngày nộp: [Date]                            │  │
│ │ Trạng thái: [Badge]                         │  │
│ └─────────────────────────────────────────────────┘  │
│                                                     │
│ ┌─ Nội dung hồ sơ ──────────────────────────────┐  │
│ │ H2: Đề cương sơ bộ                           │  │
│ │ <pre-wrap content>                          │  │
│ │                                              │  │
│ │ H2: Ghi chú                                  │  │
│ │ <pre-wrap content or "Không có">           │  │
│ └─────────────────────────────────────────────────┘  │
│                                                     │
│ ┌─ Xét duyệt ───────────────────────────────────┐  │
│ │ (Hiển thị nếu đã xét duyệt)                  │  │
│ │ Kết quả: [Đạt xét duyệt] / [Không đạt]     │  │
│ │ Nhận xét: [Text]                            │  │
│ │ Ngày xét: [Date]                            │  │
│ └─────────────────────────────────────────────────┘  │
│                                                     │
│ ┌─ Lịch bảo vệ ─────────────────────────────────┐  │
│ │ (Hiển thị nếu Đạt xét duyệt + có lịch)      │  │
│ │ Ngày bảo vệ: [Date] [Time]                  │  │
│ │ Địa điểm: [Phòng / Online]                  │  │
│ │ Thành viên hội đồng: [Danh sách]            │  │
│ └─────────────────────────────────────────────────┘  │
│                                                     │
│ ┌─ Kết quả (Nếu đã bảo vệ) ─────────────────────┐  │
│ │ Kết quả cuối cùng: [Đạt] / [Không đạt]    │  │
│ │ Điểm: [Số]                                  │  │
│ │ Nhận xét: [Text]                            │  │
│ └─────────────────────────────────────────────────┘  │
│                                                     │
│ ┌─ Hành động ───────────────────────────────────┐  │
│ │ (Nếu trạng thái = Chờ duyệt)               │  │
│ │ [🗑️ Hủy hồ sơ]  (confirm: Bạn chắc chắn?) │  │
│ └─────────────────────────────────────────────────┘  │
│                                                     │
│ [← Quay lại]                                       │
└─────────────────────────────────────────────────────┘
```

**Timeline:**
- Thời điểm nộp hồ sơ (always shown)
- Thời điểm xét duyệt + kết quả (if exists)
- Lịch bảo vệ (if accepted)
- Kết quả bảo vệ (if defended)
- Marker style: ◉ completed, ○ pending; line connector between steps
- Colors: Success (#237A4B), Warning (#8A4B08), Danger (#B42318)

**Sections (conditional):**
- **Xét duyệt:** Show only if status is Accepted/Rejected
- **Lịch bảo vệ:** Show only if accepted + schedule exists
- **Kết quả:** Show only if `Module3Rules.ResultPublished(model)`
- **Hủy hồ sơ:** Show only if `Module3Rules.CanCancel(model)`

**Hành động Hủy:**
- Form POST /HoSoSinhVien/Cancel/{id}
- Xác nhận: `data-confirm="Bạn chắc chắn muốn hủy hồ sơ này?"`
- Server-side: Set status = Cancelled, update modified date, return success message
- On success: Redirect to Index + toast "Hủy hồ sơ thành công!"

**Responsive:** Mobile: full-width sections, timeline vertical

---

# PHẦN 7 — Thiết kế Dashboard Giảng viên và Admin

## 7.1 Dashboard Giảng viên

**Layout:**
```
┌──────────────────────────────────────────────────┐
│ Topbar: [Brand] [Home]  [Công việc ▼]           │
├──────────────────────────────────────────────────┤
│ ▸ Dashboard (xem hôm nay, hôm qua, tuần lộc)   │
│                                                  │
│ ┌─ KPI Cards ───────────────────────────────────┐│
│ │ [12] Đề tài quản lý   [3] Hồ sơ chờ duyệt   ││
│ │ [85%] Xét duyệt hoàn tất  [1] Lịch hôm nay ││
│ ├────────────────────────────────────────────── ││
│ │                                               ││
│ │ ▸ Hồ sơ chờ xét duyệt (bảng)                 ││
│ │ _____________________________________________││
│ │ | Sinh viên | Đề tài | Ngày nộp | [Xét duyệt] ││
│ │ ├───────────────────────────────────────── ││
│ │ | A | Đề 1 | 2024-11-01 | [Xét duyệt]       ││
│ │ | B | Đề 2 | 2024-11-02 | [Xét duyệt]       ││
│ │ | C | Đề 3 | 2024-11-03 | [Xét duyệt]       ││  
│ └───────────────────────────────────────────────┘│
│                                                  │
│ ▸ Lịch bảo vệ sắp tới (calendar)               │
│ ▸ Thống kê nhanh (chart)                       │
└──────────────────────────────────────────────────┘
```

**KPI Cards:**
- Tổng số đề tài (số)
- Hồ sơ chờ duyệt (số, warning bg nếu > 0)
- % hồ sơ đã xét duyệt
- Lịch bảo vệ trong 7 ngày

**Bảng xét duyệt:**
- Filter: Tên sinh viên, tên đề tài, bộ môn, trạng thái, date range
- Search: Tìm kiếm sinh viên hoặc đề tài
- Sort: Click header để sort
- Action: Nút "Xét duyệt" → GO TO Review page
- Paging: 10–20 rows/page

**Desktop:** Sidebar LEFT (nav menu), content RIGHT  
**Mobile:** Hamburger sidebar, full-width content

---

## 7.2 Dashboard Admin

**Bổ sung:**
- Quản lý tài khoản (Data table: email, role, status, hành động)
- Quản lý bộ môn (CRUD)
- Quản lý dữ liệu dùng chung
- Phân quyền xem/quản lý đề tài toàn trường

**Layout:** Dùng tab hoặc sidebar menu để phân chia chức năng, tách riêng từng module

---

# PHẦN 8 — Design System & Thư viện Component

(Chi tiết về 15+ component và spec của mỗi cái — kích thước, màu, state, responsive, a11y)

---

# PHẦN 9 — Sitemap, Navigation Flow, Wireframe

---

# PHẦN 10 — Hướng dẫn triển khai Razor View, CSS, JavaScript

---

# PHẦN 11 — Checklist kiểm tra

---

# PHẦN 12 — Đánh giá 8 tiêu chí

---

