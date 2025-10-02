using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;

public class StatusSelectPage
{
    private readonly IWebDriver _driver;
    private WebDriverWait _wait;

    public StatusSelectPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    private IWebElement StatusSelect =>
        _wait.Until(d => d.FindElement(By.Id("statusSelect")));

    public void SelectOption(string optionValue)
    {
        var selectElement = new SelectElement(StatusSelect);
        selectElement.SelectByValue(optionValue);
    }

    public string GetSelectedOption()
    {
        var selectElement = new SelectElement(StatusSelect);
        return selectElement.SelectedOption.Text;
    }

    public bool IsDropdownEnabled()
    {
        return StatusSelect.Enabled;
    }

    public bool IsDropdownVisible()
    {
        return StatusSelect.Displayed;
    }

    public bool IsOptionPresent(string optionValue)
    {
        var selectElement = new SelectElement(StatusSelect);
        return selectElement.Options.Any(o => o.GetAttribute("value") == optionValue);
    }
}
