using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

public class TicketPropertiesPage
{
    private readonly IWebDriver driver;
    private readonly WebDriverWait wait;

    public TicketPropertiesPage(IWebDriver driver)
    {
        this.driver = driver;
        this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    // Status dropdown as SelectElement
    public SelectElement StatusDropdown =>
        new SelectElement(wait.Until(d => d.FindElement(By.Id("statusSelect"))));

    // Section headers (clickable for toggling)
    public IWebElement ContactInfoHeader =>
        wait.Until(d => d.FindElement(By.XPath("//h2[text()='Contact Info']")));

    public IWebElement TicketInformationHeader =>
        wait.Until(d => d.FindElement(By.XPath("//h2[text()='Ticket Information']")));

    public IWebElement TechnicianCommentsHeader =>
        wait.Until(d => d.FindElement(By.XPath("//h2[text()=\"Technician's Comments\"]")));

    public IWebElement AdditionalInformationHeader =>
        wait.Until(d => d.FindElement(By.XPath("//h2[text()='Additional Information']")));

    // Whole sections (containers)
    public IWebElement ContactInfoSection =>
        wait.Until(d => d.FindElement(By.XPath("//h2[text()='Contact Info']/..")));

    public IWebElement TicketInformationSection =>
        wait.Until(d => d.FindElement(By.XPath("//h2[text()='Ticket Information']/..")));

    public IWebElement TechnicianCommentsSection =>
        wait.Until(d => d.FindElement(By.XPath("//h2[text()=\"Technician's Comments\"]/..")));

    public IWebElement AdditionalInformationSection =>
        wait.Until(d => d.FindElement(By.XPath("//h2[text()='Additional Information']/..")));

    // Methods
    public void SelectStatus(string status) =>
        StatusDropdown.SelectByText(status);

    public void ToggleSection(IWebElement header) =>
        header.Click();

    private string GetSectionText(Func<IWebElement> sectionLocator)
    {
        try { return sectionLocator().Text; }
        catch (NoSuchElementException) { return string.Empty; }
    }

    public string GetContactInfo() => GetSectionText(() => ContactInfoSection);
    public string GetTicketInformation() => GetSectionText(() => TicketInformationSection);
    public string GetTechnicianComments() => GetSectionText(() => TechnicianCommentsSection);
    public string GetAdditionalInformation() => GetSectionText(() => AdditionalInformationSection);

    public bool IsStatusDropdownVisible()
    {
        try { return StatusDropdown.WrappedElement.Displayed; }
        catch (NoSuchElementException) { return false; }
    }

    public bool IsSectionVisible(IWebElement section)
    {
        try { return section.Displayed; }
        catch (NoSuchElementException) { return false; }
    }
}
