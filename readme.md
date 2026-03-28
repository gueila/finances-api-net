

```
dotnet new webapi -n FinanzasApi --use-controllers false
```

```
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add package BCrypt.Net-Next
```

- Estructura de carpetas:

```
mkdir Data Models DTOs Services Common
```

Para Migraciones instalamos:
```
dotnet tool install --global dotnet-ef
```
Para crear los archivos de migracion
```
dotnet ef migrations add InitialCreate
```
Para correr las migraciones en la db
```
dotnet ef database update
```
