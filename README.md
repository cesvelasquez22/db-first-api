# DB First API

This is a simple API built using ASP.NET Core that demonstrates how to use Entity Framework Core with a database-first approach. The API allows you to perform CRUD operations on a "Benefits" table in a SQL Server database.

## Context Scaffold

Pointing at the `appsettings.json` ConnectionStrings.DefaultConnection file, you can scaffold the context and models using the following command at root project:

```bash
dotnet ef dbcontext scaffold "Name=DefaultConnection" Microsoft.EntityFrameworkCore.SqlServer --project DB --output-dir Models --context-dir . --force
```

This command will generate the `BenefitsContext` class and the corresponding model classes based on the existing database schema. The `--force` flag is used to overwrite any existing files in the output directory.

## Building the API

To build the API, use the following command in the terminal:

```bash
dotnet build
```

This will compile the application and ensure that there are no errors in the code. If the build is successful, you can proceed to run the API.

## Running the API

To run the API, use the following command in the terminal:

```bash
dotnet run
```

This will start the API, and you can access it at `https://localhost:5158`. You can use tools like Postman or Swagger UI to test the endpoints.
