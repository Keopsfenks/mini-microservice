FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5003

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/backend/Services/Logger/Logger.Api/Logger.Api.csproj", "src/backend/Services/Logger/Logger.Api/"]
RUN dotnet restore "src/backend/Services/Logger/Logger.Api/Logger.Api.csproj"
COPY . .
WORKDIR "/src/src/backend/Services/Logger/Logger.Api"
RUN dotnet build "Logger.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Logger.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Logger.Api.dll"]
