# demo-teste-novo

Ensaio do pedido de repositório pelo Hermes. Primeiro PR: validação de ponta a ponta do `hermes novo`.

Produto `teste`, monorepo de produto criado pelo Hermes. O ciclo de entrega (CI, promoção,
rollback) é do Hermes: este repositório descreve o que entregar, o Hermes faz o resto.

## Targets

| Target (ID) | Caminho | Stack | Porta | Banco |
|---|---|---|---|---|
| `loja-api` | `apps/backend/loja-api/` | .NET 8 | 8080 | `infra/database/liquibase/loja-api/` |
| `catalogo-api` | `apps/backend/catalogo/api/` | Java 21 (Maven) | 8081 | `infra/database/liquibase/catalogo-api/` |
| `web-portal` | `apps/frontend/web-portal/` | Angular | 8080 | não |
| `pagamentos` | `apps/services/pagamentos/` | Java 21 (Maven) | 8083 | `infra/database/liquibase/pagamentos/` |

## Começar

1. Abra no **Dev Container** (VS Code: *Reopen in Container*) ou instale .NET SDK 8, JDK 21 e Maven, Node.js 22,
   Docker e [uv](https://docs.astral.sh/uv/).
2. `make help` lista os comandos. Os principais:

   | Comando | Para quê |
   |---|---|
   | `make local-up` / `make local-down` | sobe e para os targets (e o PostgreSQL) no Docker |
   | `make test` | testes dos targets afetados, com o mesmo motor do CI |
   | `make plan` | o que o CI roda neste branch e por quê |
   | `make doctor` | diagnóstico do repositório para o Hermes |

3. Crie uma branch curta, faça um commit pequeno e abra o PR. O título do PR segue Conventional
   Commits com o ID do target no escopo, por exemplo `feat(loja-api): primeira rota`.

## Como uma mudança chega a produção

```text
PR (Hermes CI verde + revisão) → merge na main → dev (automático) → homolog (PR de promoção)
  → candidata aceita → prod (PR com aprovação de outra pessoa)
```

- O check obrigatório é o **Hermes CI**. Os gates (segredos, SAST, testes, build, vulnerabilidades)
  começam no nível `bronze`, modo `warn`.
- Promoção, rollback e hotfix são PRs abertos pelo Hermes; ninguém edita os overlays à mão.
- **Banco:** antes do primeiro deploy, crie em cada namespace o Secret `<ID>-banco` (chaves `url`, `usuario`, `senha`) com o usuário de migração. Migrações seguem expandir e contrair (skill `nova-migracao`).

## Onde está cada coisa

| Caminho | O quê |
|---|---|
| `hermes.yml` | ciclo de entrega e segurança (contrato do Hermes) |
| `infra/kubernetes/kustomize/<ID>/` | base e overlays por ambiente de cada target |
| `infra/database/liquibase/<ID>/` | migrações Liquibase de cada target |
| `.github/CODEOWNERS` | quem revisa cada caminho |
| `AGENTS.md`, `CLAUDE.md`, `.claude/skills/` | regras e procedimentos para assistentes de IA |
| `docs/adr/` | decisões de arquitetura do produto |

## Documentação

- Hermes: https://ever-sandbox.github.io/hermes-docs/
- Padrão de monorepo e regras para assistentes de IA: [AGENTS.md](AGENTS.md)
