FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 5002

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["src/backend/Services/Catalog/Catalog.Api/Catalog.Api.csproj", "src/backend/Services/Catalog/Catalog.Api/"]
COPY ["src/backend/Services/Catalog/Catalog.Application/Catalog.Application.csproj", "src/backend/Services/Catalog/Catalog.Application/"]
COPY ["src/backend/Services/Catalog/Catalog.Domain/Catalog.Domain.csproj", "src/backend/Services/Catalog/Catalog.Domain/"]
COPY ["src/backend/Services/Catalog/Catalog.Infrastructure/Catalog.Infrastructure.csproj", "src/backend/Services/Catalog/Catalog.Infrastructure/"]
RUN dotnet restore "src/backend/Services/Catalog/Catalog.Api/Catalog.Api.csproj"
COPY . .
WORKDIR "/src/src/backend/Services/Catalog/Catalog.Api"
RUN dotnet build "Catalog.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Catalog.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Catalog.Api.dll"]
