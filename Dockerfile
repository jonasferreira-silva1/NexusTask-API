# Dockerfile para a API Nexus Task Engine
# Build multi-stage: compila e depois roda a API

# Estágio 1: Build
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /app

# Copia a solução e os projetos
COPY NexusTaskEngine.sln ./
COPY src/NexusTaskEngine.API/NexusTaskEngine.API.csproj src/NexusTaskEngine.API/
COPY src/NexusTaskEngine.Application/NexusTaskEngine.Application.csproj src/NexusTaskEngine.Application/
COPY src/NexusTaskEngine.Domain/NexusTaskEngine.Domain.csproj src/NexusTaskEngine.Domain/
COPY src/NexusTaskEngine.Infrastructure/NexusTaskEngine.Infrastructure.csproj src/NexusTaskEngine.Infrastructure/

# Restaura dependências
RUN dotnet restore src/NexusTaskEngine.API/NexusTaskEngine.API.csproj

# Copia o código fonte
COPY src/ src/

# Publica a API
RUN dotnet publish src/NexusTaskEngine.API/NexusTaskEngine.API.csproj -c Release -o /app/publish

# Estágio 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "NexusTaskEngine.API.dll"]
