# 1. Estágio de Debug (Alvo: debug)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS debug
WORKDIR /src
# ... Instalação do vsdbg ...
# ... Variáveis de ambiente ...

COPY ["GerenciamentoMigracaoMonolitoParaMS.csproj", "./"]
RUN dotnet restore

# O código-fonte será injetado via Volume (docker-compose.yml)
COPY . .

# ENTRYPOINT de DEBUG: Usa 'dotnet watch run' para Hot Reload
ENTRYPOINT [ "dotnet", "watch", "--project", "GerenciamentoMigracaoMonolitoParaMS.csproj", "run", "--urls", "http://+:8090" ]

# ====================================================================

# 2. Estágio de Publish (Alvo: publish)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS publish
# ... (Inalterado)

# ====================================================================

# 3. Estágio de Release (Final) - Alvo: final
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=publish /app/publish .
EXPOSE 8090
ENV ASPNETCORE_URLS=http://+:8090

# ENTRYPOINT de RELEASE: Execução rápida da DLL
ENTRYPOINT ["dotnet", "GerenciamentoMigracaoMonolitoParaMS.dll"]