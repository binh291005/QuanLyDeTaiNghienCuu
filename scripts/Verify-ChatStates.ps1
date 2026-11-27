param([string]$BaseUrl = 'http://localhost:5267')
$ErrorActionPreference = 'Stop'
$session = [Microsoft.PowerShell.Commands.WebRequestSession]::new()
function Token($html) { [Net.WebUtility]::HtmlDecode([regex]::Match($html, 'name="__RequestVerificationToken"[^>]*value="([^"]+)"').Groups[1].Value) }
$login = Invoke-WebRequest "$BaseUrl/Account/Login" -WebSession $session
$null = Invoke-WebRequest "$BaseUrl/Account/Login" -Method Post -WebSession $session -Body @{TenDangNhap='admin';MatKhau='admin123';VaiTro='Admin';__RequestVerificationToken=(Token $login.Content)}
$page = Invoke-WebRequest "$BaseUrl/DeTai" -WebSession $session
if (!$page.Content.Contains('/Account/Logout')) { throw 'Demo admin login failed' }
$token = Token $page.Content
function Ask($question, $previous = '') {
    $body = @{Question=$question;__RequestVerificationToken=$token}
    if ($previous) { $body['History[0].Role']='user';$body['History[0].Content']=$previous }
    $reply = Invoke-RestMethod "$BaseUrl/TroLyAI/Ask" -Method Post -WebSession $session -Body $body
    if ($reply.mode -ne 'SQL Server') { throw "Expected exact SQL filtering: $question" }
    return $reply
}
foreach ($state in @('Đã đóng','Chưa mở','Tạm dừng')) {
    $url = "$BaseUrl/DeTai?trangThai=$([uri]::EscapeDataString($state))&pageSize=50"
    $html = (Invoke-WebRequest $url -WebSession $session).Content
    $expected = @([regex]::Matches($html, '/DeTai/Details/(\d+)') | ForEach-Object {$_.Groups[1].Value} | Sort-Object -Unique)
    $reply = Ask "Liệt kê các đề tài $state" 'Có bao nhiêu đề tài đang mở?'
    $actual = @($reply.links | ForEach-Object { [regex]::Match($_.url, '/DeTai/Details/(\d+)').Groups[1].Value } | Sort-Object -Unique)
    if (@(Compare-Object $expected $actual).Count) { throw "Wrong states returned: $state" }
    if ($reply.answer -notmatch "Có $($expected.Count) đề tài|không có đề tài") { throw 'Count mismatch' }
    $followup = Ask 'Đó là những đề tài nào?' "Có bao nhiêu đề tài ${state}?"
    $followupIds = @($followup.links | ForEach-Object { [regex]::Match($_.url, '/DeTai/Details/(\d+)').Groups[1].Value } | Sort-Object -Unique)
    if (@(Compare-Object $expected $followupIds).Count) { throw 'Follow-up state mismatch' }
    Write-Output "PASS: $state, $($actual.Count) results match filtered project list; follow-up and overriding old open-state history also match."
}
