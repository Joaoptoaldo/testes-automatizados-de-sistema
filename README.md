# Testes Automatizados de Sistema

Projeto acadêmico desenvolvido para a disciplina de **Teste de Software**, da Universidade Franciscana (UFN).

O objetivo é aplicar automação de testes de sistema utilizando Selenium WebDriver com C#.

## Tecnologias

- C#
- .NET 10
- Selenium WebDriver 4.52.0
- NUnit 4.3.2
- Google Chrome

## Sistema testado

[SauceDemo](https://www.saucedemo.com/) - aplicação web demonstrativa de comércio eletrônico.

## Cenários automatizados

| ID | Cenário |
|---|---|
| CT01 | Login com credenciais válidas |
| CT02 | Login com senha incorreta |
| CT03 | Login com usuário bloqueado |

## Estrutura do projeto

```text
UFN-TestesSistema/
├── docs/
├── Evidence/
│   ├── Screenshots/
│   └── TestResults/
├── pages/
│   └── LoginPage.cs
├── Tests/
│   └── LoginTests.cs
├── .gitignore
├── README.md
└── UFN.TestesSistema.csproj
```

## Como executar

**Pré-requisitos:** .NET 10 SDK, Google Chrome e conexão com a internet.

Restaurar as dependências:

```powershell
dotnet restore
```

Executar os testes:

```powershell
dotnet test
```

Gerar relatório de execução:

```powershell
dotnet test --logger "trx;LogFileName=resultado-testes.trx" --results-directory ".\Evidence\TestResults"
```

## Evidências

Os resultados são armazenados em `Evidence/`:

- **Screenshots:** capturas automáticas das execuções, incluindo testes aprovados e reprovados.
- **TestResults:** relatórios de execução no formato TRX.

## Resultado atual

**3 cenários implementados e aprovados.**
