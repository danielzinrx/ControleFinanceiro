# Guia de Evidências, Falha Controlada, Moodle e Apresentação

Este guia auxilia a dupla (**Daniel** e **Felipe**) a gerar as evidências reais no GitHub após o push da branch `develop` e a preparar os entregáveis obrigatórios no Moodle.

---

## 1. Como Demonstrar a Falha Real Controlada + Correção via PR

O professor exige **pelo menos uma execução com falha real controlada** e **uma execução bem-sucedida** no histórico do GitHub Actions, explicando causa, identificação e correção.

Siga estes passos no GitHub após enviar `develop`:

1. Crie uma branch de demonstração a partir de `develop`:
   ```bash
   git checkout develop
   git pull origin develop
   git checkout -b fix/demonstracao-falha-ci
   ```
2. Introduza uma falha real e controlada (por exemplo, alterando temporariamente um valor esperado em `backend/ControleFinanceiro.Tests/Unit/ValidacaoRulesTests.cs` ou quebrando uma regra de negócio):
   ```bash
   # Exemplo: alterar Assert.Throws para falhar um teste obrigatório
   git add .
   git commit -m "test: simular falha controlada de regra de negócio no CI"
   git push -u origin fix/demonstracao-falha-ci
   ```
3. Abra um **Pull Request** de `fix/demonstracao-falha-ci` para `develop`:
   - O GitHub Actions executará o workflow `ci.yml`.
   - O job **`1. Build, Testes Automatizados e Artefato .NET`** falhará no passo **`Executar testes automatizados (xUnit)`**, impedindo a geração da imagem Docker e a entrega no GHCR.
   - **Guarde o link e tire print da tela do Actions mostrando o erro no teste.**
4. Corrija o problema na mesma branch, faça commit e push:
   ```bash
   # Reverter/corrigir o teste
   git add .
   git commit -m "fix: corrigir validação que causou falha no pipeline de CI"
   git push
   ```
   - O Actions rodará novamente no PR e ficará **verde (Success)** em todos os 4 jobs (`build-and-test`, `devsecops-scan`, `docker-build-and-deliver`, `smoke-deploy`).
   - **Faça o merge do PR para `develop`**, de preferência com revisão do outro integrante da dupla.
5. Atualize a tabela da seção **12. Evidências do Pipeline** no `README.md` com os dois links reais (falha e sucesso) e faça um PR final de `develop` para `main` (opcionalmente criando a tag `v1.0.0` para disparar o workflow `cd.yml`).

---

## 2. Como Simular Falha Pós-Implantação (Observabilidade — Requisito 9)

Durante a apresentação prática, para demonstrar como identificar uma falha após a implantação:
1. Com a stack rodando via `docker compose -f backend/docker-compose.yml up -d`, consulte `GET http://localhost:5065/health` -> retornará `200 OK` com `"status": "Healthy"`.
2. Pare apenas o container do banco de dados:
   ```bash
   docker compose -f backend/docker-compose.yml stop postgres
   ```
3. Consulte `GET http://localhost:5065/health` novamente -> a API responderá **`503 Service Unavailable`** com `"status": "Unhealthy"` no check `database`.
4. Consulte os logs da API:
   ```bash
   docker compose -f backend/docker-compose.yml logs --tail=30 api
   ```
   Os logs estruturados em JSON mostrarão o alerta de falha no health check e o `CorrelationId` da requisição.
5. Suba o banco novamente (`docker compose -f backend/docker-compose.yml start postgres`) e verifique o retorno imediato para `200 Healthy`.

---

## 3. Checklist da Entrega Individual no Moodle

> **Atenção:** Os **dois integrantes** devem enviar a entrega individualmente nas próprias contas do Moodle.

- [ ] **Link do repositório GitHub** (público/acessível ao professor) com código, `.github/workflows/`, `README.md`, histórico de commits, PRs e Actions.
- [ ] **Documento PDF de evidências** contendo:
  - Descrição do projeto e identificação dos 2 integrantes
  - Tecnologias utilizadas e estratégia de versionamento (branches + PRs)
  - Explicação do pipeline CI/CD e DevSecOps
  - Prints e links das execuções com **sucesso** e **falha controlada** (explicando causa e correção)
  - Estratégia de deploy, atualização e rollback
  - Identificação da imagem Docker no GHCR (`ghcr.io/danielzinrx/controlefinanceiro-api`)
- [ ] **Link/identificação do artefato gerado** (URL do pacote no GHCR ou tag da imagem).
- [ ] **Slides ou material de apoio** utilizados na apresentação (caso utilizem).

---

## 4. Roteiro Final de Apresentação (Sucesso, Falha, Artefato, Deploy e Rollback)

1. **Integrante 1 — Aplicação, Git e Testes:** Apresentação da API (.NET 10, Clean Architecture, Swagger, endpoints), estratégia Git/GitHub (`main`, `develop`, `fix/*`, PRs #1 e #2) e testes automatizados (33 casos xUnit).
2. **Integrante 2 — Pipeline CI/CD, Artefato, Deploy e Observabilidade:**
   - **Execução com falha:** mostrar [Run #46439112284](https://github.com/danielzinrx/ControleFinanceiro/actions/runs/46439112284) no [PR #2](https://github.com/danielzinrx/ControleFinanceiro/pull/2), destacando a falha no passo `Executar testes automatizados (xUnit)` e os jobs seguintes bloqueados (`skipped`).
   - **Execução com sucesso:** mostrar [Run #46439342975](https://github.com/danielzinrx/ControleFinanceiro/actions/runs/46439342975) (PR #2 verde após correção) e [Run #46438609347](https://github.com/danielzinrx/ControleFinanceiro/actions/runs/46438609347) (publicação no GHCR).
   - **Artefato GHCR:** mostrar o pacote `ghcr.io/danielzinrx/controlefinanceiro-api` com tags `sha-7e56ba0`, `develop` e `latest`.
   - **Deploy e Rollback:** demonstrar `API_IMAGE=ghcr.io/danielzinrx/controlefinanceiro-api:develop` com `docker compose -f backend/docker-compose.yml pull api && docker compose -f backend/docker-compose.yml up -d --no-build`, validar `GET /health`, e realizar rollback trocando `API_IMAGE` para `sha-7e56ba0` (ou via `cd.yml` `workflow_dispatch`).
   - **Observabilidade:** simular queda do PostgreSQL (`docker compose stop postgres`), validar `503 Unhealthy` e inspecionar logs JSON com `CorrelationId`.
