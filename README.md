# Sistema Bancário API

API REST de um sistema bancário simples, feita em **ASP.NET Core** como desafio da Sprint 3 (Desenvolvimento de APIs e Serviços Web). O cliente cria uma conta, faz login, deposita, saca e consulta o extrato, e só consegue acessar os dados da própria conta.

## Tecnologias

- .NET 10 / ASP.NET Core Web API
- Entity Framework Core 9 com migrations
- MySQL (Pomelo.EntityFrameworkCore.MySql)
- Autenticação JWT (JwtBearer)
- Swagger (Swashbuckle)
- Interface web com HTML, Bootstrap 5 e JavaScript

## Estrutura do projeto

```
SistemaBancarioAPI/
├── SistemaBancarioAPI.slnx
└── SistemaBancarioAPI/
    ├── Controllers/    Recebem as requisições e devolvem as respostas HTTP
    ├── Services/       Regras de negócio (saque, taxas, login, token JWT)
    ├── Repositories/   Acesso ao banco de dados
    ├── Models/         Entidades: Cliente, Conta, Transacao
    ├── DTOs/           Objetos de entrada e saída da API
    ├── Data/           AppDbContext (EF Core)
    ├── wwwroot/        Página web (index.html)
    ├── appsettings.json
    └── Program.cs      Configuração: banco, injeção de dependência, JWT e Swagger
```

O fluxo de uma requisição é: **Controller → Service → Repository → Banco**.

## Requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- MySQL 8 em execução
- Visual Studio 2022 ou superior (opcional)

## Como rodar

1. **Configure o banco.** Em `SistemaBancarioAPI/appsettings.json`, ajuste a conexão com a senha do seu MySQL:

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Port=3306;Database=banco_api;User=root;Password=SUA_SENHA_AQUI;"
   }
   ```

2. **Crie a migration** (apenas se a pasta `Migrations` ainda não existir). No Package Manager Console do Visual Studio:

   ```
   Add-Migration Inicial
   ```

   Ou, no terminal, dentro da pasta `SistemaBancarioAPI/SistemaBancarioAPI`:

   ```
   dotnet ef migrations add Inicial
   ```

3. **Rode o projeto** (F5 no Visual Studio ou `dotnet run`). As tabelas são criadas automaticamente ao iniciar.

4. **Acesse:**
   - Página web: `https://localhost:<porta>/`
   - Swagger: `https://localhost:<porta>/swagger`

   A porta aparece no console ao iniciar o projeto.

## Endpoints

| Método | Rota | Descrição | Token JWT |
|---|---|---|---|
| POST | `/api/auth/registrar` | Cria o cliente e a conta | Não |
| POST | `/api/auth/login` | Faz login e devolve o token | Não |
| GET | `/api/contas/minha` | Dados e saldo da conta | Sim |
| POST | `/api/contas/depositar` | Deposita um valor | Sim |
| POST | `/api/contas/sacar` | Saca um valor | Sim |
| GET | `/api/contas/extrato` | Lista as transações | Sim |

### Exemplos de corpo das requisições

**Registrar**

```json
{
  "nome": "Maria",
  "email": "maria@email.com",
  "senha": "123456",
  "tipoConta": "Corrente"
}
```

Tipos de conta aceitos: `Corrente`, `Poupanca` e `Empresarial`.

**Login**

```json
{
  "email": "maria@email.com",
  "senha": "123456"
}
```

**Depositar ou sacar**

```json
{
  "valor": 100
}
```

### Códigos de resposta

| Código | Quando acontece |
|---|---|
| 200 | Operação realizada |
| 201 | Cliente e conta criados |
| 400 | Dados inválidos, email já cadastrado ou saldo insuficiente |
| 401 | Token ausente, inválido ou expirado, ou login incorreto |
| 404 | Conta não encontrada |

## Regras de negócio

- Cada cliente tem **uma conta**, criada junto com o cadastro, com saldo inicial zero.
- O saque só é feito se o saldo cobrir **o valor mais a taxa**.
- Taxa de saque por tipo de conta:

  | Tipo | Taxa |
  |---|---|
  | Corrente | R$ 2,50 fixos |
  | Poupança | Sem taxa |
  | Empresarial | 1% do valor sacado |

- Todo depósito e todo saque geram uma transação no extrato.

## Segurança

- As senhas são guardadas com hash (`PasswordHasher` do ASP.NET Core), nunca em texto puro.
- O login devolve um token **JWT** válido por 2 horas.
- O id do cliente vem de dentro do token, e não da URL. Por isso o cliente só acessa a própria conta.
- Para usar o token no Swagger, clique em **Authorize** e cole apenas o token, sem escrever `Bearer`.

## Interface web

A página em `wwwroot/index.html` permite criar conta, entrar, ver o saldo, **sacar** e **depositar**. O saldo e o extrato são atualizados na tela via JavaScript (`fetch`), sem recarregar a página.

