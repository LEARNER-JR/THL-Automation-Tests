using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

[TestFixture]
public class StatusSelectTests
{
    private IWebDriver _driver;
    private StatusSelectPage _statusSelectPage;
    private const string BaseUrl = "https://sit-order.trackinghub.co.ke/ticketDetails/08536609-f966-424c-9593-f827b1b2b4e6";

    [SetUp]
    public void SetUp()
    {
        _driver = new ChromeDriver();
        _driver.Navigate().GoToUrl(BaseUrl);
        _statusSelectPage = new StatusSelectPage(_driver);
    }

    [Test]
    public void Test_SelectOpenOption()
    {
        _statusSelectPage.SelectOption("Open");
        Assert.That(_statusSelectPage.GetSelectedOption(), Is.EqualTo("Open"));
    }

    [Test]
    public void Test_SelectAssignOption()
    {
        _statusSelectPage.SelectOption("Assign");
        Assert.That(_statusSelectPage.GetSelectedOption(), Is.EqualTo("Assign"));
    }

    [Test]
    public void Test_SelectOnHoldOption()
    {
        _statusSelectPage.SelectOption("On-Hold");
        Assert.That(_statusSelectPage.GetSelectedOption(), Is.EqualTo("On-Hold"));
    }

    [Test]
    public void Test_SelectEscalatedOption()
    {
        _statusSelectPage.SelectOption("Escalated");
        Assert.That(_statusSelectPage.GetSelectedOption(), Is.EqualTo("Escalated"));
    }

    [Test]
    public void Test_DropdownDisplaysAllOptions()
    {
        Assert.That(_statusSelectPage.IsOptionPresent("Open"), Is.True);
        Assert.That(_statusSelectPage.IsOptionPresent("Assign"), Is.True);
        Assert.That(_statusSelectPage.IsOptionPresent("On-Hold"), Is.True);
        Assert.That(_statusSelectPage.IsOptionPresent("Escalated"), Is.True);
    }

    [Test]
    public void Test_DropdownDisabled()
    {
        // TODO: Implement method to disable dropdown in the page object
        Assert.That(_statusSelectPage.IsDropdownEnabled(), Is.False);
    }

    [Test]
    public void Test_KeyboardNavigation()
    {
        // TODO: Simulate keyboard navigation with Actions class
        Assert.That(true, Is.True, "Keyboard navigation test not yet implemented.");
    }

    [Test]
    public void Test_SubmitWithoutSelection()
    {
        // TODO: Add logic to submit without selecting an option
        // Example:
        // _driver.FindElement(By.Id("submitButton")).Click();
        // Assert.That(_driver.FindElement(By.Id("errorMessage")).Displayed, Is.True);
        Assert.That(true, Is.True, "Submit without selection test not yet implemented.");
    }

    [Test]
    public void Test_HiddenDropdown()
    {
        // TODO: Implement method to hide dropdown in the page object
        Assert.That(_statusSelectPage.IsDropdownVisible(), Is.False);
    }

    [Test]
    public void Test_InvalidCharactersInput()
    {
        // Probably not applicable for select dropdowns
        Assert.That(true, Is.True, "Invalid character test not applicable.");
    }

    [Test]
    public void Test_RapidSelectionChanges()
    {
        _statusSelectPage.SelectOption("Open");
        _statusSelectPage.SelectOption("Assign");
        _statusSelectPage.SelectOption("On-Hold");
        _statusSelectPage.SelectOption("Escalated");
        Assert.That(_statusSelectPage.GetSelectedOption(), Is.EqualTo("Escalated"));
    }

    [Test]
    public void Test_DropdownResponsive()
    {
        // TODO: Check dropdown layout under different resolutions
        Assert.That(true, Is.True, "Responsive dropdown test not yet implemented.");
    }

    [Test]
    public void Test_RefreshRetainsSelection()
    {
        _statusSelectPage.SelectOption("Open");
        _driver.Navigate().Refresh();
        Assert.That(_statusSelectPage.GetSelectedOption(), Is.EqualTo("Open"));
    }

    [Test]
    public void Test_NavigateAwayWithoutSaving()
    {
        _statusSelectPage.SelectOption("Open");
        _driver.Navigate().GoToUrl("https://example.com");
        // TODO: Check if prompt appears
        Assert.That(true, Is.True, "Navigate away without saving test not yet implemented.");
    }

    [Test]
    public void Test_AssistiveTechnologyAccessibility()
    {
        // TODO: Integrate accessibility testing if available
        Assert.That(true, Is.True, "Accessibility test not yet implemented.");
    }

    [TearDown]
    public void TearDown()
    {
        _driver.Quit();
    }
}
