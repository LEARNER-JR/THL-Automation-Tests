using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

public class TechnicianPage
{
    private IWebDriver driver;
    private WebDriverWait wait;

    public TechnicianPage(IWebDriver driver)
    {
        this.driver = driver;
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    public IWebElement TechnicianDropdown => wait.Until(d => d.FindElement(By.Id("techname")));
    public IWebElement UnitNameInput => wait.Until(d => d.FindElement(By.Id("unitname")));
    public IWebElement TechnicianPhoneInput => wait.Until(d => d.FindElement(By.Id("techphone")));
    public IWebElement AssignButton => wait.Until(d => d.FindElement(By.Id("saveButtonssss")));
    public IWebElement CloseButton => wait.Until(d => d.FindElement(By.XPath("//button[contains(text(),'Close')]")));

    public void SelectTechnician(string technicianValue)
    {
        var selectElement = new SelectElement(TechnicianDropdown);
        selectElement.SelectByValue(technicianValue);
    }

    public string GetSelectedTechnician()
    {
        return TechnicianDropdown.GetAttribute("value");
    }

    public void SubmitForm()
    {
        AssignButton.Click();
    }

    public bool IsAssignButtonEnabled()
    {
        return AssignButton.Enabled;
    }

    public string GetUnitNameValue()
    {
        return UnitNameInput.GetAttribute("value");
    }

    public string GetTechnicianPhoneValue()
    {
        return TechnicianPhoneInput.GetAttribute("value");
    }
}