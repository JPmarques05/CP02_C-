<!-- JOÃO PEDRO MARQUES RODRIGUES RM 98307 -->
# 📚 LibraryConsole – CRUD em .NET 8 Console com EF Core + SQLite

## 🎯 Tema do Projeto
O projeto é um **gerenciador de biblioteca** feito em **C# (.NET 8 Console)** que utiliza o **Entity Framework Core** e **SQLite** para persistência de dados.  

O sistema gerencia duas entidades:
- **Autor** – possui nome e país de origem.
- **Livro** – possui título, ISBN e está vinculado a um autor.

O relacionamento é **1 Autor → N Livros**.

---

## ⚙️ Funcionalidades
A aplicação permite executar todas as operações **CRUD** via menu interativo no console:

- **Autor**
  - Criar
  - Listar
  - Atualizar
  - Remover

- **Livro**
  - Criar
  - Listar
  - Atualizar
  - Remover

---

## 🛠️ Tecnologias Utilizadas
- .NET 8 (Console Application)
- Entity Framework Core 8
- SQLite (banco de dados leve em arquivo)
- Data Annotations (validações básicas)
- EF Core Migrations

---

## 🚀 Como Configurar e Executar

### 1. Pré-requisitos
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) instalado  
  Verifique com:
  ```bash
  dotnet --version
  ```
- (Opcional, mas recomendado) Instalar a ferramenta do Entity Framework:
  ```bash
  dotnet tool install --global dotnet-ef
  ```

### 2. Clonar o repositório
```bash
git clone <URL_DO_SEU_REPO>
cd LibraryConsole
```

### 3. Restaurar pacotes
```bash
dotnet restore
```

### 4. Criar/atualizar o banco de dados
```bash
dotnet ef database update
```
> Isso criará o arquivo `library.db` (SQLite) na pasta raiz.

### 5. Executar a aplicação
```bash
dotnet run
```

O menu interativo será exibido, permitindo navegar entre as opções de CRUD para autores e livros.

---

## 📂 Estrutura do Projeto
```
LibraryConsole/
├─ LibraryConsole.csproj
├─ Program.cs
├─ Data/
│  └─ AppDbContext.cs
└─ Models/
   ├─ Author.cs
   └─ Book.cs
```

---

## 👨‍💻 Integrantes do Grupo (Challenge)
- João Pedro Marques Rodrigues – RM 98307  
- João Pedro Cruz – RM 98650  
- João Victor – RM 550453  
- Tiago Paulino – RM 551169  
- Victor Eid – RM 98668  

---

## 📊 Critérios de Avaliação – Como foram atendidos

- **Funcionalidade (2.0):**  
  CRUD completo para Autor e Livro implementado e funcionando no menu console.  

- **Estrutura do Código (2.0):**  
  Separação em `Models`, `Data` e `Program`; código limpo e comentado.  

- **Uso do Entity Framework (4.0):**  
  - DbContext configurado  
  - Relacionamento 1:N entre Autor e Livro  
  - Uso de `DbSet`, `Migrations` e `Include`  
  - Validações com Data Annotations  

- **Documentação (2.0):**  
  Este README cobre tema, execução, estrutura, integrantes e critérios.  

---

## 📝 Licença
Projeto desenvolvido para fins acadêmicos – FIAP Challenge.
