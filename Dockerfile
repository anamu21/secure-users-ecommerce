# Etapa 1: build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiamos todo el código de la solución
COPY . .

# Restaurar paquetes y compilar en Release
RUN dotnet restore src/SecureUsers.Api/SecureUsers.Api.csproj
RUN dotnet publish src/SecureUsers.Api/SecureUsers.Api.csproj -c Release -o /app/publish

# Etapa 2: runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# Copiar lo publicado
COPY --from=build /app/publish .

# Puerto dentro del contenedor
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "SecureUsers.Api.dll"]

# Construir la imagen
docker build -t secureusers-api .

# Correr el contenedor
docker run -p 5000:8080 --name secureusers-container secureusers-api
