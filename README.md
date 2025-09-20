# Minimal API - Projeto de Exemplo

Este é um projeto de API minimalista desenvolvido em C# usando .NET 7.0, demonstrando boas práticas de desenvolvimento e arquitetura limpa.

## 📁 Estrutura do Projeto

O projeto está organizado nas seguintes pastas principais:

### `/Api`
Contém a aplicação principal da API, incluindo:
- `Program.cs`: Ponto de entrada da aplicação
- `Startup.cs`: Configuração da aplicação
- `appsettings.json` e `appsettings.Development.json`: Arquivos de configuração

### `/Api/Dominio`
Contém as regras de negócio e entidades do sistema:

#### `/DTOs`
- Objetos de Transferência de Dados (DTOs) utilizados para entrada e saída de dados na API
- Incluem `AdministradorDTO`, `LoginDTO`, e `VeiculoDTO`

#### `/Entidades`
- Classes que representam as entidades principais do sistema
- `Administrador.cs`: Entidade para gestão de administradores
- `Veiculo.cs`: Entidade para gestão de veículos

#### `/Enums`
- `Perfil.cs`: Enumeração para definir tipos de perfis de usuário

#### `/Interfaces`
- Contratos de serviços (`IAdministradorServico`, `IVeiculoServico`)
- Define os métodos que devem ser implementados pelos serviços

#### `/ModelViews`
- Classes para representação de dados específicos para a visualização
- Inclui modelos como `AdministradorLogado`, `AdministradorModelView`

#### `/Servicos`
- Implementações das interfaces de serviço
- Contém a lógica de negócio da aplicação

### `/Api/Infraestrutura`
Camada de acesso a dados:
- `/Db`: Contém o contexto do Entity Framework (`DbContexto.cs`)

### `/Api/Migrations`
Contém as migrações do banco de dados:
- Migrações para criação e alteração das tabelas
- Inclui seed data inicial

### `/Test`
Projeto de testes unitários e de integração:
- `/Domain`: Testes das entidades e regras de negócio
- `/Helpers`: Classes auxiliares para testes
- `/Mocks`: Classes de mock para testes
- `/Requests`: Testes de endpoints da API

## 🔧 Tecnologias Utilizadas

- .NET 7.0
- Entity Framework Core
- SQL Server (pode ser alterado para outros bancos suportados pelo EF Core)
- xUnit (para testes)

## 🚀 Funcionalidades Principais

1. **Gestão de Administradores**
   - Cadastro e autenticação de administradores
   - Gerenciamento de perfis de acesso

2. **Gestão de Veículos**
   - CRUD completo de veículos
   - Validações e regras de negócio

## 🏗️ Arquitetura

O projeto segue uma arquitetura em camadas:

1. **API (Apresentação)**
   - Endpoints da API
   - Configuração da aplicação

2. **Domínio**
   - Regras de negócio
   - Entidades
   - Interfaces de serviço

3. **Infraestrutura**
   - Acesso a dados
   - Implementação de persistência

4. **Testes**
   - Testes unitários
   - Testes de integração

## 💡 Padrões Utilizados

- **DTO (Data Transfer Object)**: Para transferência de dados entre camadas
- **Repository Pattern**: Para abstração do acesso a dados
- **Dependency Injection**: Para inversão de controle e melhor testabilidade
- **Service Layer**: Para encapsulamento da lógica de negócio

## 🔍 Observações Importantes

- A API utiliza autenticação para proteger os endpoints
- Migrations incluem dados iniciais (seed) para administrador
- Testes cobrem tanto a lógica de negócio quanto os endpoints da API

## 🚀 Como Executar

1. Certifique-se de ter o .NET 7.0 SDK instalado
2. Configure a string de conexão no `appsettings.json`
3. Execute as migrações: `dotnet ef database update`
4. Execute o projeto: `dotnet run`