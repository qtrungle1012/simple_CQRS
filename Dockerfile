FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src


COPY ["StockApi.WebApi/StockApi.WebApi.csproj", "StockApi.WebApi/"]
COPY ["StockApi.Application/StockApi.Application.csproj", "StockApi.Application/"]
COPY ["StockApi.Domain/StockApi.Domain.csproj", "StockApi.Domain/"]
COPY ["StockApi.Infrastructure/StockApi.Infrastructure.csproj", "StockApi.Infrastructure/"]

RUN dotnet restore "./StockApi.WebApi/StockApi.WebApi.csproj"

COPY . .

WORKDIR "/src/StockApi.WebApi"
RUN dotnet build "./StockApi.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./StockApi.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

USER $APP_UID

ENTRYPOINT ["dotnet", "StockApi.WebApi.dll"]