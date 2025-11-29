using System;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace SpecFlowPlaywright.Drivers
{
  public class Driver  : IDisposable
  {
    private readonly Task<IPage> _page;
    private IBrowser? _browser;
    private IPlaywright? _playwright;

    public Driver()
    {
        _page = InitializePlaywright();
    }

    public IPage Page => _page.Result;
    
    public void Dispose()
    {
      _browser?.CloseAsync().GetAwaiter().GetResult();
      _playwright?.Dispose();
    }

    private async Task<IPage> InitializePlaywright()
    {
        // Playwright 
        _playwright = await Playwright.CreateAsync();
        // Browser
        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = false
        });

        // Page
        return await _browser.NewPageAsync();
    }
  }
}