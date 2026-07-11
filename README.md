# Wallet Transfers API

API REST en .NET 8 para billeteras en dólares y transferencias atómicas, organizada en Clean Architecture.

## Requisitos

- Docker Desktop

## Ejecución

Levantá la API y SQL Server con un único comando:

```powershell
docker compose up --build
```

La API queda disponible en `http://localhost:8080` y Swagger en `http://localhost:8080/swagger`. SQL Server queda expuesto en `localhost:1433` y persiste los datos en el volumen `sqlserver-data`.

La contraseña de desarrollo por defecto de `sa` es `LocalDevPassword123!`. Para usar otra, definí `MSSQL_SA_PASSWORD` antes de iniciar:

```powershell
$env:MSSQL_SA_PASSWORD = "OtraClaveSegura123!"
docker compose up --build
```

Para detener los servicios conservando los datos:

```powershell
docker compose down
```

Para eliminar también la base local:

```powershell
docker compose down --volumes
```

La base y sus tablas se crean automáticamente al iniciar la API.

## Autenticación

Solicitá un token en `POST /api/auth/login` con las credenciales de `Jwt:Username` y `Jwt:Password`. Usá el resultado como `Authorization: Bearer <accessToken>`.

## Endpoints

| Método | Ruta | Autenticación | Descripción |
| --- | --- | --- | --- |
| POST | `/api/auth/login` | No | Obtiene un JWT. |
| POST | `/api/wallets` | Sí | Crea una billetera. |
| GET | `/api/wallets/{id}` | Sí | Consulta una billetera. |
| POST | `/api/transfers` | Sí | Transfiere saldo y registra débito/crédito de forma atómica. |
| GET | `/api/movements?walletId={id}` | No | Consulta el historial; `walletId` es opcional. |

## Ejemplos

Crear una billetera:

```json
{
  "documentId": "12345678",
  "name": "Ada Lovelace",
  "initialBalance": 100.00
}
```

Transferir saldo:

```json
{
  "sourceWalletId": 1,
  "destinationWalletId": 2,
  "amount": 25.00
}
```

## Pruebas

```powershell
dotnet test Payphone.slnx
```

Las pruebas de integración usan SQLite en memoria y no requieren Docker.
