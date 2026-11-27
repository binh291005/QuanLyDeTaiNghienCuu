param([switch]$InitializeOnly)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
Push-Location $root
try {
    if (!(Get-Command dotnet -ErrorAction SilentlyContinue)) { throw 'Cần cài .NET SDK 10.' }
    if (!(Get-Command SqlLocalDB -ErrorAction SilentlyContinue)) { throw 'Cần SQL Server Express LocalDB, hoặc sửa DefaultConnection để dùng SQL Server có sẵn.' }
    # Dùng instance LocalDB mặc định mà Visual Studio cũng sử dụng; chỉ tạo nếu chưa có.
    $instance = 'MSSQLLocalDB'
    $nativeErrorPreference = $ErrorActionPreference
    $ErrorActionPreference = 'Continue'
    $instancesOutput = @(& SqlLocalDB info 2>&1)
    $instancesExitCode = $LASTEXITCODE
    $ErrorActionPreference = $nativeErrorPreference
    if ($instancesExitCode -ne 0 -or ($instancesOutput -join "`n") -match '(?i)failed|unexpected error|error occurred') {
        throw "LocalDB không đọc được registry instance. Sửa/cài lại SQL Server Express LocalDB rồi chạy lại. Chi tiết: $($instancesOutput -join ' ')"
    }
    $instances = $instancesOutput | ForEach-Object { $_.ToString().Trim() }
    if ($instances -notcontains $instance) {
        $ErrorActionPreference = 'Continue'
        $createOutput = @(& SqlLocalDB create $instance 2>&1)
        $createExitCode = $LASTEXITCODE
        $ErrorActionPreference = $nativeErrorPreference
        if ($createExitCode -ne 0 -or ($createOutput -join "`n") -match '(?i)failed|unexpected error|error occurred') {
            throw "Không tạo được LocalDB instance mặc định MSSQLLocalDB. Chi tiết: $($createOutput -join ' ')"
        }
    }
    $ErrorActionPreference = 'Continue'
    $startOutput = @(& SqlLocalDB start $instance 2>&1)
    $startExitCode = $LASTEXITCODE
    $ErrorActionPreference = $nativeErrorPreference
    if ($startExitCode -ne 0 -or ($startOutput -join "`n") -match '(?i)failed|unexpected error|error occurred') {
        throw "LocalDB instance MSSQLLocalDB không khởi động được. Chi tiết: $($startOutput -join ' ')"
    }
    & dotnet tool restore
    if ($LASTEXITCODE -ne 0) { throw 'Không khôi phục được dotnet-ef.' }
    & dotnet restore
    if ($LASTEXITCODE -ne 0) { throw 'Không khôi phục được package.' }
    & dotnet ef database update --project Nhom4_QLDeTaiNCKH
    if ($LASTEXITCODE -ne 0) { throw 'Migration thất bại. Kiểm tra Connection String và database.' }
    if ($InitializeOnly) {
        & dotnet run --project Nhom4_QLDeTaiNCKH --no-build -- --initialize-only true
    } else {
        & dotnet run --project Nhom4_QLDeTaiNCKH --no-build --launch-profile http
    }
    if ($LASTEXITCODE -ne 0) { throw 'Ứng dụng kết thúc với lỗi.' }
} finally { Pop-Location }
