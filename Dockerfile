FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/WalletTransfers.Domain/WalletTransfers.Domain.csproj", "src/WalletTransfers.Domain/"]
COPY ["src/WalletTransfers.Application/WalletTransfers.Application.csproj", "src/WalletTransfers.Application/"]
COPY ["src/WalletTransfers.Infrastructure/WalletTransfers.Infrastructure.csproj", "src/WalletTransfers.Infrastructure/"]
COPY ["src/WalletTransfers.Api/WalletTransfers.Api.csproj", "src/WalletTransfers.Api/"]
RUN dotnet restore "src/WalletTransfers.Api/WalletTransfers.Api.csproj"

COPY . .
RUN dotnet publish "src/WalletTransfers.Api/WalletTransfers.Api.csproj" --no-restore --configuration Release --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "WalletTransfers.Api.dll"]
