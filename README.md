## Command List

### Extension Install
.NET Test Explorer
dir bin\Debug -> cd bin\Debug\net8.0 -> powershell .\playwright.ps1 install
dotnet add package Microsoft.Playwright.NUnit
Reqnroll/SpecFlow Steps Definition Generator (With AI Assistant)

HEADED=1 dotnet test

using FluentAssertions;
-> dotnet add package FluentAssertions

### Tạo và mở report:

dotnet build -t:openLastReport

### Test report allure

#### 1. Mở PowerShell (Terminal) và chạy lệnh cài đặt Scoop (nếu chưa có):

Set-ExecutionPolicy RemoteSigned -Scope CurrentCurrentUser
irm get.scoop.sh | iex

#### 2. Sau khi cài Scoop xong, chạy lệnh cài Allure

scoop install allure

#### 3. Chạy test

dotnet test

#### 4. Mở báo cáo trên trình duyệt

allure serve bin/Debug/net8.0/allure-results
