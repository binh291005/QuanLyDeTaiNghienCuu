param([string]$BaseUrl = 'http://localhost:5255')
# Smoke test UI qua HTTP, chỉ đăng nhập/đọc trang, không đổi dữ liệu nghiệp vụ.
$ErrorActionPreference = 'Stop'
$checks = [Collections.Generic.List[object]]::new()
function Assert-UI($name, $passed) {
    $checks.Add([pscustomobject]@{ Check = $name; Passed = [bool]$passed })
    if (!$passed) { throw "FAILED: $name" }
}
function Read-Page($path, $session) {
    $page = Invoke-WebRequest ($BaseUrl.TrimEnd('/') + $path) -WebSession $session -SkipHttpErrorCheck
    Assert-UI "HTTP 200 $path" ($page.StatusCode -eq 200)
    return $page.Content
}
function Sign-In($username, $password, $role) {
    $session = [Microsoft.PowerShell.Commands.WebRequestSession]::new()
    $html = Read-Page '/Account/Login' $session
    $token = [Net.WebUtility]::HtmlDecode([regex]::Match($html, 'name="__RequestVerificationToken"[^>]*value="([^"]+)"').Groups[1].Value)
    Assert-UI "Anti-forgery token $role" (![string]::IsNullOrWhiteSpace($token))
    $response = Invoke-WebRequest ($BaseUrl.TrimEnd('/') + '/Account/Login') -Method Post -WebSession $session -Body @{
        TenDangNhap = $username; MatKhau = $password; VaiTro = $role; __RequestVerificationToken = $token
    }
    Assert-UI "Login $role" ($response.Content.Contains('/Account/Logout'))
    return $session
}
$guest = [Microsoft.PowerShell.Commands.WebRequestSession]::new()
foreach ($path in @('/', '/Home', '/Account/Login', '/Account/Register', '/DeTai/Details/1', '/?page=2')) {
    $null = Read-Page $path $guest
}
$filtered = Read-Page '/DeTai?MaBoMon=1' $guest
Assert-UI 'Applied advanced filters remain visible' ($filtered -match 'class="collapse show" id="advancedFilters"')
$empty = Read-Page '/DeTai?searchTerm=zzzzzzzz' $guest
Assert-UI 'Empty state is rendered' ([Net.WebUtility]::HtmlDecode($empty).Contains('Không tìm thấy đề tài nào phù hợp'))
$first = Read-Page '/' $guest
Assert-UI 'Disabled previous page is not a link' ([Net.WebUtility]::HtmlDecode($first).Contains('<span class="page-link" aria-disabled="true" aria-label="Trang trước"'))
Assert-UI 'Results anchor is unique' (([regex]::Matches($first, 'id="research-results"')).Count -eq 1)
foreach ($account in @(@('admin', 'admin123', 'Admin'), @('gv01', 'gv123456', 'GiangVien'), @('sv01', 'sv123456', 'SinhVien'))) {
    $session = Sign-In $account[0] $account[1] $account[2]
    $paths = if ($account[2] -eq 'SinhVien') { @('/HoSoSinhVien', '/HoSoCaNhan', '/TroLyAI') }
        else { @('/ThongKe/Dashboard', '/ThongKe', '/HoSoDangKyDeTai', '/LichBaoVeDeCuong', '/KetQuaGiaoDeTai', '/DeTai/Create', '/TroLyAI') }
    if ($account[2] -eq 'Admin') { $paths += @('/TaiKhoan', '/SinhVien', '/BoMon') }
    foreach ($path in $paths) { $null = Read-Page $path $session }
}
$checks | Format-Table -AutoSize
Write-Output "Passed: $($checks.Count)"
