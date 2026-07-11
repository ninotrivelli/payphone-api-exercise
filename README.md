# Wallet Transfers API

API REST en .NET 8 para billeteras en dólares y transferencias atómicas, organizada en Clean Architecture.

## Requisitos

- Docker Desktop

## Ejecución

Levantá solamente SQL Server:

```powershell
docker compose up -d
```

SQL Server queda expuesto en `localhost:1433` y persiste los datos en el volumen `sqlserver-data`. Ejecutá y depurá la API desde Rider con el perfil de `WalletTransfers.Api`; la configuración incluida ya apunta al contenedor.

La contraseña de desarrollo por defecto de `sa` es `LocalDevPassword123!`. Para usar otra, definí `MSSQL_SA_PASSWORD` antes de iniciar:

```powershell
$env:MSSQL_SA_PASSWORD = "OtraClaveSegura123!"
docker compose up -d
```

Si cambiás esa contraseña, actualizá también `ConnectionStrings:WalletTransfers` con el mismo valor antes de ejecutar la API desde Rider.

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
