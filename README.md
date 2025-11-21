## 🚀 Setup Instructions

### Prerequisites
- [.NET 9 SDK](https://dotnet.microsoft.com/en-us/download)
- [PostgreSQL 14+](https://www.postgresql.org/download/)

### Database Setup
1. Create PostgreSQL database:
   ```sql
   CREATE DATABASE "TemplatesDb";
   ```
2. Update the connection string in `src/Templates.Api/appsettings.json` if needed.
3. Apply migrations:
   ```bash
   dotnet ef database update --project src/Templates.Api
   ```

### Run the API
```bash
dotnet run --project src/Templates.Api
```

API will be available at:
- Swagger UI (development): https://localhost:5000/swagger
