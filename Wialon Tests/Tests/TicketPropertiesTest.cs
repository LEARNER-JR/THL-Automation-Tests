using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System.Drawing;

[TestFixture]
public class TicketPropertiesTest
{
    private IWebDriver driver;
    private TicketPropertiesPage ticketPropertiesPage;
    private const string baseUrl = "https://sit-order.trackinghub.co.ke/ticketDetails/08536609-f966-424c-9593-f827b1b2b4e6";

    [SetUp]
    public void SetUp()
    {
        driver = new ChromeDriver();
        driver.Navigate().GoToUrl(baseUrl);
        ticketPropertiesPage = new TicketPropertiesPage(driver);
    }

    [Test]
    public void VerifyStatusSelection()
    {
        ticketPropertiesPage.SelectStatus("Open");
        Assert.That(ticketPropertiesPage.StatusDropdown.SelectedOption.Text, Is.EqualTo("Open"));

        ticketPropertiesPage.SelectStatus("Assign");
        Assert.That(ticketPropertiesPage.StatusDropdown.SelectedOption.Text, Is.EqualTo("Assign"));
    }

    [Test]
    public void TestContactInfoSection()
    {
        ticketPropertiesPage.ToggleSection(ticketPropertiesPage.ContactInfoSection);
        Assert.That(ticketPropertiesPage.GetContactInfo(), Does.Contain("Created By: STEVE"));
    }

    [Test]
    public void TestTicketInformationSection()
    {
        ticketPropertiesPage.ToggleSection(ticketPropertiesPage.TicketInformationSection);
        Assert.That(ticketPropertiesPage.GetTicketInformation(), Does.Contain("Job Type: INSTALLATION"));
    }

    [Test]
    public void TestTechnicianCommentsSection()
    {
        ticketPropertiesPage.ToggleSection(ticketPropertiesPage.TechnicianCommentsSection);
        Assert.That(ticketPropertiesPage.GetTechnicianComments().Trim(), Is.EqualTo("No comments yet"));
    }

    [Test]
    public void TestAdditionalInformationSection()
    {
        ticketPropertiesPage.ToggleSection(ticketPropertiesPage.AdditionalInformationSection);
        Assert.That(ticketPropertiesPage.GetAdditionalInformation(), Does.Contain("Priority: HIGH"));
    }

    [Test]
    public void TestStatusPersistenceOnRefresh()
    {
        ticketPropertiesPage.SelectStatus("Open");
        driver.Navigate().Refresh();
        Assert.That(ticketPropertiesPage.StatusDropdown.SelectedOption.Text, Is.EqualTo("Open"));
    }

    [Test]
    public void TestMultipleSectionsExpanded()
    {
        ticketPropertiesPage.ToggleSection(ticketPropertiesPage.ContactInfoSection);
        ticketPropertiesPage.ToggleSection(ticketPropertiesPage.TicketInformationSection);

        Assert.That(ticketPropertiesPage.GetContactInfo(), Does.Contain("Created By: STEVE"));
        Assert.That(ticketPropertiesPage.GetTicketInformation(), Does.Contain("Job Type: INSTALLATION"));
    }

    [Test]
    public void TestResponsiveDesign()
    {
        driver.Manage().Window.Size = new Size(768, 1024); // Simulate tablet size
        Assert.That(ticketPropertiesPage.ContactInfoSection.Displayed, Is.True);
    }

    [TearDown]
    public void TearDown()
    {
        driver.Quit();
    }
}
