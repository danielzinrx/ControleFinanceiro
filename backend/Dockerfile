# ==============================================================================
# Dockerfile Multi-stage — ControleFinanceiro API (.NET 10)
# Boas práticas DevSecOps: imagem runtime enxuta, sem SDK e execução non-root.
# ==============================================================================

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copia apenas os .csproj primeiro para aproveitar cache de camadas no restore
COPY ControleFinanceiro.Domain/ControleFinanceiro.Domain.csproj ControleFinanceiro.Domain/
COPY ControleFinanceiro.Application/ControleFinanceiro.Application.csproj ControleFinanceiro.Application/
COPY ControleFinanceiro.Infrastructure/ControleFinanceiro.Infrastructure.csproj ControleFinanceiro.Infrastructure/
COPY ControleFinanceiro.Api/ControleFinanceiro.Api.csproj ControleFinanceiro.Api/

RUN dotnet restore ControleFinanceiro.Api/ControleFinanceiro.Api.csproj

# Copia o restante do código-fonte da API e publica em Release
COPY ControleFinanceiro.Domain/ ControleFinanceiro.Domain/
COPY ControleFinanceiro.Application/ ControleFinanceiro.Application/
COPY ControleFinanceiro.Infrastructure/ ControleFinanceiro.Infrastructure/
COPY ControleFinanceiro.Api/ ControleFinanceiro.Api/

ARG APP_VERSION=1.0.0
RUN dotnet publish ControleFinanceiro.Api/ControleFinanceiro.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false \
    /p:Version=${APP_VERSION}

# ── Runtime Stage ──────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ARG APP_VERSION=1.0.0
ARG GIT_SHA=local

LABEL org.opencontainers.image.title="ControleFinanceiro API" \
      org.opencontainers.image.description="API REST de Controle Financeiro Pessoal em .NET 10" \
      org.opencontainers.image.version="${APP_VERSION}" \
      org.opencontainers.image.revision="${GIT_SHA}" \
      org.opencontainers.image.source="https://github.com/danielzinrx/ControleFinanceiro"

ENV ASPNETCORE_URLS=http://+:8080 \
    DOTNET_EnableDiagnostics=0

EXPOSE 8080

COPY --from=build /app/publish .

# Executa como usuário não-privilegiado (DevSecOps)
USER $APP_UID

ENTRYPOINT ["dotnet", "ControleFinanceiro.Api.dll"]
