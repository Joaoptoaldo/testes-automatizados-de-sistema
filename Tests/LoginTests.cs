using System;
using System.Globalization;
using System.IO;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using UFN.TestesSistema.Pages;

namespace UFN.TestesSistema.Tests;

/// <summary>
/// Classe de testes para a página de login do sistema
/// </summary>
[TestFixture]
public class LoginTests
{
    private IWebDriver? _driver;
    private LoginPage? _loginPage;

    [SetUp]
    public void SetUp()
    {
        _driver = new ChromeDriver();

        _driver.Manage().Window.Maximize();

        _loginPage = new LoginPage(_driver);

        _loginPage.Abrir();
    }

    [Test]
    [Description("CT01 - Verifica se o login com credenciais válidas redireciona para a página de produtos")]
    public void Login_ComCredenciaisValidas_DeveAbrirPaginaDeProdutos()
    {
        _loginPage!.RealizarLogin(
            "standard_user",
            "secret_sauce"
        );

        Assert.That(
            _loginPage.EstaNaPaginaDeProdutos(),
            Is.True
        );

        Assert.That(
            _loginPage.ObterTituloPagina(),
            Is.EqualTo("Products")
        );
    }

    [Test]
    [Description("CT02 - Verifica se o login com senha incorreta exibe mensagem de erro")]
    public void Login_ComSenhaIncorreta_DeveExibirMensagemDeErro()
    {
        _loginPage!.RealizarLogin(
            "standard_user",
            "senha_incorreta"
        );

        string mensagem = _loginPage.ObterMensagemErro();

        Assert.That(
            mensagem,
            Does.Contain("Username and password do not match")
        );
    }

    [Test]
    [Description("CT03 - Verifica se o login com usuário bloqueado exibe mensagem de bloqueio")]
    public void Login_ComUsuarioBloqueado_DeveExibirMensagemDeBloqueio()
    {
        _loginPage!.RealizarLogin(
            "locked_out_user",
            "secret_sauce"
        );

        string mensagem = _loginPage.ObterMensagemErro();

        Assert.That(
            mensagem,
            Does.Contain("locked out")
        );
    }

    private void SalvarScreenshot()
    {
        if (_driver is not ITakesScreenshot capturador)
        {
            return;
        }

        try
        {
            var contexto = TestContext.CurrentContext;

            string nomeTeste = contexto.Test.Name;

            string resultado = contexto.Result
                .Outcome.Status.ToString()
                .ToUpperInvariant();

            // localiza a raiz do projeto a partir da pasta bin
            string raizProjeto = Path.GetFullPath(
                Path.Combine(
                    AppContext.BaseDirectory,
                    "..",
                    "..",
                    ".."
                )
            );

            string pastaScreenshots = Path.Combine(
                raizProjeto,
                "Evidence",
                "Screenshots"
            );

            Directory.CreateDirectory(pastaScreenshots);

            string timestamp = DateTime.Now.ToString(
                "yyyyMMdd_HHmmssfff",
                CultureInfo.InvariantCulture
            );

            string caminhoArquivo = Path.Combine(
                pastaScreenshots,
                $"{nomeTeste}_{resultado}_{timestamp}.png"
            );

            capturador.GetScreenshot().SaveAsFile(caminhoArquivo);

            TestContext.Out.WriteLine(
                $"Screenshot salvo: {caminhoArquivo}"
            );
        }
        catch (Exception ex)
        {
            // uma falha na captura não deve esconder
            // o resultado original do teste
            TestContext.Out.WriteLine(
                $"Não foi possível salvar o screenshot: {ex.Message}"
            );
        }
    }

    [TearDown]
    public void TearDown()
    {
        try
        {
            SalvarScreenshot();
        }
        finally
        {
            _driver?.Dispose();

            _driver = null;
            _loginPage = null;
        }
    }
}
