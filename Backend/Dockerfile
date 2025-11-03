# Use a imagem base do .NET 8.0
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Use a imagem do SDK para build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Instalar ferramentas do Entity Framework
RUN dotnet tool install --global dotnet-ef

# Copie os arquivos de projeto e restaure as dependências
COPY ["Backend.csproj", "./"]
RUN dotnet restore "Backend.csproj"

# Copie todo o código fonte
COPY . .

# Build da aplicação
RUN dotnet build "Backend.csproj" -c Release -o /app/build

# Publish da aplicação
FROM build AS publish
RUN dotnet publish "Backend.csproj" -c Release -o /app/publish

# Imagem final
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Aguarde o SQL Server estar disponível
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
  CMD curl -f http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "Backend.dll"]