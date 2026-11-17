using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace UFN.TestesSistema.Pages;

/// <summary>
/// Representa a página de login do sistema
/// </summary>
public class LoginPage
{
    private const string Url = "https://www.saucedemo.com/";

    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public LoginPage(IWebDriver driver)
    {
        _driver = driver;

        _wait = new WebDriverWait(
            _driver,
            TimeSpan.FromSeconds(10)
        );
    }

    public void Abrir()
    {
        _driver.Navigate().GoToUrl(Url);
    }

    public void RealizarLogin(string usuario, string senha)
    {
        _wait.Until(d =>
            d.FindElement(
                By.CssSelector("[data-test='username']")
            ).Displayed
        );

        _driver.FindElement(
            By.CssSelector("[data-test='username']")
        ).SendKeys(usuario);

        _driver.FindElement(
            By.CssSelector("[data-test='password']")
        ).SendKeys(senha);

        _driver.FindElement(
            By.CssSelector("[data-test='login-button']")
        ).Click();
    }

    public bool EstaNaPaginaDeProdutos()
    {
        return _driver.Url.EndsWith(
            "/inventory.html",
            StringComparison.OrdinalIgnoreCase
        );
    }

    public string ObterTituloPagina()
    {
        _wait.Until(d =>
            d.FindElement(By.ClassName("title")).Displayed
        );

        return _driver.FindElement(
            By.ClassName("title")
        ).Text;
    }

    public string ObterMensagemErro()
    {
        _wait.Until(d =>
            d.FindElement(
                By.CssSelector("[data-test='error']")
            ).Displayed
        );

        return _driver.FindElement(
            By.CssSelector("[data-test='error']")
        ).Text;
    }
}
