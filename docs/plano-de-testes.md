# Plano de Testes — UFN Testes Automatizados de Sistema

## 1. Objetivo

Definir os cenários de teste automatizados utilizados para avaliar o funcionamento da autenticação da aplicação web SauceDemo.

O trabalho busca aplicar conceitos de testes de sistema e automação, verificando se a aplicação apresenta os comportamentos esperados diante de diferentes condições de autenticação.

Os testes são executados por meio do Selenium WebDriver, utilizando C# e NUnit.

## 2. Sistema sob teste

**Aplicação:** SauceDemo  
**Endereço:** https://www.saucedemo.com/

O SauceDemo é uma aplicação web demonstrativa de comércio eletrônico, disponibilizada pela Sauce Labs para atividades de demonstração e testes.

Neste trabalho, o escopo está concentrado na funcionalidade de autenticação de usuários.

## 3. Escopo dos testes

### 3.1. Funcionalidades contempladas

- Autenticação com credenciais válidas.
- Tentativa de autenticação com senha incorreta.
- Tentativa de autenticação com usuário bloqueado.

### 3.2. Funcionalidades não contempladas

- Cadastro de usuários.
- Recuperação de senha.
- Gerenciamento de produtos.
- Carrinho de compras.
- Finalização de pedidos.
- Testes de carga e desempenho.
- Testes de segurança especializados.

O escopo reduzido permite concentrar a implementação na demonstração dos recursos de automação de testes de sistema.

## 4. Ambiente de testes

| Componente | Configuração |
|---|---|
| Linguagem | C# |
| Plataforma | .NET 10 |
| Automação | Selenium WebDriver 4.52.0 |
| Recursos auxiliares | Selenium Support 4.52.0 |
| Framework de testes | NUnit 4.3.2 |
| Adaptador | NUnit3TestAdapter 5.0.0 |
| Navegador | Google Chrome |
| Sistema operacional | Windows |
| Sistema sob teste | SauceDemo |

O Selenium Manager é utilizado para auxiliar no gerenciamento do driver do navegador.

## 5. Estratégia de testes

Os testes são realizados por meio da interface web, simulando interações de um usuário.

A estratégia consiste em:

1. Inicializar uma sessão do navegador.
2. Acessar a aplicação SauceDemo.
3. Localizar os campos e elementos da interface.
4. Realizar as ações previstas no cenário.
5. Verificar o resultado por meio de asserções.
6. Capturar uma imagem da aplicação durante o encerramento do teste.
7. Encerrar a sessão do navegador.

O NUnit é responsável pela execução e avaliação dos testes, enquanto o Selenium WebDriver realiza a automação do navegador.

## 6. Casos de teste

### CT01 — Login com credenciais válidas

**Objetivo:** Verificar se um usuário com credenciais válidas consegue acessar a aplicação.

**Dados de entrada:**
- Usuário: `standard_user`
- Senha: `secret_sauce`

**Pré-condições:**
- Aplicação disponível.
- Navegador iniciado.
- Página de login carregada.

**Procedimento:**
1. Acessar a página de login.
2. Informar o usuário.
3. Informar a senha.
4. Acionar o botão de login.

**Resultado esperado:**
- Redirecionamento para `/inventory.html`.
- Exibição do título `Products`.

**Critério de aprovação:** A URL e o título da página correspondem aos valores esperados.

### CT02 — Login com senha incorreta

**Objetivo:** Verificar se a aplicação impede a autenticação quando a senha informada está incorreta.

**Dados de entrada:**
- Usuário: `standard_user`
- Senha: `senha_incorreta`

**Pré-condições:**
- Aplicação disponível.
- Navegador iniciado.
- Página de login carregada.

**Procedimento:**
1. Acessar a página de login.
2. Informar o usuário válido.
3. Informar uma senha incorreta.
4. Acionar o botão de login.

**Resultado esperado:**
- A autenticação deve ser recusada.
- A aplicação deve apresentar uma mensagem de erro contendo a informação de que usuário e senha não correspondem.

**Critério de aprovação:** A mensagem de erro contém o trecho `Username and password do not match`.

### CT03 — Login com usuário bloqueado

**Objetivo:** Verificar se a aplicação impede a autenticação de um usuário bloqueado.

**Dados de entrada:**
- Usuário: `locked_out_user`
- Senha: `secret_sauce`

**Pré-condições:**
- Aplicação disponível.
- Navegador iniciado.
- Página de login carregada.

**Procedimento:**
1. Acessar a página de login.
2. Informar o usuário bloqueado.
3. Informar a senha correspondente ao usuário de demonstração.
4. Acionar o botão de login.

**Resultado esperado:**
- A autenticação deve ser recusada.
- A aplicação deve apresentar uma mensagem informando que o usuário está bloqueado.

**Critério de aprovação:** A mensagem apresentada contém a expressão `locked out`.

## 7. Critérios gerais de aprovação

Um cenário será considerado aprovado quando:

- As ações previstas forem executadas.
- O comportamento observado corresponder ao resultado esperado.
- Todas as asserções definidas no teste forem satisfeitas.

Caso alguma asserção não seja satisfeita, o NUnit registra o teste como reprovado.

## 8. Registro de resultados e evidências

O projeto utiliza duas formas principais de registro:

**Relatórios TRX:**

Gerados pelo executor de testes do .NET, registram os resultados das execuções.

**Capturas de tela:**

Geradas automaticamente pelo Selenium durante o encerramento dos testes, permitindo visualizar o estado da aplicação após cada cenário.

As capturas recebem identificação do cenário, resultado e data/hora da execução.

Os registros são organizados em:

- `Evidence/TestResults/`
- `Evidence/Screenshots/`

## 9. Resultados obtidos

Na execução final registrada em 17/11/2026, foram observados os seguintes resultados:

| Identificação | Resultado |
|---|---|
| CT01 | Aprovado |
| CT02 | Aprovado |
| CT03 | Aprovado |

**Resumo da execução:**

- Total de testes: 3.
- Testes aprovados: 3.
- Testes reprovados: 0.
- Testes ignorados: 0.

Também foi realizado um experimento controlado com uma asserção propositalmente incorreta.

O experimento confirmou que o NUnit identificou a falha e que o mecanismo de captura gerou uma imagem identificada como `FAILED`.

Após a restauração da asserção original, a suíte completa voltou a apresentar três testes aprovados.

## 10. Limitações identificadas

- A execução depende da disponibilidade da aplicação externa e da conexão com a internet.
- Alterações na estrutura da interface podem exigir atualização dos seletores utilizados.
- A automação depende da compatibilidade entre navegador e driver.
- O conjunto implementado cobre somente a funcionalidade de autenticação.
- Os testes verificam o comportamento funcional pela interface, não substituindo testes especializados de segurança, desempenho ou integração interna.

## 11. Conclusão

O plano de testes estabeleceu os objetivos, procedimentos e critérios de aceitação utilizados na implementação da automação.

Os três cenários foram executados com sucesso, demonstrando a aplicação prática do Selenium WebDriver com C# e NUnit.

O projeto também demonstrou a geração de relatórios estruturados e capturas de tela, contribuindo para a rastreabilidade e análise dos resultados.
