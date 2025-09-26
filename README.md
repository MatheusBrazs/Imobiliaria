# 🏢 Imobiliária – Sistema de Gestão de Clientes, Apartamentos, Reservas e Vendas

## 📌 Descrição

Este projeto é uma aplicação **backend** composta por:

* **Backend (.NET 9, Clean Architecture)** com suporte a autenticação via **JWT**, **CQRS/MediatR**, **FluentValidation**, **Entity Framework Core**, **Serilog** para logging e **Repositórios** para acesso a dados.
* **Docker Compose** para orquestrar o **SQL Server Express** e **API**.

O sistema permite:

* Gerenciar **clientes**
* Gerenciar **apartamentos**
* Gerenciar **reservas**
* Gerenciar **vendas**
* Autenticar usuários via JWT

---

## 📂 Estrutura do Projeto

```
imobiliaria/
 ├── backend/
 │   ├── Imobiliaria.Api/           # API principal (controllers)
 │   ├── Imobiliaria.Application/   # Casos de uso (CQRS/MediatR, validações)
 │   ├── Imobiliaria.Domain/        # Entidades e contratos
 │   └── Imobiliaria.Infrastructure/# DbContext, Repositórios, Migrations, Configurantions
 │
 ├── docker-compose.yml             # Orquestração de API + DB
 └── README.md
```

---

## ⚙️ Requisitos

* [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
* [Docker](https://www.docker.com/)

---

## ▶️ Executando com Docker Compose

```bash
docker-compose up --build
```

Serviços expostos:

* API → `http://localhost:5000`
* Banco SQL Server → `localhost:1433`

---

## 🔑 Autenticação JWT

1. **Login:**

   ```http
   POST /api/v1/auth/login
   Content-Type: application/json

   {
     "username": "admin",
     "password": "123456"
   }
   ```

2. **Resposta:**

   ```json
   {
     "token": "eyJhbGciOiJIUzI1NiIsInR..."
   }
   ```

3. **Usar token nos requests:**

   ```
   Authorization: Bearer <token>
   ```

---

## 📦 Estrutura das Tabelas

### Clientes

* `Id (GUID)`
* `Nome`
* `Email`

### Apartamentos

* `Id (GUID)`
* `Numero`
* `Bloco`
* `Status` (Disponível, Reservado, Vendido)

### Reservas

* `Id (GUID)`
* `ClienteId`
* `ApartamentoId`
* `DataReserva`

### Vendas

* `Id (GUID)`
* `ClienteId`
* `ApartamentoId`
* `DataVenda`
* `Valor`

---

## 🧪 Testes

Testes unitários foram implementados com **xUnit** para cobrir:

* Autenticação
* CRUD de clientes/apartamentos
* Fluxos de reservas e vendas

Executar:

```bash
cd backend/Imobiliaria.Tests
dotnet test
```

---

## 📊 Logs com Serilog

Logs são gravados em:

* Console

Exemplos:

```
[INF] Reserva criada com sucesso para Cliente 123
[INF] Venda finalizada para Apartamento 45
```

---

## 📝 Considerações Técnicas

* **Clean Architecture** para separação de responsabilidades.
* **CQRS + MediatR** para comandos e consultas desacoplados.
* **FluentValidation** para validação de commands.
* **Repositórios** seguem padrão genérico com métodos específicos.
* **Docker Compose** simplifica execução completa.

---