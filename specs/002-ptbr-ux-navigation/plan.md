# Implementation Plan: Interface em Português e Navegação Acessível

**Branch**: `docs/agenda-constitution-v1` | **Feature**: `002-ptbr-ux-navigation` | **Date**: 2026-12-16 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `specs/002-ptbr-ux-navigation/spec.md`

## Summary

Atualizar a experiência existente da agenda para português do Brasil, melhorar hierarquia visual e navegação entre telas e substituir o favicon genérico por um ícone vetorial com a letra “A”. A paleta de base será `#018D3E` (fundo), `#FDF7E6` (texto) e `#E71506` (detalhes e botões); o usuário autorizou ajustes tonais mínimos para cumprir WCAG AA. A busca de contatos deve localizar correspondências parciais em nome e email ignorando caixa e acentos; reproduzir a falha no fluxo atual, corrigir pela causa comprovada e cobrir com testes de regressão. Preservar e validar a resolução DNS dinâmica já adicionada ao Nginx, que evita a falha de inicialização quando o hostname `api` ainda não pode ser resolvido.

## Technical Context

**Language/Version**: TypeScript 6.0 e Vue 3.5 no frontend; C# com .NET 10 na API.

**Primary Dependencies**: Vue Router 5, PrimeVue 4, Pinia 4, Vite 8, ASP.NET Core, MediatR e Dapper. Não há dependência nova prevista.

**Storage**: PostgreSQL 16; não há alteração de esquema ou persistência planejada.

**Testing**: Vitest 5 com ambiente jsdom (configurado, sem testes de frontend existentes); xUnit nos projetos de testes .NET; testes de integração existentes para leitura de contatos; validações de build e Nginx em Docker.

**Target Platform**: Aplicação web servida em container Nginx e API ASP.NET Core em container Docker Compose; navegadores desktop e telas estreitas.

**Project Type**: Aplicação web full-stack com frontend Vue e API .NET.

**Performance Goals**: Sem nova meta de desempenho; preservar paginação existente de até 10 contatos por página e manter a busca responsiva no fluxo normal da agenda.

**Constraints**: Todas as mensagens da interface em pt-BR; respeitar autenticação e rotas existentes; não criar entidades nem endpoints; usar os três hex informados como base e ajustar minimamente as combinações que falharem nos contrastes WCAG AA; não presumir a causa da falha de busca antes de reproduzi-la; manter o caminho `/api/...` ao encaminhar requisições pelo Nginx.

**Scale/Scope**: Telas existentes de entrada, cadastro de conta, lista, criação, edição e contatos excluídos; sem novos fluxos de domínio.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- **I. Clean Architecture e Dependências — PASS**: A correção de leitura permanece no handler/repositório de consulta apropriado; não adicionar regra de domínio a controllers ou à infraestrutura.
- **II. Padrões e CQRS — PASS**: A busca continua sendo leitura paginada via Dapper; nenhuma alteração no fluxo de escrita via EF Core.
- **III. Qualidade e Testes — PASS**: Acrescentar testes Vitest focados na interface e no envio da busca, incluindo diferenças de caixa e acentos; ampliar testes de integração da leitura se a reprodução indicar comportamento de API. Executar os testes de frontend e o seletor de integração pertinente.
- **IV. Validação e Contratos de Erro — PASS**: Apresentar falhas de forma compreensível em pt-BR sem expor detalhes internos; preservar ProblemDetails e os status HTTP existentes.
- **V. Operabilidade — PASS**: Preservar o health check e a topologia Compose; validar inicialização do Nginx com DNS dinâmico e o encaminhamento para a API.
- **VI. Frontend Orientado a Componentes — PASS**: Reutilizar Vue, PrimeVue e componentes existentes; manter navegação e mensagens no frontend sem duplicar regras determinantes do domínio.
- **VII. Simplicidade e Escopo — PASS**: Não adicionar framework, dependência, endpoint, entidade ou funcionalidade fora do escopo de idioma, UX, navegação, busca e inicialização do frontend.
- **VIII. Documentação e Histórico — PASS**: Esta especificação, plano, contrato de interface e guia de validação documentam as decisões necessárias para implementação.

**Gate result**: PASS. A escolha de ajustar minimamente os tons da paleta para preservar o requisito WCAG AA foi confirmada pelo usuário. Não há esclarecimentos bloqueadores.

## Phase 0: Research

Decisões e evidências estão em [research.md](./research.md). A consulta atual ignora diferenças de caixa, mas não de acentos; a busca deve ignorar ambas. Como a causa do sintoma geral ainda não foi reproduzida no fluxo da interface, a implementação deve verificar a solicitação, resposta e estado exibido e corrigir a causa comprovada, não alterar rotas por suposição.

## Phase 1: Design & Contracts

- [Data model](./data-model.md): confirma que não há alteração de entidades ou persistência; documenta somente o estado transitório da busca.
- [UI contract](./contracts/ui.md): registra idioma, rotas, navegação, busca, paleta acessível, ícone e comportamento do proxy.
- [Quickstart](./quickstart.md): lista comandos e verificações reproduzíveis para busca, acessibilidade, navegação, favicon e inicialização do Nginx.

## Project Structure

### Documentation (this feature)

```text
specs/002-ptbr-ux-navigation/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── ui.md
└── tasks.md                 # Gerado por /speckit-tasks; não faz parte deste plano
```

### Source Code (repository root)

```text
backend/
├── src/
│   ├── Agenda.Api/Controllers/ContactsReadController.cs
│   ├── Agenda.Application/Contacts/Queries/
│   └── Agenda.Infrastructure/Contacts/Queries/ContactReadRepository.cs
└── tests/
    ├── Agenda.UnitTests/
    └── Agenda.IntegrationTests/Contacts/ReadContactsEndpointTests.cs

frontend/
├── index.html
├── nginx.conf
├── public/favicon.svg
└── src/
    ├── components/
    ├── router/
    ├── services/
    ├── stores/
    ├── views/
    └── style.css
```

**Structure Decision**: Manter a separação `frontend/` + `backend/` existente. A maior parte do trabalho fica nas telas, estilos, roteamento e serviços de leitura do frontend; o backend só muda se a reprodução da busca demonstrar que a causa está no contrato ou consulta existente. Testes novos seguem Vitest no frontend e os projetos de teste .NET já existentes.

## Complexity Tracking

Não há violações da Constituição nem complexidade adicional a justificar.
