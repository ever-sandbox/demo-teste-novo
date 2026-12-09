# 0001 — Registrar as decisões de arquitetura

**Status.** Aceito.

**Contexto.** O repositório `demo-teste-novo` nasceu pelo Hermes, no padrão de monorepo de produto. Decisões que
mudam a estrutura, os contratos ou a operação do produto precisam de um registro curto, que
explique o porquê para quem chegar depois (pessoa ou assistente de IA).

**Decisão.** Cada decisão relevante vira um arquivo `docs/adr/NNNN-titulo-curto.md`, num PR próprio,
com **Status** (proposto, aceito, substituído), **Contexto**, **Decisão** e **Consequências**. Um
ADR aceito não é reescrito: a mudança de rumo é um ADR novo que substitui o antigo.

**Consequências.**

- O lead (`@ever-sandbox/squad-loja-lead`) revisa os ADRs (CODEOWNERS em `/docs/adr/`).
- `AGENTS.md` aponta para esta pasta: assistentes de IA leem os ADRs antes de propor mudanças de
  estrutura.
