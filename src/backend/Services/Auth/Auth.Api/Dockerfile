FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 5001

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["src/backend/Services/Auth/Auth.Api/Auth.Api.csproj", "src/backend/Services/Auth/Auth.Api/"]
COPY ["src/backend/Services/Auth/Auth.Application/Auth.Application.csproj", "src/backend/Services/Auth/Auth.Application/"]
COPY ["src/backend/Services/Auth/Auth.Domain/Auth.Domain.csproj", "src/backend/Services/Auth/Auth.Domain/"]
COPY ["src/backend/Services/Auth/Auth.Infrastructure/Auth.Infrastructure.csproj", "src/backend/Services/Auth/Auth.Infrastructure/"]
RUN dotnet restore "src/backend/Services/Auth/Auth.Api/Auth.Api.csproj"
COPY . .
WORKDIR "/src/src/backend/Services/Auth/Auth.Api"
RUN dotnet build "Auth.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Auth.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Auth.Api.dll"]
