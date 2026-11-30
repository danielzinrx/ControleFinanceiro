# ⬡ ControleFinanceiro — Sistema de Controle Financeiro Pessoal

<div align="center">

![Finance Control System](https://img.shields.io/badge/Finance%20Control-System-00f5ff?style=for-the-badge&labelColor=0d0d0d)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?style=for-the-badge&labelColor=0d0d0d)
![Docker](https://img.shields.io/badge/Docker-Containerizado-2496ED?style=for-the-badge&labelColor=0d0d0d)
![GitHub Actions](https://img.shields.io/badge/CI%2FCD-GitHub%20Actions-2088FF?style=for-the-badge&labelColor=0d0d0d)
![xUnit](https://img.shields.io/badge/testes-33%20cases-ffd700?style=for-the-badge&labelColor=0d0d0d)

**API REST em .NET 10 (Clean Architecture) com PostgreSQL, containerização Docker, pipeline CI/CD + DevSecOps no GitHub Actions e observabilidade.**

</div>

---

## 👥 Integrantes da Dupla

| Nome Completo | GitHub |
|---------------|--------|
| **Felipe Gabriel do Nascimento Rodrigues** | https://github.com/Kyon-S2 |
| **Daniel Carlos Delfino dos Santos** | https://github.com/danielzinrx |

---

## 📌 1. Sobre a Aplicação e API

O **ControleFinanceiro** é um sistema de controle de gastos e ganhos pessoais com API REST desenvolvida em **C# / .NET 10** seguindo **Clean Architecture** (`Domain`, `Application`, `Infrastructure`, `Api`), persistência em **PostgreSQL 16** via Entity Framework Core e isolamento de dados por usuário autenticado via **JWT**.

### Principais Funcionalidades
- 🔐 **Autenticação JWT** (`POST /api/auth/register`, `POST /api/auth/login`) com hash de senha em **BCrypt**
- 🛡️ **Proteção Antiabuso** — normalização de e-mail (`EmailNormalizer`), bloqueio de domínios descartáveis e *Rate Limiting* por IP
- 🏷️ **Categorias Dinâmicas** (`/api/categorias`) — CRUD completo por usuário
- ➕ **CRUD de Gastos** (`/api/gastos`) — criação, listagem com filtros (`nome`, `categoriaId`, `mes`), edição e remoção
- 💰 **CRUD de Ganhos** (`/api/ganhos`) — criação, listagem com filtros, edição, remoção e flag de ganho fixo mensal
- 🎯 **Limite Mensal** (`/api/limite`) — definição de teto de gastos no banco
- 📈 **Resumo Financeiro** (`/api/resumo?mes=yyyy-MM`) — total de gastos, ganhos, saldo, quantidade, maior gasto e status do limite (`Ok`, `Alerta80`, `Estourado`)
- 🩺 **Monitoramento & Saúde** (`/health`, `/health/live`) — verificação de conectividade com o banco e status do serviço
- 📚 **Swagger UI & RFC 7807** — documentação interativa (`/swagger`) e respostas de erro padronizadas (`ProblemDetails`)

---

## 🛠️ 2. Tecnologias e Ferramentas Utilizadas

| Categoria | Tecnologia / Ferramenta |
|-----------|--------------------------|
| **Backend / API** | C#, .NET 10, ASP.NET Core Web API (Clean Architecture) |
| **Banco de Dados** | PostgreSQL 16 (`postgres:16-alpine`) + Entity Framework Core (Npgsql) |
| **Autenticação e Segurança** | JWT Bearer, BCrypt.Net-Next, Rate Limiting, Headers de Segurança, Trivy, `dotnet list --vulnerable` |
| **Testes Automatizados** | xUnit, `WebApplicationFactory` (`Microsoft.AspNetCore.Mvc.Testing`), SQLite in-memory |
| **Documentação API** | Swagger UI (Swashbuckle) |
| **Containerização e Infra** | Docker (multi-stage, non-root), Docker Compose, variáveis de ambiente (`.env`) |
| **CI/CD e Registro** | GitHub Actions (`.github/workflows/ci.yml`, `.github/workflows/cd.yml`) + GitHub Container Registry (GHCR) |
| **Observabilidade** | ASP.NET Core Health Checks (`/health`, `/health/live`), logs estruturados (JSON Console em produção) e `X-Correlation-Id` |
| **Frontend (opcional)** | HTML5, CSS3, JavaScript (ES6+) consumindo a API REST |

---

## 🚀 3. Como Executar e Testar a API

### Opção A — Execução Completa e Reproduzível com Docker Compose (Recomendado)

**Pré-requisitos:** [Docker](https://www.docker.com/) e Docker Compose v2+.

```bash
# 1. Clone o repositório e acesse a pasta
git clone https://github.com/danielzinrx/ControleFinanceiro.git
cd ControleFinanceiro

# 2. Crie o arquivo de variáveis de ambiente a partir do modelo
cp backend/.env.example backend/.env
# Edite backend/.env e defina POSTGRES_PASSWORD e JWT_KEY (mínimo 32 caracteres)

# 3. Suba o PostgreSQL e a API containerizada (as migrations rodam automaticamente com AUTO_MIGRATE=true)
docker compose -f backend/docker-compose.yml up -d --build

# 4. Verifique os containers e os logs da aplicação
docker compose -f backend/docker-compose.yml ps
docker compose -f backend/docker-compose.yml logs -f api
```

A API estará disponível em `http://localhost:5065`:
- **Health Check:** `http://localhost:5065/health`
- **Swagger UI:** `http://localhost:5065/swagger`

### Opção B — Execução Local com .NET 10 SDK + PostgreSQL no Docker

**Pré-requisitos:** [.NET 10 SDK](https://dotnet.microsoft.com/) e Docker.

```bash
cp backend/.env.example backend/.env
# Preencha backend/.env e suba apenas o banco de dados:
docker compose -f backend/docker-compose.yml up -d postgres

# Execute a API em modo Development (lê appsettings.Development.json e aplica migrations):
dotnet run --project backend/ControleFinanceiro.Api
```

### Exemplos Rápidos de Teste da API (`curl`)

```bash
# 1. Verificar saúde da API e conexão com o PostgreSQL
curl -i http://localhost:5065/health

# 2. Cadastrar um usuário
curl -X POST http://localhost:5065/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"email":"aluno.devops@exemplo.com","senha":"SenhaForte123"}'

# 3. Autenticar e copiar o token retornado
curl -X POST http://localhost:5065/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"aluno.devops@exemplo.com","senha":"SenhaForte123"}'

# 4. Criar categoria e consultar resumo (substitua <TOKEN>)
curl -X POST http://localhost:5065/api/categorias \
  -H "Authorization: Bearer <TOKEN>" \
  -H "Content-Type: application/json" \
  -d '{"nome":"Alimentação"}'

curl -H "Authorization: Bearer <TOKEN>" \
  "http://localhost:5065/api/resumo?mes=2026-11"
```

---

## 🌿 4. Estratégia de Versionamento e Colaboração com Git

Adotamos uma estratégia baseada em **GitFlow adaptado** para integração contínua e colaboração entre os dois integrantes:

| Branch / Padrão | Finalidade |
|-----------------|------------|
| `main` | Branch estável de produção / entregas validadas |
| `develop` | Branch principal de integração das funcionalidades e correções da dupla |
| `feature/<nome>` | Desenvolvimento isolado de novas funcionalidades (ex.: `feature/healthcheck-observability`) |
| `fix/<nome>` | Correções de bugs ou ajustes identificados no pipeline de CI (ex.: `fix/validacao-teste`) |
| Tags `v*.*.*` | Marcação de versões imutáveis para entrega/release (ex.: `v1.0.0`) |

### Fluxo de Trabalho e Evidências de Colaboração
1. Cada integrante cria uma branch `feature/*` ou `fix/*` a partir de `develop`.
2. Commits seguem mensagens descritivas no padrão convencional (`feat:`, `fix:`, `docs:`, `ci:`, `test:`).
3. A integração para `develop` (e de `develop` para `main`) é realizada via **Pull Request** no GitHub, exigindo execução verde do pipeline de CI (`build-and-test`, `devsecops-scan`, `docker-build-and-deliver` e `smoke-deploy`).
4. O histórico de commits (`git log`) e os Pull Requests registrados no GitHub comprovam a participação ativa de **Daniel Carlos** e **Felipe Gabriel**.

---

## ⚙️ 5. Pipeline de CI/CD e DevSecOps (GitHub Actions)

Os pipelines estão definidos em [`.github/workflows/ci.yml`](.github/workflows/ci.yml) (CI + DevSecOps + Build/Entrega Docker + Smoke Test) e [`.github/workflows/cd.yml`](.github/workflows/cd.yml) (CD / Release / Implantação e Rollback versionados).

```mermaid
flowchart LR
    A["Push / Pull Request<br/>(main, develop, feature/*, fix/*)"] --> B["1. Build & Testes<br/>(restore, build, xUnit, publish)"]
    A --> C["2. DevSecOps Scan<br/>(dotnet vulnerable + Trivy Secrets/FS)"]
    B --> D["3. Artefato & Docker<br/>(Dockerfile multi-stage, Trivy Image, GHCR)"]
    C --> D
    D --> E["4. Smoke Deploy<br/>(Docker Compose + Postgres + GET /health)"]
    E --> F["CD / Release (cd.yml)<br/>(Tag v* ou workflow_dispatch + Rollback)"]
```

### Etapas Automatizadas Implementadas
1. **`build-and-test` (CI):**
   - Checkout do código-fonte (`actions/checkout@v4`).
   - Setup do `.NET 10 SDK` (`actions/setup-dotnet@v4`).
   - `dotnet restore` e `dotnet build --configuration Release`.
   - Execução dos testes automatizados `dotnet test` com geração de relatório `.trx` (`test-results-trx`). A falha de qualquer teste obrigatório interrompe imediatamente o pipeline.
   - Publicação da API (`dotnet publish`) e upload do artefato `api-publish-artifact`.
2. **`devsecops-scan` (DevSecOps):**
   - Auditoria de vulnerabilidades em pacotes NuGet (`dotnet list backend/ControleFinanceiro.slnx package --vulnerable --include-transitive`).
   - Scan de segredos expostos via **Trivy (`scanners: secret`, `exit-code: 1`)**, bloqueando o pipeline caso qualquer credencial seja commitada.
   - Scan de vulnerabilidades em dependências e configurações (`scanners: vuln,misconfig`).
3. **`docker-build-and-deliver` (Artefato e Entrega):**
   - Construção da imagem Docker multi-stage ([`backend/Dockerfile`](backend/Dockerfile)) com usuário não-root.
   - Geração de tags de rastreabilidade via `docker/metadata-action@v5` (`sha-<commit>`, nome da branch, `latest` e tags semver `v*`).
   - Autenticação no **GHCR** usando `${{ secrets.GITHUB_TOKEN }}` e publicação da imagem em `ghcr.io/<owner>/controlefinanceiro-api`.
   - Scan de vulnerabilidades da imagem gerada com **Trivy (`image-ref`)**.
   - Upload do pacote `deploy-bundle` (`docker-compose.yml`, `.env.example`, `IMAGE_VERSION.txt`).
4. **`smoke-deploy` (Verificação de Implantação):**
   - Sobe `postgres` + `api` em container no runner via `docker compose -f backend/docker-compose.yml`.
   - Aguarda e valida `GET /health` (`200 Healthy`), `GET /health/live` e `/swagger/v1/swagger.json`, exibindo os logs estruturados da API.

---

## 🧪 6. Testes Automatizados (xUnit)

O projeto possui **33 casos de teste automatizados** em [`backend/ControleFinanceiro.Tests`](backend/ControleFinanceiro.Tests), divididos em testes unitários e de integração:

| Suíte | Cobertura | Casos |
|-------|-----------|-------|
| `Unit/EmailNormalizerTests.cs` | Normalização de Gmail/Googlemail, outros domínios e detecção de e-mails descartáveis | 8 |
| `Unit/ValidacaoRulesTests.cs` | Validação de nomes (vazio, apenas dígitos) e valores positivos em lançamentos | 14 |
| `Unit/ResumoServiceTests.cs` | Cálculo de totais, saldo e status do limite (`Ok`, `Alerta80`, `Estourado`) com SQLite | 3 |
| `Integration/AuthAndGastosIntegrationTests.cs` | Fluxo ponta a ponta com `WebApplicationFactory`: registro, login JWT, categoria, gasto e conflito `409` | 2 |
| `Integration/ObservabilityAndHealthTests.cs` | `/health`, `/health/live`, `X-Correlation-Id`, headers de segurança, `401` sem JWT e `404` RFC 7807 | 6 |

Execução local:
```bash
dotnet test backend/ControleFinanceiro.slnx --verbosity normal
```

No GitHub Actions, qualquer falha nos testes retorna código de saída diferente de zero no passo `dotnet test`, bloqueando os jobs subsequentes (`docker-build-and-deliver` e `smoke-deploy`).

---

## 📦 7. Artefatos e Conteinerização

- **Artefato principal:** Imagem Docker **`ghcr.io/danielzinrx/controlefinanceiro-api`** construída a partir de [`backend/Dockerfile`](backend/Dockerfile).
- **Rastreabilidade:** Cada execução gera tags imutáveis por commit (`sha-<7chars>`), branch (`develop`, `main`), versão semântica (`v1.0.0`) e `latest`, além de labels OCI (`org.opencontainers.image.revision`, `org.opencontainers.image.version`).
- **Artefatos complementares no GitHub Actions:** `api-publish-artifact` (binários publicados), `test-results-trx` (relatório de testes) e `deploy-bundle` (`docker-compose.yml` + `.env.example` + versão da imagem).

---

## 🚢 8. Estratégia de Entrega, Implantação (CD), Atualização e Rollback

### Distinção das Etapas do Ciclo
| Etapa | O que ocorre | Onde acontece |
|-------|--------------|---------------|
| **Construção (Build)** | `dotnet restore`, `dotnet build` e compilação da imagem Docker | Job `build-and-test` e `Dockerfile` |
| **Teste** | Execução dos 33 casos xUnit + scans DevSecOps (Trivy / NuGet audit) | Jobs `build-and-test` e `devsecops-scan` |
| **Entrega (Delivery)** | Publicação da imagem versionada no GHCR e geração do `deploy-bundle` | Job `docker-build-and-deliver` |
| **Implantação (Deploy)** | Download da imagem no ambiente alvo e execução com Docker Compose + PostgreSQL | Workflow `cd.yml` / Servidor local |

### Como Implantar ou Atualizar Versão
No ambiente de execução (com `backend/.env` configurado):
```bash
# Defina a tag da nova versão desejada em backend/.env (ou via variável de ambiente)
export API_IMAGE=ghcr.io/danielzinrx/controlefinanceiro-api:sha-abc1234

# Baixa a imagem exata do registro e recria apenas o container da API sem perder os dados do volume pgdata
docker compose -f backend/docker-compose.yml pull api
docker compose -f backend/docker-compose.yml up -d --no-build

# Confirma saúde após a atualização
curl -fsS http://localhost:5065/health
```

### Como Realizar Rollback para Versão Anterior
Como todas as builds geram tags imutáveis (`sha-<commit>` e `v*.*.*`), caso uma nova versão apresente problema após o deploy:
1. **Via linha de comando:** aponte `API_IMAGE` para a tag estável anterior e execute:
   ```bash
   export API_IMAGE=ghcr.io/danielzinrx/controlefinanceiro-api:v1.0.0
   docker compose -f backend/docker-compose.yml pull api
   docker compose -f backend/docker-compose.yml up -d --no-build
   ```
2. **Via GitHub Actions (`cd.yml`):** execute **Run workflow (`workflow_dispatch`)** informando a `image_tag` estável anterior para validar automaticamente o rollback.

---

## 🏗️ 9. Infraestrutura e Configuração de Ambientes

- **Requisitos mínimos:** Docker Engine 24+, Docker Compose v2+, 512 MB RAM disponíveis, portas `5065` (API HTTP) e `5432` (PostgreSQL).
- **Configuração externalizada:** Nenhuma senha ou chave de produção fica no código-fonte (`appsettings.json` mantém `ConnectionStrings:Default` e `Jwt:Key` vazios). Em produção, a API exige `Jwt:Key` configurada via variável de ambiente (`Jwt__Key`), lançando erro de inicialização caso esteja ausente.
- **Modelo de ambiente:** [`backend/.env.example`](backend/.env.example) documenta todas as variáveis necessárias (`POSTGRES_DB`, `POSTGRES_USER`, `POSTGRES_PASSWORD`, `JWT_KEY`, `API_PORT`, `API_IMAGE`, `AUTO_MIGRATE`).

---

## 🔒 10. Segurança e Boas Práticas (DevSecOps)

- **Zero segredos versionados:** `.env` e `config.js` estão bloqueados no `.gitignore` e `.dockerignore`; o pipeline utiliza `GITHUB_TOKEN` (GitHub Secrets) automaticamente para autenticar no GHCR.
- **Container endurecido (Hardening):** Build multi-stage (sem compilador/SDK na imagem final), `DOTNET_EnableDiagnostics=0` e execução com usuário não-privilegiado (`USER $APP_UID`).
- **Proteção na camada HTTP:** Rate Limiting nas rotas de autenticação (`/api/auth/register` e `/api/auth/login`), bloqueio de e-mails descartáveis, isolamento de dados por `UsuarioId` extraído do JWT e headers de segurança (`X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy: no-referrer`).
- **Verificações automatizadas no CI:** Auditoria de dependências (`dotnet list package --vulnerable`) e **Trivy** (detecção de segredos, vulnerabilidades e misconfigurações no repositório e na imagem Docker).

---

## 📊 11. Monitoramento e Observabilidade

- **Health Checks:**
  - `GET /health` — verifica a saúde da aplicação e testa conectividade real com o PostgreSQL (`DatabaseHealthCheck`). Retorna `200 OK` (`Healthy`) ou `503 Service Unavailable` (`Unhealthy`) caso o banco caia.
  - `GET /health/live` — *liveness probe* rápida indicando que o processo HTTP está ativo.
- **Logs Estruturados e Rastreamento:**
  - `RequestObservabilityMiddleware` gera/propaga o header `X-Correlation-Id` e registra método, rota, status HTTP e tempo de execução (`ElapsedMs`) sem vazar senhas ou tokens.
  - Em `Production`, a API utiliza `AddJsonConsole` para saída em JSON estruturado, facilitando análise via `docker compose logs` ou coletores de logs.
  - `ExceptionHandlingMiddleware` registra exceções com contexto e devolve erro padronizado RFC 7807 (`ProblemDetails`) contendo `correlationId`.
- **Como identificar uma falha pós-implantação:**
  1. Consultar `GET /health` — se o PostgreSQL estiver fora do ar, o endpoint retorna HTTP `503` detalhando `"status": "Unhealthy"` no check `database`.
  2. Inspecionar os logs com `docker compose -f backend/docker-compose.yml logs --tail=100 api` filtrando pelo `correlationId` devolvido na resposta `ProblemDetails` ou no header `X-Correlation-Id`.

---

## 📸 12. Evidências do Pipeline (GitHub Actions)

> Consulte o guia completo para registro das evidências e entrega no Moodle em [`docs/ENTREGA_E_EVIDENCIAS.md`](docs/ENTREGA_E_EVIDENCIAS.md).

| Tipo de Execução | Status | Link da Execução (GitHub Actions) | Causa / Correção |
|------------------|--------|-----------------------------------|------------------|
| **Execução com Falha Controlada (PR #2)** | ❌ Failed | [Run #46439112284](https://github.com/danielzinrx/ControleFinanceiro/actions/runs/46439112284) | Asserção de `ValidateNome_NomeApenasComDigitos_LancaExcecao` em `ValidacaoRulesTests.cs` alterada intencionalmente para esperar `Assert.Null(ex)`. Identificado no log do job `1. Build, Testes Automatizados e Artefato .NET` (passo `Executar testes automatizados (xUnit)`), bloqueando `docker-build-and-deliver` e `smoke-deploy`. |
| **Execução Bem-Sucedida (PR #2 após correção)** | ✅ Success | [Run #46439342975](https://github.com/danielzinrx/ControleFinanceiro/actions/runs/46439342975) | Asserção revertida para `Assert.Throws<ValidacaoException>` no commit `dd6e70a`. Todos os 4 jobs (`build-and-test`, `devsecops-scan`, `docker-build-and-deliver` e `smoke-deploy`) concluídos com sucesso. |
| **Publicação da Imagem no GHCR (`develop`)** | ✅ Success | [Run #46438609347](https://github.com/danielzinrx/ControleFinanceiro/actions/runs/46438609347) | Push na branch `develop` gerando e publicando a imagem no GHCR com as tags `develop`, `latest` e `sha-7e56ba0`. |

- **Pull Request da demonstração:** [PR #2 — test: demonstração de falha controlada no pipeline CI](https://github.com/danielzinrx/ControleFinanceiro/pull/2)
- **Imagem Docker no GHCR:** [`ghcr.io/danielzinrx/controlefinanceiro-api`](https://github.com/danielzinrx/ControleFinanceiro/pkgs/container/controlefinanceiro-api) (`develop`, `latest`, `sha-7e56ba0`)

---

## 📁 Estrutura do Repositório

```
ControleFinanceiro/
├── .github/
│   └── workflows/
│       ├── ci.yml                              # Pipeline CI + DevSecOps + Docker/GHCR + Smoke Test
│       └── cd.yml                              # Pipeline CD (Release v* e deploy/rollback manual)
├── backend/
│   ├── ControleFinanceiro.slnx                 # Solution .NET 10
│   ├── Dockerfile                              # Build multi-stage e runtime non-root
│   ├── .dockerignore
│   ├── docker-compose.yml                      # Stack reproduzível (PostgreSQL 16 + API)
│   ├── .env.example                            # Variáveis de ambiente documentadas
│   ├── ControleFinanceiro.Domain/              # Entidades e EmailNormalizer
│   ├── ControleFinanceiro.Application/         # Services, DTOs, regras e interfaces
│   ├── ControleFinanceiro.Infrastructure/      # EF Core, AppDbContext, migrations, JWT/BCrypt
│   ├── ControleFinanceiro.Api/                 # Controllers, HealthCheck, Middlewares, Swagger
│   └── ControleFinanceiro.Tests/               # 33 testes unitários e de integração (xUnit)
├── docs/
│   └── ENTREGA_E_EVIDENCIAS.md                 # Roteiro de falha controlada, Moodle e apresentação
├── PROGRESSO.md
└── README.md
```
