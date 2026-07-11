# Wallet Transfers API

API REST en .NET 8 para billeteras en dólares y transferencias atómicas, organizada en Clean Architecture.

## Requisitos

- .NET SDK 8
- SQL Server LocalDB o una instancia de SQL Server

## Ejecución

Actualizá `ConnectionStrings:WalletTransfers` y los valores de `Jwt` en `src/WalletTransfers.Api/appsettings.json`. Para desarrollo, la configuración incluida usa SQL Server LocalDB. Luego ejecutá:

```powershell
dotnet run --project src/WalletTransfers.Api
```

La base se crea automáticamente al iniciar. Swagger queda disponible en `/swagger`.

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

Las pruebas de integración usan SQLite en memoria y no requieren SQL Server local.
