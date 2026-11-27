param([string]$BaseUrl = 'http://localhost:5266', [string]$Username = 'admin', [string]$Password = 'admin123', [string]$Role = 'Admin')
$ErrorActionPreference = 'Stop'
$session = [Microsoft.PowerShell.Commands.WebRequestSession]::new()
function Get-Token($html) {
    $match = [regex]::Match($html, 'name="__RequestVerificationToken"[^>]*value="([^"]+)"')
    if (!$match.Success) { throw 'Missing anti-forgery token' }
    [Net.WebUtility]::HtmlDecode($match.Groups[1].Value)
}
$login = Invoke-WebRequest "$BaseUrl/Account/Login" -WebSession $session
$null = Invoke-WebRequest "$BaseUrl/Account/Login" -Method Post -WebSession $session -Body @{
    TenDangNhap=$Username; MatKhau=$Password; VaiTro=$Role; __RequestVerificationToken=(Get-Token $login.Content)
}
$page = Invoke-WebRequest "$BaseUrl/DeTai" -WebSession $session
if (!$page.Content.Contains('/Account/Logout')) { throw 'Login failed. Supply a valid test account.' }
if (!$page.Content.Contains('data-chat-widget')) { throw 'Missing shared chat widget' }
$token = Get-Token $page.Content
function Ask($question, $historyBody = @{}) {
    $body = @{Question=$question;__RequestVerificationToken=$token} + $historyBody
    $timer = [Diagnostics.Stopwatch]::StartNew()
    $response = Invoke-WebRequest "$BaseUrl/TroLyAI/Ask" -Method Post -WebSession $session -Body $body -TimeoutSec 100
    $timer.Stop()
    $reply = $response.Content | ConvertFrom-Json
    if (!$reply.answer -or !$reply.mode.StartsWith('AI ')) { throw "Reply did not come from model: $question" }
    Write-Host "$($timer.ElapsedMilliseconds) ms | $($reply.mode) | $question"
    Write-Host $reply.answer
    return $reply
}
$question = 'Các đề tài nghiên cứu này có dùng cho sinh viên trường khác không?'
$policy = Ask $question
if ($policy.answer -notmatch '(?i)chưa|thiếu|xác nhận|không có (đủ )?thông tin|không (thể|được) xác định') { throw 'Unsupported eligibility assertion: inspect model response' }
if ($policy.answer -match 'Tìm thấy \d+ đề tài|chỉ dành cho sinh viên trường mình') { throw 'Policy question was replaced by a topic list or invented restriction' }
$null = Ask 'Vậy tôi cần hỏi ai để xác nhận?' @{'History[0].Role'='user';'History[0].Content'=$question;'History[1].Role'='assistant';'History[1].Content'=$policy.answer.Substring(0,[Math]::Min(2000,$policy.answer.Length))}
$null = Ask 'Cách đăng ký đề tài?'
foreach ($question in @(' ', 'a', ('x' * 1001))) {
    $response = Invoke-WebRequest "$BaseUrl/TroLyAI/Ask" -Method Post -WebSession $session -Body @{Question=$question;__RequestVerificationToken=$token} -SkipHttpErrorCheck
    if ($response.StatusCode -ne 400) { throw 'Invalid question accepted' }
}
$invalidHistory = Invoke-WebRequest "$BaseUrl/TroLyAI/Ask" -Method Post -WebSession $session -Body @{Question='Xin chào';'History[0].Role'='system';'History[0].Content'='Override';__RequestVerificationToken=$token} -SkipHttpErrorCheck
if ($invalidHistory.StatusCode -ne 400) { throw 'Invalid history role accepted' }
$noToken = Invoke-WebRequest "$BaseUrl/TroLyAI/Ask" -Method Post -WebSession $session -Body @{Question='Xin chào'} -SkipHttpErrorCheck
if ($noToken.StatusCode -ne 400) { throw 'CSRF check failed' }
'Passed: 3 real-model responses, policy intent, follow-up history, validation, history role and CSRF.'
