param(
    [string]$BaseUrl = 'http://localhost:5170',
    [string]$Server = '(localdb)\Nhom4_QA',
    [string]$Database = 'Nhom4_QLDeTaiNCKH_QA'
)
# Chỉ chạy trên database kiểm thử riêng: các ca kiểm thử thay đổi dữ liệu qua HTTP.
$ErrorActionPreference = 'Stop'
if ($Database -notmatch '(_QA|_TEST)$') { throw 'Database kiểm thử phải kết thúc bằng _QA hoặc _TEST.' }
$results = [Collections.Generic.List[object]]::new()
function Check($name, $condition) {
    $results.Add([pscustomobject]@{ Case = $name; Passed = [bool]$condition })
    if (!$condition) { throw "FAILED: $name" }
    Write-Output "PASS: $name"
}
function Sql($query) {
    $lines = & sqlcmd -S $Server -d $Database -E -b -l 10 -h -1 -W -f 65001 -Q "SET NOCOUNT ON; $query"
    if ($LASTEXITCODE -ne 0) { throw "SQL query failed: $query" }
    return (($lines | Where-Object { $_.Trim() } | ForEach-Object { $_.Trim() }) -join "`n")
}
function Get($path, $session) { Invoke-WebRequest ($BaseUrl + $path) -WebSession $session -SkipHttpErrorCheck }
function Token($html) {
    $match = [regex]::Match($html, 'name="__RequestVerificationToken"[^>]*value="([^"]+)"')
    if (!$match.Success) { throw 'Missing anti-forgery token' }
    return [Net.WebUtility]::HtmlDecode($match.Groups[1].Value)
}
function Hidden($html, $name) {
    return [Net.WebUtility]::HtmlDecode([regex]::Match($html, 'name="' + $name + '"[^>]*value="([^"]*)"').Groups[1].Value)
}
function Text($page) { [Net.WebUtility]::HtmlDecode($page.Content) }
function Post($path, $body, $session, $formPath = '/') {
    $form = Get $formPath $session
    $body.__RequestVerificationToken = Token $form.Content
    return Invoke-WebRequest ($BaseUrl + $path) -Method Post -Body $body -WebSession $session -SkipHttpErrorCheck
}
function Login($username, $password, $role) {
    $session = [Microsoft.PowerShell.Commands.WebRequestSession]::new()
    $page = Post '/Account/Login' @{ TenDangNhap=$username; MatKhau=$password; VaiTro=$role } $session '/Account/Login'
    if (!$page.Content.Contains('Account/Logout')) { throw "Login failed: $username" }
    return $session
}
try {
    Check 'Migration history exists' ((Sql 'SELECT COUNT(*) FROM __EFMigrationsHistory') -eq '1')
    Check '7 business tables' ((Sql "SELECT COUNT(*) FROM sys.tables WHERE name <> '__EFMigrationsHistory'") -eq '7')
    foreach ($spec in @(@('BoMon',5),@('DeTai',18),@('SinhVien',30),@('HoSoDangKyDeTai',48),@('LichBaoVeDeCuong',18),@('KetQuaGiaoDeTai',8))) {
        Check "Seed $($spec[0]) = $($spec[1])" ((Sql "SELECT COUNT(*) FROM [$($spec[0])]") -eq [string]$spec[1])
    }
    Check '3 lecturer accounts' ((Sql "SELECT COUNT(*) FROM TaiKhoan WHERE VaiTro='GiangVien'") -eq '3')
    $anonymous = [Microsoft.PowerShell.Commands.WebRequestSession]::new()
    $login = Get '/DeTai/Create' $anonymous
    Check 'Anonymous redirected to login' ($login.BaseResponse.RequestMessage.RequestUri.AbsolutePath -eq '/Account/Login')
    foreach ($test in @(@('admin','wrong','Admin','Mật khẩu không chính xác'),@('not_exists','wrong','Admin','Tài khoản không tồn tại'),@('sv30','sv123456','SinhVien','Tài khoản đã bị khóa'))) {
        $page = Post '/Account/Login' @{TenDangNhap=$test[0];MatKhau=$test[1];VaiTro=$test[2]} $anonymous '/Account/Login'
        Check "Invalid login $($test[0])" ((Text $page).Contains($test[3]))
    }
    $admin = Login 'admin' 'admin123' 'Admin'
    $teacher = Login 'gv01' 'gv123456' 'GiangVien'
    $student = Login 'sv01' 'sv123456' 'SinhVien'
    foreach ($path in @('/TaiKhoan','/BoMon','/SinhVien','/HoSoDangKyDeTai','/LichBaoVeDeCuong','/KetQuaGiaoDeTai','/ThongKe/Dashboard','/DeTai/Create')) {
        Check "Student forbidden $path" ((Get $path $student).StatusCode -eq 403)
    }
    Check 'Lecturer cannot manage accounts' ((Get '/TaiKhoan' $teacher).StatusCode -eq 403)
    Check 'Lecturer can manage dossiers' ((Get '/HoSoDangKyDeTai' $teacher).StatusCode -eq 200)
    foreach ($path in @('/?pageSize=0','/?pageSize=-3','/?page=999','/?page=-1','/DeTai?searchTerm=zzzzzz')) {
        Check "Pagination/search boundary $path" ((Get $path $anonymous).StatusCode -eq 200)
    }
    $page = Get '/DeTai?searchTerm=a&sortBy=handangky_desc' $anonymous
    Check 'Paging preserves filters' ($page.Content.Contains('sortBy=handangky_desc') -and $page.Content.Contains('searchTerm='))
    $page = Get '/DeTai/Details/1' $student
    Check 'Student does not see edit/delete actions' (!$page.Content.Contains('href="/DeTai/Edit/') -and !$page.Content.Contains('href="/DeTai/Delete/'))
    $page = Post '/BoMon/Create' @{TenBoMon='Công nghệ phần mềm';TrangThai='true'} $admin '/BoMon/Create'
    Check 'Duplicate department blocked' ((Text $page).Contains('Tên bộ môn đã tồn tại'))
    $page = Post '/BoMon/Delete/1' @{} $admin '/BoMon/Delete/1'
    Check 'Department with topics retained' ((Sql 'SELECT COUNT(*) FROM BoMon WHERE MaBoMon=1') -eq '1')
    $start = (Get-Date).AddDays(-1).ToString('yyyy-MM-dd')
    $end = (Get-Date).AddDays(30).ToString('yyyy-MM-dd')
    $topic = @{TenDeTai='QA de tai nghiep vu';MaBoMon='1';SoNhomToiDa='1';LinhVucNghienCuu='QA';DiemTrungBinhToiThieu='2';NgayBatDauDangKy=$start;HanDangKy=$end;TrangThai='Đang mở đăng ký'}
    $invalid = $topic.Clone(); $invalid.HanDangKy=(Get-Date).AddDays(-5).ToString('yyyy-MM-dd')
    $page = Post '/DeTai/Create' $invalid $teacher '/DeTai/Create'
    Check 'Invalid registration date blocked' ((Text $page).Contains('Hạn đăng ký phải sau'))
    $invalid = $topic.Clone(); $invalid.MaBoMon='999999'
    $page = Post '/DeTai/Create' $invalid $teacher '/DeTai/Create'
    Check 'Unknown department blocked' ((Text $page).Contains('bộ môn đang hoạt động'))
    $page = Post '/DeTai/Create' $topic $teacher '/DeTai/Create'
    $topicId = Sql "SELECT MaDeTai FROM DeTai WHERE TenDeTai=N'QA de tai nghiep vu'"
    Check 'Topic created through HTTP' ($topicId -match '^\d+$')
    $topic.MaDeTai=$topicId; $topic.TenDeTai='QA de tai da sua'
    $page = Post "/DeTai/Edit/$topicId" $topic $teacher "/DeTai/Edit/$topicId"
    Check 'Topic edited through HTTP' ((Sql "SELECT TenDeTai FROM DeTai WHERE MaDeTai=$topicId") -eq 'QA de tai da sua')
    $profile = Get '/HoSoCaNhan/Edit' $student
    $version = Hidden $profile.Content 'Version'
    $page = Post '/HoSoCaNhan/Edit' @{HoTen='Nguyen Minh Anh QA';Version=$version;Email='sv01@example.test'} $student '/HoSoCaNhan/Edit'
    Check 'Profile name synchronized with account' ((Sql "SELECT HoTen FROM TaiKhoan WHERE TenDangNhap='sv01'") -eq 'Nguyen Minh Anh QA')
    $page = Post '/HoSoCaNhan/Edit' @{HoTen='Stale update';Version=$version} $student '/HoSoCaNhan/Edit'
    Check 'Stale profile version blocked' ((Text $page).Contains('Thông tin đã thay đổi'))
    $page = Post '/HoSoSinhVien/Create' @{MaDeTai=$topicId;DeCuongSoBo='De cuong kiem thu luong nghiep vu'} $student "/HoSoSinhVien/Create?maDeTai=$topicId"
    $dossierId = Sql "SELECT MaHoSo FROM HoSoDangKyDeTai WHERE MaDeTai=$topicId AND MaSinhVien=(SELECT MaSinhVien FROM SinhVien WHERE MaTaiKhoan=(SELECT MaTaiKhoan FROM TaiKhoan WHERE TenDangNhap='sv01'))"
    Check 'New submission starts pending' ((Sql "SELECT TrangThai FROM HoSoDangKyDeTai WHERE MaHoSo=$dossierId") -eq 'Chờ duyệt')
    $page = Post '/HoSoSinhVien/Create' @{MaDeTai=$topicId;DeCuongSoBo='De cuong nop trung'} $student "/HoSoSinhVien/Create?maDeTai=$topicId"
    Check 'Duplicate active submission blocked' ((Text $page).Contains('đã có hồ sơ đang xử lý'))
    Check 'Own dossier URL cannot expose other student' ((Get '/HoSoSinhVien/Details/2' $student).StatusCode -eq 404)
    foreach ($id in @(3,4,5,6)) {
        $page = Post '/HoSoSinhVien/Create' @{MaDeTai="$id";DeCuongSoBo='Khong duoc nop vao de tai khong hop le'} $student "/HoSoSinhVien/Create?maDeTai=$id"
        Check "Submission unavailable topic $id blocked" ((Text $page).Contains('ngoài thời hạn nhận hồ sơ'))
    }
    $page = Post '/HoSoDangKyDeTai/Review' @{MaHoSo=$dossierId;KetQuaXetDuyet='Được giao đề tài';NhanXetXetDuyet='Khong duoc nhay trang thai'} $teacher "/HoSoDangKyDeTai/Review/$dossierId"
    Check 'Illegal state transition blocked' ((Sql "SELECT TrangThai FROM HoSoDangKyDeTai WHERE MaHoSo=$dossierId") -eq 'Chờ duyệt')
    $page = Post '/HoSoDangKyDeTai/Review' @{MaHoSo=$dossierId;KetQuaXetDuyet='Đạt xét duyệt';NhanXetXetDuyet='Da doi chieu dieu kien va de cuong'} $teacher "/HoSoDangKyDeTai/Review/$dossierId"
    Check 'Lecturer approves with processing metadata' ((Sql "SELECT COUNT(*) FROM HoSoDangKyDeTai WHERE MaHoSo=$dossierId AND TrangThai=N'Đạt xét duyệt' AND NgayXuLy IS NOT NULL AND NhanXetXetDuyet IS NOT NULL") -eq '1')
    $page = Post '/LichBaoVeDeCuong/Create' @{MaHoSo='39';ThoiGianBatDau='2030-01-01T09:00';ThoiGianKetThuc='2030-01-01T10:00';DiaDiemHoacLienKet='Phòng A101';GiangVienPhanBien='TS. Lê Văn C'} $teacher '/LichBaoVeDeCuong'
    Check 'Rejected dossier cannot be scheduled' ((Sql 'SELECT COUNT(*) FROM LichBaoVeDeCuong WHERE MaHoSo=39') -eq '0')
    $when=(Get-Date).AddDays(40).ToString('yyyy-MM-dd')
    $schedule=@{MaHoSo=$dossierId;ThoiGianBatDau="${when}T09:00";ThoiGianKetThuc="${when}T10:00";DiaDiemHoacLienKet='Phòng A101';GiangVienPhanBien='TS. Lê Văn C'}
    $bad=$schedule.Clone(); $bad.ThoiGianKetThuc="${when}T08:00"
    $page = Post '/LichBaoVeDeCuong/Create' $bad $teacher "/LichBaoVeDeCuong/Create?maHoSo=$dossierId"
    Check 'Schedule end before start blocked' ((Text $page).Contains('kết thúc phải sau'))
    $bad=$schedule.Clone(); $bad.ThoiGianBatDau=(Get-Date).AddDays(-2).ToString('yyyy-MM-ddT09:00'); $bad.ThoiGianKetThuc=(Get-Date).AddDays(-2).ToString('yyyy-MM-ddT10:00')
    $page = Post '/LichBaoVeDeCuong/Create' $bad $teacher "/LichBaoVeDeCuong/Create?maHoSo=$dossierId"
    Check 'Schedule in past blocked' ((Text $page).Contains('không được nằm trong quá khứ'))
    $page = Post '/LichBaoVeDeCuong/Create' $schedule $teacher "/LichBaoVeDeCuong/Create?maHoSo=$dossierId"
    $scheduleId=Sql "SELECT MaLichBaoVeDeCuong FROM LichBaoVeDeCuong WHERE MaHoSo=$dossierId"
    Check 'Schedule created and dossier synchronized' ((Sql "SELECT TrangThai FROM HoSoDangKyDeTai WHERE MaHoSo=$dossierId") -eq 'Chờ bảo vệ đề cương')
    $form = Get "/HoSoSinhVien/Details/$dossierId" $student
    $page = Post "/HoSoSinhVien/Cancel/$dossierId" @{version=(Hidden $form.Content 'version')} $student '/HoSoSinhVien'
    Check 'Scheduled dossier cannot be cancelled by student' ((Sql "SELECT TrangThai FROM HoSoDangKyDeTai WHERE MaHoSo=$dossierId") -eq 'Chờ bảo vệ đề cương')
    # Cùng sinh viên, giảng viên hoặc phòng: kiểm tra riêng từng nhánh trùng khoảng thời gian.
    $existingId=Sql "SELECT TOP 1 MaHoSo FROM HoSoDangKyDeTai WHERE TrangThai=N'Đạt xét duyệt' ORDER BY MaHoSo"
    foreach ($case in @(@('Phòng A102','TS. Lê Văn C','Giảng viên phản biện đã có lịch trùng'),@('Phòng A101','ThS. Phạm Thị D','Phòng bảo vệ đã có lịch trùng'))) {
        $bad=$schedule.Clone();$bad.MaHoSo=$existingId;$bad.DiaDiemHoacLienKet=$case[0];$bad.GiangVienPhanBien=$case[1];$bad.ThoiGianBatDau="${when}T09:30";$bad.ThoiGianKetThuc="${when}T10:30"
        $page=Post '/LichBaoVeDeCuong/Create' $bad $teacher "/LichBaoVeDeCuong/Create?maHoSo=$existingId"
        Check $case[2] ((Text $page).Contains($case[2]))
    }
    $page=Post "/LichBaoVeDeCuong/HoanThanh/$scheduleId" @{} $teacher '/LichBaoVeDeCuong'
    Check 'Future defense cannot be completed early' ((Sql "SELECT TrangThai FROM LichBaoVeDeCuong WHERE MaLichBaoVeDeCuong=$scheduleId") -eq 'Đã lên lịch')
    $page=Post "/LichBaoVeDeCuong/Huy/$scheduleId" @{} $teacher '/LichBaoVeDeCuong'
    Check 'Cancel schedule returns dossier to approved' ((Sql "SELECT TrangThai FROM HoSoDangKyDeTai WHERE MaHoSo=$dossierId") -eq 'Đạt xét duyệt')
    $page=Post '/LichBaoVeDeCuong/Create' $schedule $teacher "/LichBaoVeDeCuong/Create?maHoSo=$dossierId"
    Check 'Cancelled schedule does not block rescheduling' ((Sql "SELECT COUNT(*) FROM LichBaoVeDeCuong WHERE MaHoSo=$dossierId AND TrangThai<>N'Đã hủy'") -eq '1')
    $pastId=Sql "SELECT TOP 1 l.MaLichBaoVeDeCuong FROM LichBaoVeDeCuong l JOIN HoSoDangKyDeTai h ON h.MaHoSo=l.MaHoSo WHERE l.TrangThai=N'Đã lên lịch' AND l.ThoiGianKetThuc<GETDATE() AND h.TrangThai=N'Chờ bảo vệ đề cương'"
    $page=Post "/LichBaoVeDeCuong/HoanThanh/$pastId" @{} $teacher '/LichBaoVeDeCuong'
    Check 'Complete elapsed defense updates dossier' ((Sql "SELECT COUNT(*) FROM LichBaoVeDeCuong l JOIN HoSoDangKyDeTai h ON l.MaHoSo=h.MaHoSo WHERE l.MaLichBaoVeDeCuong=$pastId AND l.TrangThai=N'Đã hoàn thành' AND h.TrangThai=N'Đã bảo vệ đề cương'") -eq '1')
    $resultId=Sql "SELECT TOP 1 MaHoSo FROM HoSoDangKyDeTai WHERE TrangThai=N'Đã bảo vệ đề cương' ORDER BY MaHoSo"
    $page=Post '/KetQuaGiaoDeTai/Create' @{MaHoSo=$dossierId;DiemDanhGia='85';KetQua='Được giao đề tài'} $teacher '/KetQuaGiaoDeTai'
    Check 'Final result before defense blocked' ((Sql "SELECT COUNT(*) FROM KetQuaGiaoDeTai WHERE MaHoSo=$dossierId") -eq '0')
    $page=Post '/KetQuaGiaoDeTai/Create' @{MaHoSo=$resultId;DiemDanhGia='101';KetQua='Được giao đề tài'} $teacher "/KetQuaGiaoDeTai/Create?maHoSo=$resultId"
    Check 'Score outside 0-100 blocked' ((Sql "SELECT COUNT(*) FROM KetQuaGiaoDeTai WHERE MaHoSo=$resultId") -eq '0')
    $page=Post '/KetQuaGiaoDeTai/Create' @{MaHoSo=$resultId;DiemDanhGia='85';KetQua='Được giao đề tài';NhanXet='Da bao ve, du dieu kien'} $teacher "/KetQuaGiaoDeTai/Create?maHoSo=$resultId"
    Check 'Result recorded and dossier synchronized' ((Sql "SELECT TrangThai FROM HoSoDangKyDeTai WHERE MaHoSo=$resultId") -eq 'Được giao đề tài')
    $inactive = Login 'sv29' 'sv123456' 'SinhVien'
    $page=Post '/HoSoSinhVien/Create' @{MaDeTai=$topicId;DeCuongSoBo='Sinh vien ngung hoat dong'} $inactive "/HoSoSinhVien/Create?maDeTai=$topicId"
    Check 'Inactive student cannot submit' ((Text $page).Contains('bị ngừng hoạt động'))
    $student2=Login 'sv02' 'sv123456' 'SinhVien'
    $form=Get '/HoSoSinhVien/Details/2' $student2
    $page=Post '/HoSoSinhVien/Cancel/2' @{version=(Hidden $form.Content 'version')} $student2 '/HoSoSinhVien'
    Check 'Student can cancel own pending dossier' ((Sql 'SELECT TrangThai FROM HoSoDangKyDeTai WHERE MaHoSo=2') -eq 'Đã hủy')
    Check 'Cancelled dossier retains history' ((Sql 'SELECT COUNT(*) FROM HoSoDangKyDeTai WHERE MaHoSo=2') -eq '1')
    $topic2=$topic.Clone();$topic2.Remove('MaDeTai');$topic2.TenDeTai='QA trung lich sinh vien'
    $page=Post '/DeTai/Create' $topic2 $teacher '/DeTai/Create'
    $topic2Id=Sql "SELECT MaDeTai FROM DeTai WHERE TenDeTai=N'QA trung lich sinh vien'"
    $page=Post '/HoSoSinhVien/Create' @{MaDeTai=$topic2Id;DeCuongSoBo='Kiem tra trung lich cua cung sinh vien'} $student "/HoSoSinhVien/Create?maDeTai=$topic2Id"
    $dossier2Id=Sql "SELECT MaHoSo FROM HoSoDangKyDeTai WHERE MaDeTai=$topic2Id"
    $page=Post '/HoSoDangKyDeTai/Review' @{MaHoSo=$dossier2Id;KetQuaXetDuyet='Đạt xét duyệt';NhanXetXetDuyet='De cuong dat'} $teacher "/HoSoDangKyDeTai/Review/$dossier2Id"
    $bad=$schedule.Clone();$bad.MaHoSo=$dossier2Id;$bad.GiangVienPhanBien='TS. Hoàng Văn E';$bad.DiaDiemHoacLienKet='Phòng A201';$bad.ThoiGianBatDau="${when}T09:30";$bad.ThoiGianKetThuc="${when}T10:30"
    $page=Post '/LichBaoVeDeCuong/Create' $bad $teacher "/LichBaoVeDeCuong/Create?maHoSo=$dossier2Id"
    Check 'Same student overlapping defense blocked' ((Text $page).Contains('Sinh viên đã có lịch bảo vệ trùng'))
    $page=Post '/KetQuaGiaoDeTai/Create' @{MaHoSo='27';DiemDanhGia='85';KetQua='Được giao đề tài'} $teacher '/KetQuaGiaoDeTai/Create?maHoSo=27'
    Check 'First allocation reaches one-group limit' ((Sql "SELECT COUNT(*) FROM HoSoDangKyDeTai WHERE MaDeTai=14 AND TrangThai=N'Được giao đề tài'") -eq '1')
    $page=Post '/KetQuaGiaoDeTai/Create' @{MaHoSo='28';DiemDanhGia='90';KetQua='Được giao đề tài'} $teacher '/KetQuaGiaoDeTai/Create?maHoSo=28'
    Check 'Allocation beyond capacity blocked' ((Text $page).Contains('đạt số nhóm tối đa'))
    Check 'Other dossier remains after capacity reached' ((Sql "SELECT TrangThai FROM HoSoDangKyDeTai WHERE MaHoSo=28") -eq 'Đã bảo vệ đề cương')
    $page=Post '/KetQuaGiaoDeTai/DongDeTai' @{maDeTai='14'} $teacher '/KetQuaGiaoDeTai'
    Check 'Full topic can be closed without deleting dossiers' ((Sql 'SELECT TrangThai FROM DeTai WHERE MaDeTai=14') -eq 'Đã đóng')
    $page=Post '/SinhVien/Create' @{HoTen='QA Sinh vien CRUD';Email='qa@example.test';TrangThai='true'} $admin '/SinhVien/Create'
    $crudId=Sql "SELECT MaSinhVien FROM SinhVien WHERE HoTen=N'QA Sinh vien CRUD'"
    Check 'Admin creates student' ($crudId -match '^\d+$')
    $form=Get "/SinhVien/Edit/$crudId" $admin
    $page=Post "/SinhVien/Edit/$crudId" @{HoTen='QA Sinh vien da sua';Version=(Hidden $form.Content 'Version');TrangThai='true'} $admin "/SinhVien/Edit/$crudId"
    Check 'Admin edits student' ((Sql "SELECT HoTen FROM SinhVien WHERE MaSinhVien=$crudId") -eq 'QA Sinh vien da sua')
    $form=Get "/SinhVien/Delete/$crudId" $admin
    $page=Post "/SinhVien/Delete/$crudId" @{version=(Hidden $form.Content 'version')} $admin "/SinhVien/Delete/$crudId"
    Check 'Admin deletes student without dossier' ((Sql "SELECT COUNT(*) FROM SinhVien WHERE MaSinhVien=$crudId") -eq '0')
    foreach($loai in @('bomon','hosotheodetai','hosotheotrangthai','datxetduyet','topdetai','giaotheobomon','hosotheothang','lichtheothang','tylexetduyet','tylegiao')) {
        $page=Get "/ThongKe?loai=$loai" $teacher
        Check "LINQ report $loai" ($page.StatusCode -eq 200 -and !(Text $page).Contains('Không thể hiển thị thống kê') -and !(Text $page).Contains('Loại thống kê không hợp lệ'))
    }
    $page=Get '/ThongKe/Dashboard' $teacher
    $count=Sql 'SELECT COUNT(*) FROM HoSoDangKyDeTai'
    Check 'Dashboard reflects dossier changes' ($page.Content.Contains("data-counter=`"$count`""))
    $page=Post '/DeTai/Delete/1' @{} $teacher '/DeTai/Delete/1'
    Check 'Topic history retained on delete' ((Sql 'SELECT COUNT(*) FROM DeTai WHERE MaDeTai=1') -eq '1')
    $page=Post '/Account/Logout' @{} $student '/HoSoSinhVien'
    Check 'Logout clears access' ((Get '/HoSoCaNhan' $student).BaseResponse.RequestMessage.RequestUri.AbsolutePath -eq '/Account/Login')
    Write-Output "TOTAL PASSED: $($results.Count)"
} finally {
    $out=Join-Path $PSScriptRoot '../artifacts'
    New-Item -ItemType Directory -Path $out -Force | Out-Null
    $results | ConvertTo-Json | Set-Content (Join-Path $out 'verification.json') -Encoding utf8
}
