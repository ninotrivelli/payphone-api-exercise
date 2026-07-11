# Wallet Transfers API

API REST en .NET 8 para billeteras en dólares y transferencias atómicas, organizada en Clean Architecture.

## Requisitos

- Docker Desktop

## Ejecución

Levantá la base de datos:

```powershell
docker compose up -d
```

Ejecutá la API:

```powershell
dotnet run --project src/WalletTransfers.Api
```

Abrí `http://localhost:5042/swagger` para probar los endpoints.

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

Para probar la API localmente:

```json
{
  "username": "admin",
  "password": "admin123!"
}
```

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
