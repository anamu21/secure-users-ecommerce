# ======================
# Etapa 1: Build (.NET SDK)
# ======================
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiamos la solución y los .csproj (para aprovechar la cache)
COPY SecureUsers.sln ./
COPY src/SecureUsers.Domain/SecureUsers.Domain.csproj src/SecureUsers.Domain/
COPY src/SecureUsers.Application/SecureUsers.Application.csproj src/SecureUsers.Application/
COPY src/SecureUsers.Infrastructure/SecureUsers.Infrastructure.csproj src/SecureUsers.Infrastructure/
COPY src/SecureUsers.Api/SecureUsers.Api.csproj src/SecureUsers.Api/

# Restaurar dependencias
RUN dotnet restore src/SecureUsers.Api/SecureUsers.Api.csproj

# Copiar todo el código
COPY . .

# Publicar en modo Release
RUN dotnet publish src/SecureUsers.Api/SecureUsers.Api.csproj \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

# ======================
# Etapa 2: Runtime (ASP.NET)
# ======================
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# Copiamos lo publicado desde la etapa build
COPY --from=build /app/publish .

# Railway suele usar la variable PORT, pero aquí fijamos 8080
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# Nombre del dll de tu API
ENTRYPOINT ["dotnet", "SecureUsers.Api.dll"]

