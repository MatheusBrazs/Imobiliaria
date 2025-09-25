# Etapa de build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiar arquivos da solução
COPY . .

# Restaurar dependências
RUN dotnet restore Imobiliaria.sln

# Compilar
RUN dotnet publish Imobiliaria.Api/Imobiliaria.Api.csproj -c Release -o /app

# Etapa final - runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "Imobiliaria.Api.dll"]
