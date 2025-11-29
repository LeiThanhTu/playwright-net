
namespace PlaywrightDemo.Pages
{
    using Microsoft.Playwright;

    public class LoginPage
    {
        private readonly IPage _page;
        public LoginPage(IPage page) => _page = page;

        private ILocator _lnkLogin => _page.Locator("text=Login");

        private ILocator _txtUsername => _page.Locator("#UserName");
        private ILocator _txtPassword => _page.Locator("#Password");
        private ILocator _btnLogin => _page.Locator("text=Log in");
        private ILocator _lnkEmployeeDetails => _page.Locator("text=Employee Details");
        private ILocator _lnkEmployeeLists => _page.Locator("text=Employee List");

      public async Task ClickLogin()
    {
        await _lnkLogin.ClickAsync();
    }
        public async Task ClickEmployeeList() => await _lnkEmployeeLists.ClickAsync();
        public async Task Login(string username, string password)
        {
            await _txtUsername.FillAsync(username);
            await _txtPassword.FillAsync(password);
            await _btnLogin.ClickAsync();
        }

        public async Task<bool> IsEmployeeDetailExists() => await _lnkEmployeeLists.IsVisibleAsync();
        
    }
}