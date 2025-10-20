# WebApiAzureTable 🚀

REST API built with **.NET 9** for performing **CRUD** (Create, Read, Update, Delete) operations on contact records using **Azure Table Storage** as the database.

## 🧩 Technologies Used
- **.NET 9.0**
- **C#**
- **Azure.Data.Tables**
- **Swagger**
- **Microsoft.AspNetCore.WebAPI**

## ⚙️ Features
The API manages contact data through the following endpoints:

| Method | Endpoint | Description |
|--------|-----------|-------------|
| **POST** | `/contato` | Creates a new contact |
| **PUT** | `/contato/{id}` | Updates an existing contact |
| **GET** | `/contato/Listar` | Returns all contacts |
| **GET** | `/contato/ObterPorNome/{nome}` | Returns contacts filtered by name |
| **DELETE** | `/contato/{id}` | Deletes a contact |

## 🧱 Project Structure
- **Controllers/ContatoController.cs** → Handles endpoints and Azure Table communication.  
- **Models/Contato.cs** → Data model representing an entity in Azure Table Storage.  
- **appsettings.json** → Stores the Azure connection string and table configuration.

## 🔧 Configuration
Before running the project, update your `appsettings.json` file with the Azure credentials:

```json
{
  "SAConnectionString": "InsertYourAzureConnectionStringHere",
  "AzureTableName": "YourTableName"
}

This project was developed for studying and testing integration between .NET 9 and Azure Table Storage, implementing a complete CRUD system and dependency injection for dynamic configuration.
-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------



Projeto criado para estudo e integração entre .NET 9 e Azure Storage Tables, com implementação de CRUD completo e uso de injeção de dependência para configuração dinâmica de conexão.

# WebApiAzureTable 🚀

API REST desenvolvida em **.NET 9** para realizar operações **CRUD** (Create, Read, Update, Delete) de contatos utilizando o **Azure Table Storage** como banco de dados.

## 🧩 Tecnologias Utilizadas
- **.NET 9.0**
- **C#**
- **Azure.Data.Tables**
- **Swagger**
- **Microsoft.AspNetCore.WebAPI**

## ⚙️ Funcionalidades
A API realiza o gerenciamento de contatos com os seguintes endpoints:

| Método | Endpoint | Descrição |
|--------|-----------|------------|
| **POST** | `/contato` | Cria um novo contato |
| **PUT** | `/contato/{id}` | Atualiza um contato existente |
| **GET** | `/contato/Listar` | Retorna todos os contatos |
| **GET** | `/contato/ObterPorNome/{nome}` | Retorna contatos filtrados pelo nome |
| **DELETE** | `/contato/{id}` | Exclui um contato |

## 🧱 Estrutura do Projeto
- **Controllers/ContatoController.cs** → Responsável pelos endpoints e comunicação com o Azure Table.
- **Models/Contato.cs** → Modelo de dados que representa uma entidade no Azure Table Storage.
- **appsettings.json** → Armazena as configurações de conexão com o Azure.

## 🔧 Configuração
Antes de rodar o projeto, configure o arquivo `appsettings.json` com sua chave e tabela do Azure:

```json
{
  "SAConnectionString": "InsiraAChaveDeConexaoAoAzure",
  "AzureTableName": "NomeContainerParaApontamento"
}
