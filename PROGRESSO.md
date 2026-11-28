# PROGRESSO — ControleFinanceiro

- [x] Fase 1: Solution Clean Architecture, entidades, EF Core e Docker PostgreSQL.
- [x] Fase 2: Autenticação JWT, BCrypt e proteção antiabuso/rate limiting.
- [x] Fase 3: Regras de negócio e CRUDs (/gastos, /ganhos, /categorias, /limite, /resumo).
- [x] Fase 4: Middleware RFC 7807 (ProblemDetails), Swagger com Bearer e CORS.
- [x] Fase 5: 27 testes xUnit iniciais (regras, domain, integração WebAppFactory) e CI inicial.
- [x] Fase 6: Frontend migrado (api.js, remoção do Supabase, CRUD ganho/gasto).
- [x] Fase 7 (Integração DevOps): Health checks (`/health`, `/health/live`), observabilidade (`X-Correlation-Id`, JSON logs), segurança HTTP, 33 testes xUnit, `Dockerfile` multi-stage non-root, `docker-compose.yml` completo, CI/CD + DevSecOps (Trivy, GHCR, Smoke Deploy, CD/Rollback) e documentação.
