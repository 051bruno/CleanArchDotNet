# CleanArchDotNet

[![CI](https://github.com/051bruno/CleanArchDotNet/actions/workflows/ci.yml/badge.svg)](https://github.com/051bruno/CleanArchDotNet/actions/workflows/ci.yml)

API de autenticação em .NET 8, feita como estudo de Clean Architecture: login com JWT, rota protegida, senhas com hash e testes.

## Tecnologias

.NET 8, ASP.NET Core, Entity Framework Core (SQLite), JWT, Swagger, xUnit, Moq, Docker e GitHub Actions.

## Estrutura

```
src/
├── Core/         Entidades e contratos, sem dependência de framework
├── Application/  Casos de uso (AuthService)
├── Infra/        EF Core, migrações, repositório e hash de senha
└── API/          Controllers, middleware e configuração
tests/UnitTests/  Testes do login e do hash de senha
```

As dependências apontam para dentro: `Application` conhece apenas os contratos de `Core`, e `Infra` os implementa.

## Como executar

Com o [SDK do .NET 8](https://dotnet.microsoft.com/download/dotnet/8.0):

```bash
dotnet run --project src/API --launch-profile http
```

Swagger: http://localhost:5066/swagger

Com Docker:

```bash
docker compose up --build
```

Swagger: http://localhost:5000/swagger

O banco é criado na primeira execução. Em desenvolvimento, também é criado o usuário de demonstração `admin`, com a senha `admin123`.

## Endpoints

| Método | Rota | Descrição |
|---|---|---|
| POST | `/auth/login` | Recebe `username` e `password` e devolve o token |
| GET | `/auth/me` | Devolve o usuário autenticado; exige `Authorization: Bearer {token}` |

## Testes

```bash
dotnet test
```

## Segurança

- As senhas são guardadas com PBKDF2-SHA256 e salt aleatório.
- A chave JWT de `appsettings.Development.json` serve apenas para uso local. Em outro ambiente, defina a variável `Jwt__Key`.

## Autor

Bruno Bueno · [LinkedIn](https://www.linkedin.com/in/051bruno) · Licença [MIT](license)
