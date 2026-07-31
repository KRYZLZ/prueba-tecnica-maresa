# PRUEBA TÉCNICA PRÁCTICA PRESENCIAL

La base de datos de SQL Server está montada en un contenedor Docker.

Antes de iniciar el contenedor, creá tu archivo local de variables:

```bash
cp sql-server/.env.example sql-server/.env
```

Editá `.env` con tu password local. Luego iniciá SQL Server:

```bash
docker compose --env-file sql-server/.env -f sql-server/docker-compose.yml up -d
```

Los scripts de las tablas estan dentro de sql-server/scripts-sql/tablas/

Login a la DB usando la variable local:

```bash
set -a; source sql-server/.env; set +a
docker exec -it maresa-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -C
```

Para inyectar las tablas a la base de datos desde sa o un usuario:

```bash
set -a; source sql-server/.env; set +a
docker exec -i maresa-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -d maresa_db -C < sql-server/scripts-sql/tablas/tabla-pedidocabecera.sql
```

Run backend local dentro de ServicioPedidos:
dotnet run --project src/ServicioPedidos.Api/ServicioPedidos.Api.csproj
