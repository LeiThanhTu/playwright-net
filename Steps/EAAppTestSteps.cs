using System;
using System.Threading.Tasks;
using PlaywrightDemo.Pages;
using Reqnroll;
using SpecFlowPlaywright.Drivers;
using FluentAssertions;

namespace MyNamespace
{
	[Binding]
	public sealed class EAAppTestSteps
	{

		private readonly Driver _driver;
		private readonly LoginPage _loginPage;

		public EAAppTestSteps(Driver driver)
		{
			_driver = driver;
			_loginPage = new LoginPage(_driver.Page);
		}

		[Given(@"I navigate to application")]
		public async Task GivenInavigatetoapplication()
		{
			await _driver.Page.GotoAsync("http://www.eaapp.somee.com");
		}

		[Given(@"I click login link")]
		public async Task GivenIclickloginlink()
		{
			await _loginPage.ClickLogin();
		}

		[Given(@"I enter following login details")]
		public async Task GivenIenterfollowinglogindetails(Table table)
		{
			var row = table.Rows[0];

			var username = row["username"];
			var password = row["password"];

			await _loginPage.Login(username, password);
		}

		[Then(@"I see Employee Lists")]
		public async Task ThenIseeEmployeeLists()
		{
			var isExist = await _loginPage.IsEmployeeDetailExists();
			isExist.Should().Be(true);
		}

	}
}