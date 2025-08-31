FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 5003

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["src/backend/Services/Logger/Logger.Api/Logger.Api.csproj", "src/backend/Services/Logger/Logger.Api/"]
COPY ["src/backend/Services/Logger/Logger.Application/Logger.Application.csproj", "src/backend/Services/Logger/Logger.Application/"]
COPY ["src/backend/Services/Logger/Logger.Domain/Logger.Domain.csproj", "src/backend/Services/Logger/Logger.Domain/"]
COPY ["src/backend/Services/Logger/Logger.Infrastructure/Logger.Infrastructure.csproj", "src/backend/Services/Logger/Logger.Infrastructure/"]
RUN dotnet restore "src/backend/Services/Logger/Logger.Api/Logger.Api.csproj"
COPY . .
WORKDIR "/src/src/backend/Services/Logger/Logger.Api"
RUN dotnet build "Logger.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Logger.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Logger.Api.dll"]
