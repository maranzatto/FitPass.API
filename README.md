# FitPass API

## 📋 Visão Geral

FitPass é uma API REST desenvolvida em .NET 8 para gerenciamento de academias, criada com fins de estudo e experimentação de padrões arquiteturais modernos. A solução oferece funcionalidades essenciais para controle de alunos, autenticação de usuários e controle de acesso baseado em perfis.

**Objetivo:** Projeto de estudo focado na aplicação prática de Arquitetura Hexagonal, Domain-Driven Design (DDD) e princípios de Clean Architecture.

**Principais recursos:**
- Cadastro e gerenciamento de alunos
- Autenticação JWT com controle de acesso por roles
- Desativação e reativação lógica de registros
- Documentação interativa via Swagger

> **Nota:** Esta API possui uma aplicação frontend em desenvolvimento separado, disponível em outro repositório.<br>
> Link do repositório - Front-End: https://github.com/maranzatto/Fitpass

---

## 🏗️ Arquitetura

O projeto adota a **Arquitetura Hexagonal** (Ports & Adapters), combinada com princípios de **Domain-Driven Design (DDD)**. Essa abordagem organiza o código em camadas bem definidas, promovendo baixo acoplamento e alta coesão.

### Estrutura de Camadas

#### **Domain (Núcleo)**
Camada central que contém as regras de negócio e entidades do domínio. Não possui dependências externas.

- **Responsabilidades:** Entidades, Value Objects, interfaces de repositório (ports), regras de validação
- **Exemplo:** `Student`, `IStudentRepository`

#### **Application (Casos de Uso)**
Orquestra a lógica de aplicação e coordena as operações entre o domínio e a infraestrutura.

- **Responsabilidades:** Services, DTOs, Commands/Queries, interfaces de serviços externos
- **Exemplo:** `StudentService`, `RegisterStudentCommand`

#### **Infrastructure (Adaptadores)**
Implementa os detalhes técnicos e infraestrutura necessária para persistência, autenticação e integrações externas.

- **Responsabilidades:** Repositórios (EF Core), DbContext, configurações de autenticação JWT, providers externos
- **Exemplo:** `StudentRepository`, `ApplicationDbContext`, `JwtTokenGenerator`

#### **API (Camada de Apresentação)**
Expõe os endpoints HTTP e gerencia requisições/respostas. Depende das camadas Application e Infrastructure.

- **Responsabilidades:** Controllers, Middlewares, Configuração de DI, Swagger
- **Exemplo:** `StudentsController`, `AuthController`

### Benefícios da Arquitetura

- **Testabilidade:** Camadas desacopladas facilitam testes unitários e de integração
- **Manutenibilidade:** Mudanças em infraestrutura não afetam regras de negócio
- **Evolução:** Novas funcionalidades podem ser adicionadas sem refatoração massiva
- **Independência de Framework:** O domínio não conhece detalhes de implementação externa

---

## 🎯 Modelagem de Domínio

O projeto utiliza o conceito de **Entidades Ricas** (Rich Domain Model), onde as entidades não são apenas estruturas de dados, mas objetos que encapsulam comportamento e regras de negócio.

### Características das Entidades Ricas

- **Validações Internas:** As entidades validam seu próprio estado através de métodos e propriedades
- **Encapsulamento:** O estado interno é protegido, expondo apenas operações válidas
- **Regras de Negócio:** Lógica de domínio implementada diretamente nas entidades

### Exemplo Conceitual: Entidade `Student`
```csharp
public class Student
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Email { get; private set; }
    public DateTime BirthDate { get; private set; }
    public bool IsActive { get; private set; }
    
    // Construtor com validações
    public Student(string name, string email, DateTime birthDate)
    {
        ValidateName(name);
        ValidateEmail(email);
        ValidateBirthDate(birthDate);
        
        Id = Guid.NewGuid();
        Name = name;
        Email = email;
        BirthDate = birthDate;
        IsActive = true;
    }
    
    // Métodos de comportamento
    public void Deactivate() => IsActive = false;
    public void Reactivate() => IsActive = true;
    
    public void UpdateEmail(string newEmail)
    {
        ValidateEmail(newEmail);
        Email = newEmail;
    }
    
    // Validações privadas
    private void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Nome é obrigatório");
    }
    
    // ... outras validações
}
```

---

## 🔐 Autenticação e Autorização

### JWT (JSON Web Token)

A API utiliza **JWT** como mecanismo de autenticação stateless. Após o login bem-sucedido, o servidor gera um token assinado contendo as claims do usuário (ID, email, roles). Este token deve ser enviado no header `Authorization` de todas as requisições protegidas.

**Fluxo:**
1. Usuário faz login com credenciais (email/senha)
2. API valida credenciais e gera um JWT
3. Cliente armazena o token
4. Cliente envia o token em requisições subsequentes: `Authorization: Bearer {token}`
5. API valida a assinatura e extrai as claims do token

### Autorização baseada em Roles

A API implementa controle de acesso utilizando **roles** (`Admin`, `User`). Endpoints sensíveis são protegidos com o atributo `[Authorize]`.

**Exemplo de uso:**
```csharp
[Authorize(Roles = "Admin")]
[HttpDelete("{id}")]
public async Task<IActionResult> DeactivateStudent(Guid id)
{
    // Apenas usuários com role Admin podem desativar alunos
}

[Authorize] // Qualquer usuário autenticado
[HttpGet("{id}")]
public async Task<IActionResult> GetStudentById(Guid id)
{
    // Usuários autenticados (Admin ou User) podem consultar
}
```

---

## ⚙️ Principais Funcionalidades

### Gestão de Alunos

- **Cadastro de Alunos:** Criação de novos registros com validação de dados
- **Consulta por ID:** Recuperação de informações detalhadas de um aluno específico
- **Listagem de Alunos:** Busca paginada com filtros opcionais (nome, status, etc.)
- **Desativação Lógica:** Inativação de alunos sem remoção física do banco de dados
- **Reativação:** Restauração de alunos previamente desativados

### Autenticação

- **Register:** Cadastro de novos usuários com hash seguro de senha
- **Login:** Autenticação e geração de token JWT com claims e roles

---

## 🛠️ Configuração do Projeto

### Requisitos

- **.NET 8 SDK** ou superior
- **PostgreSQL** 14+ (ou versão compatível)
- **Git** (para clonar o repositório)

### Configuração do `appsettings.json`
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=fitpass_db;Username=your_user;Password=your_password"
  },
  "JwtSettings": {
    "SecretKey": "your-secret-key-min-32-characters-long",
    "Issuer": "FitPassAPI",
    "Audience": "FitPassClient",
    "ExpirationMinutes": 60
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

### Variáveis de Ambiente (Recomendado para Produção)
```bash
export ConnectionStrings__DefaultConnection="Host=prod-db;Database=fitpass;Username=user;Password=pass"
export JwtSettings__SecretKey="your-production-secret-key"
export ASPNETCORE_ENVIRONMENT="Production"
```

---

## 🚀 Executando o Projeto

### 1. Clonar o Repositório
```bash
git clone https://github.com/seu-usuario/fitpass-api.git
cd fitpass-api
```

### 2. Restaurar Dependências
```bash
dotnet restore
```

### 3. Configurar o Banco de Dados

Certifique-se de que o PostgreSQL está rodando e atualize a connection string no `appsettings.json`.

### 4. Aplicar Migrations
```bash
dotnet ef database update --project src/FitPass.Infrastructure --startup-project src/FitPass.API
```

### 5. Executar a API
```bash
cd src/FitPass.API
dotnet run
```

A API estará disponível em: `https://localhost:7237` (HTTPS) ou `http://localhost:5299` (HTTP)

---

## 📚 Swagger

A documentação interativa da API está disponível via Swagger UI.

**URL:** `https://localhost:7237/swagger`

### Como usar autenticação no Swagger

1. Acesse a interface do Swagger
2. Clique no botão **"Authorize"** (canto superior direito)
3. Insira o token JWT no formato: `Bearer {seu-token-aqui}`
4. Clique em **"Authorize"** e depois **"Close"**
5. Agora você pode testar endpoints protegidos diretamente pelo Swagger

**Exemplo de token:**
```
Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxMjM0NTY3ODkwIiwibmFtZSI6IkpvaG4gRG9lIiwiaWF0IjoxNTE2MjM5MDIyfQ.SflKxwRJSMeKKF2QT4fwpMeJf36POk6yJV_adQssw5c
```

---

## ✅ Boas Práticas Adotadas

- **Domain-Driven Design (DDD):** Modelagem centrada no domínio com linguagem ubíqua
- **Separação de Responsabilidades:** Cada camada possui responsabilidades bem definidas
- **Inversão de Dependência:** Uso de interfaces para desacoplar implementações
- **Segurança:**
  - Hash de senhas com algoritmos seguros (BCrypt/PBKDF2)
  - Tokens JWT com assinatura HMAC-SHA256
  - Validação de input em todos os endpoints
- **Princípios SOLID:** Código orientado a interfaces, classes coesas e abertas para extensão
- **Repository Pattern:** Abstração da camada de persistência
- **Soft Delete:** Desativação lógica preservando histórico de dados

---

## 📊 Status do Projeto

**Status:** 🎓 Projeto de Estudo

Este projeto foi desenvolvido com propósito educacional para experimentação e aprendizado de:
- Arquitetura Hexagonal (Ports & Adapters)
- Domain-Driven Design (DDD)
- Clean Architecture
- Princípios SOLID
- Padrões de design aplicados em .NET

### Possíveis Evoluções (Estudos Futuros)

- Implementação de planos de assinatura (Basic, Premium, VIP)
- Sistema de pagamentos e cobrança recorrente
- Multi-tenancy para suporte a múltiplas academias
- CQRS com MediatR
- Event Sourcing
- Testes de integração e unitários
- CI/CD Pipeline

---

## 🤝 Contribuindo

Contribuições são bem-vindas! Para contribuir:

1. Fork o projeto
2. Crie uma branch para sua feature (`git checkout -b feature/nova-funcionalidade`)
3. Commit suas mudanças (`git commit -m 'Adiciona nova funcionalidade'`)
4. Push para a branch (`git push origin feature/nova-funcionalidade`)
5. Abra um Pull Request

---

## 📧 Contato

Para dúvidas ou sugestões, abra uma issue no repositório.
