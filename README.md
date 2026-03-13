# **Desafio Técnico Library**

</br>

🔹 ****Descrição****

Este projeto é uma API RESTful completa para gerenciamento de Biblioteca com CRUD de Livros, Autores e Gêneros e uma interface desenvlvida em Angular SPA com formulários interativos.

</br>

🛠 ****Tecnologias utilizadas****

- **.NET 8 / ASP.NET Core** → Backend API
- **Entity Framework Core** → ORM com SQLite
- **SQL SERVER** → Banco leve para desenvolvimento
- **Angular 18** → Frontend SPA reativa
- **Bootstrap 5** → Interface responsiva
- **Swagger** → Documentação interativa da API

</br>

⚙️ ****Estrutura do projeto (Monorepo)****

Repositório (Github): **DesafioTecnicoLibrary**
- **Projeto**: Library.API (Backend)
    - **Controllers** → LivroController.cs, AutorController.cs, GeneroController.cs
    - **Contracts** → DTOs (LivroDto, AutorDto, GeneroDto)
    - **Domain** → Entidades (Livro, Autor, Genero)
	- **Infrastructure** → LibraryContext.cs
	- **Migrations** → Criado automaticamente (Criação banco de dados)
- **Projeto**: Library.Teste (Backend)
	- **Controllers** → AutorControllerTeste.cs, GeneroControllerTeste.cs, LivroControllerTeste.cs
- **Projeto**: DesafioTecnicoLibrarySPA (Frontend)
	- **src/app** → Pasta principal da aplicação
	- **src/app/autores/generos/livros** → Componentes de cada entidade
	- **services** → api.service.ts → HttpClient + interfaces
	- **models** → Entidades (Livro, Autor, Genero)

</br>

🔹 ****Explicação das camadas****

- **API** Controllers → Endpoints RESTful (GET/POST/PUT/DELETE)
- **DTOs** → Transferência segura de dados
- **EF Core** → CRUD automático com validações
- **Angular Services** → HttpClient + Observables
- **Components Standalone** → Tabelas + formulários + edit inline

</br>

📝 ****Funcionalidades implementadas****

- **Backend API**
	- CRUD completo Livros/Autores/Gêneros
	- Validações (título obrigatório, IDs válidos)
	- Documentação Swagger interativa
	- CORS habilitado para Angular localhost

- **Frontend Angular**
	- Listagem paginada com busca visual
	- Create com selects vinculados
	- Delete com confirmação
	- Update inline (✏️ → input → 💾/Enter)

</br>

🚀 ****Como rodar o projeto - Library.API****

    1. Clone o repositório:
        - git clone https://github.com/rodrigo-ohashi/DesafioTecnicoLibrary
  
    2. Abra o projeto no Visual Studio
        - Carregar o projeto DesafioTecnicoLibraryAPI.slnx;

    3. Criar banco de dados via Migration:
        - dotnet ef migrations add InitialCreate
        - dotnet ef database update
        - dotnet ef migrations remove

    5. Acesse a API:
        - http://localhost:7279/swagger

    5. Abra o projeto no VS COde (DesafioTecnicoSPA)
        - Selecionar a pasta ./DesafioTecnicoLibrarySPA
    
    6. Atualizar dependências
        - npm install

    7. Acesse aplicação SPA
        - ng serve

    8. Acesse a API:
        - http://localhost:4200

</br>

📦 ****Dependências principais****

**Backend**
- Microsoft.EntityFrameworkCore.Sqlite
- Microsoft.EntityFrameworkCore.Tools
- Swashbuckle.AspNetCore

**Frontend:**
- @angular/core ^18
- @angular/common ^18
- bootstrap ^5.3

</br>

📫 ****Melhorias futuras****

- Paginação

</br>

🛡 ****Autor****

- Linkedin: [@rodrigoohashi](https://www.linkedin.com/in/rodrigoohashi/)
- Github: [@rodrigo-ohashi](https://github.com/rodrigo-ohashi)
