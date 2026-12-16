# Tasks: Interface em Português e Navegação Acessível

**Input**: Design documents from `specs/002-ptbr-ux-navigation/`

**Prerequisites**: `plan.md`, `spec.md`, `research.md`, `data-model.md`, `contracts/ui.md`, `quickstart.md`

**Tests**: Incluídos por exigência da Constituição do projeto, do plano e dos critérios de aceitação da feature. Testes novos devem falhar antes da implementação correspondente.

**Organization**: Tarefas agrupadas por história de usuário; as histórias US1 e US4 são P1 e podem avançar em paralelo após a validação inicial.

## Phase 1: Setup

**Purpose**: Confirmar os comandos e ambientes de teste existentes antes de alterar o código.

- [X] T001 Executar a linha de base do build frontend e do teste de integração de contatos usando os comandos de `specs/002-ptbr-ux-navigation/quickstart.md` e `backend/tests/Agenda.IntegrationTests/Agenda.IntegrationTests.csproj`; não executar Vitest antes da criação dos testes, pois ainda não há arquivos de teste frontend. O build passou; a linha de base revelou configuração incorreta do ambiente de testes e falha de materialização Dapper, corrigidas durante a implementação.

## Phase 2: Foundational

**Purpose**: Pré-requisitos compartilhados por todas as histórias.

Nenhuma alteração fundacional é necessária: autenticação, roteamento, API, banco e Compose já existem. Todas as histórias podem começar após T001.

---

## Phase 3: User Story 1 - Entender as mensagens da agenda (Priority: P1) 🎯 MVP

**Goal**: Garantir que todo texto e mensagem controlados pela aplicação sejam apresentados em pt-BR, sem traduzir conteúdo digitado pela pessoa.

**Independent Test**: Percorrer entrada, cadastro, formulários e telas da agenda; provocar erro de API e conferir mensagens, rótulos, estados e título em pt-BR.

### Tests for User Story 1

- [X] T002 [P] [US1] Criar testes de `ProblemDetails` e de mensagens de fallback em `frontend/src/services/httpClient.spec.ts`, verificando que textos em inglês não chegam sem tratamento à interface e que detalhes internos não são expostos.

### Implementation for User Story 1

- [X] T003 [US1] Traduzir mensagens de falha e fallback para pt-BR em `frontend/src/services/httpClient.ts`, preservando informações de validação úteis e cobrindo T002.
- [X] T004 [P] [US1] Definir `lang="pt-BR"` e o título “Agenda de Contatos” em `frontend/index.html`.
- [X] T005 [US1] Auditar e adequar textos, mensagens e nomes acessíveis em `frontend/src/components/AuthForm.vue`, `frontend/src/components/ContactForm.vue`, `frontend/src/components/ContactDeleteAction.vue`, `frontend/src/views/LoginView.vue`, `frontend/src/views/RegisterView.vue`, `frontend/src/views/NewContactView.vue`, `frontend/src/views/EditContactView.vue`, `frontend/src/views/ContactListView.vue` e `frontend/src/views/DeletedContactsView.vue`; manter inalterado o conteúdo informado pela pessoa usuária.
- [X] T006 [US1] Executar os testes Vitest e o build do frontend definidos em `frontend/package.json`; revisar todos os estados visíveis das telas listadas em T005 contra FR-001 e FR-002 de `specs/002-ptbr-ux-navigation/spec.md`.

**Checkpoint**: A pessoa consegue usar os fluxos existentes e compreender todas as mensagens apresentadas em pt-BR.

---

## Phase 4: User Story 4 - Encontrar contatos cadastrados pela busca (Priority: P1)

**Goal**: Restaurar uma busca previsível por correspondência parcial em nome ou email, sem diferenciar caixa ou acentos.

**Independent Test**: Cadastrar “João” e buscar “joao”; buscar também por trecho do email, por termo sem resultado e por termo vazio, verificando paginação, estados e isolamento por conta.

### Tests for User Story 4

- [X] T007 [P] [US4] Acrescentar testes de integração em `backend/tests/Agenda.IntegrationTests/Contacts/ReadContactsEndpointTests.cs` para busca parcial sem diferenciar caixa e acentos (incluindo “Joao” para “João”), mantendo a cobertura de isolamento por usuário e paginação.
- [X] T008 [P] [US4] Criar testes Vitest em `frontend/src/stores/contactsStore.spec.ts` e `frontend/src/views/ContactListView.spec.ts` para envio do termo, retorno à primeira página, limpeza da busca e distinção entre lista vazia e erro.

### Implementation for User Story 4

- [X] T009 [US4] Implementar correspondência parcial sem diferenciar caixa ou acentos na consulta de contatos em `backend/src/Agenda.Infrastructure/Contacts/Queries/ContactReadRepository.cs`, preservando usuário autenticado, contatos ativos, ordenação e paginação; adicionar somente a configuração de persistência necessária em `backend/src/Agenda.Infrastructure/Persistence/` se a solução escolhida exigir.
- [X] T010 [US4] Corrigir qualquer falha reproduzida no fluxo de busca entre `frontend/src/views/ContactListView.vue`, `frontend/src/stores/contactsStore.ts` e `frontend/src/services/contactsApi.ts`; manter busca vazia sem filtro, reinício da página e erro separado de ausência de resultados conforme T008.

**Checkpoint**: As buscas parciais por nome/email, inclusive sem acento, retornam somente contatos correspondentes e permitem restaurar a lista completa.

---

## Phase 5: User Story 2 - Usar uma interface visualmente clara (Priority: P2)

**Goal**: Aplicar a paleta solicitada com hierarquia visual legível, contraste WCAG AA, estados que não dependem apenas de cor e favicon com a letra “A”.

**Independent Test**: Conferir todas as combinações de texto, fundo e controle nas telas existentes; verificar razões de contraste, estados, viewport estreita e favicon.

### Implementation for User Story 2

- [X] T011 [P] [US2] Substituir o conteúdo vetorial genérico em `frontend/public/favicon.svg` por um ícone identificável com a letra “A”, usando a identidade verde, creme e vermelha definida em `specs/002-ptbr-ux-navigation/spec.md`.
- [X] T012 [US2] Atualizar a hierarquia, fundos, textos, botões, estados e layout responsivo em `frontend/src/style.css` e a configuração visual compartilhada em `frontend/src/main.ts`; usar `#018D3E`, `#FDF7E6` e `#E71506` como cores-base, ajustar minimamente as combinações necessárias e verificar 4,5:1 para texto comum e 3:1 para texto grande e componentes/indicadores essenciais.

**Checkpoint**: Todas as telas permanecem legíveis e utilizáveis em larguras estreitas e amplas, e o ícone da aplicação é reconhecível.

---

## Phase 6: User Story 3 - Navegar entre as telas da agenda (Priority: P3)

**Goal**: Fornecer controles visíveis entre autenticação, lista, formulários e contatos excluídos sem gravar alterações não confirmadas.

**Independent Test**: Completar os fluxos de entrada/cadastro e de contatos usando os controles dentro da aplicação, inclusive retorno de formulários e navegação por teclado.

### Tests for User Story 3

- [X] T013 [P] [US3] Criar testes Vitest em `frontend/src/views/Navigation.spec.ts` verificando destinos, rótulos em pt-BR e disponibilidade dos controles de navegação exigidos em `specs/002-ptbr-ux-navigation/contracts/ui.md`.

### Implementation for User Story 3

- [X] T014 [P] [US3] Adicionar controles “Voltar para agenda” ou “Cancelar” sem submissão em `frontend/src/views/NewContactView.vue`, `frontend/src/views/EditContactView.vue` e `frontend/src/views/DeletedContactsView.vue`; manter as alterações não confirmadas fora da agenda.
- [X] T015 [US3] Apresentar os links existentes entre entrada/cadastro e lista/criação/contatos excluídos como controles de navegação visíveis e acessíveis em `frontend/src/components/AuthForm.vue` e `frontend/src/views/ContactListView.vue`, preservando seus destinos e restrições de autenticação.
- [X] T016 [US3] Estilizar os controles de navegação em `frontend/src/style.css` para foco visível, ordem de teclado utilizável e adaptação a telas estreitas; usar os tokens e contrastes definidos em T012.

**Checkpoint**: Todos os destinos previstos podem ser alcançados e o retorno de formulários não salva dados não confirmados.

---

## Phase 7: Polish & Cross-Cutting Concerns

**Purpose**: Validar inicialização, integração e critérios transversais da feature.

- [X] T017 Preservar e validar a resolução DNS dinâmica e os caminhos `/api/...` em `frontend/nginx.conf`; executar o teste isolado de inicialização sem API descrito em `specs/002-ptbr-ux-navigation/quickstart.md` e corrigir a configuração somente se o Nginx falhar ao iniciar ou encaminhar a rota. `nginx -t` passou e o container sem API serviu a página com HTTP 200 sem erro de upstream.
- [X] T018 Executar a validação completa de `specs/002-ptbr-ux-navigation/quickstart.md`: Vitest, build frontend, testes de integração de busca, `docker compose config`, `nginx -t`, navegação, pt-BR, contraste, favicon e busca de “Joao” por “João”; corrigir qualquer regressão nos arquivos cobertos por T003–T017. Vitest (31 testes), build e os seis testes de leitura/ busca passaram; contraste medido acima de AA. A execução ampliada de testes de contatos também revelou três falhas em cenários preexistentes de restauração por conflito 409, fora do fluxo desta feature.

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: T001 estabelece a linha de base e deve terminar antes das alterações.
- **Foundational (Phase 2)**: Nenhuma tarefa bloqueadora; a infraestrutura existente já atende às histórias.
- **User Stories (Phase 3–6)**: Dependem de T001. US1 e US4 são P1 e podem ser implementadas em paralelo após a linha de base; US2 também é independente delas.
- **Polish (Phase 7)**: T017 pode validar Nginx independentemente; T018 depende das histórias desejadas concluídas.

### User Story Dependencies

- **US1 (P1)**: Independente após T001; T003 depende do teste T002; T004 e T005 podem avançar em paralelo; T006 depende de T003–T005.
- **US4 (P1)**: Independente de US1; T009 depende de T007, T010 depende de T008. Os testes de frontend e API podem ser escritos em paralelo.
- **US2 (P2)**: Independente de US1 e US4; T011 e T012 podem ser feitos em paralelo.
- **US3 (P3)**: Depende de T012 para aplicar os tokens visuais; T014 e T015 podem ser feitos em paralelo após T013; T016 depende de T012, T014 e T015.

### Parallel Opportunities

- **US1**: T002, T004 e T005 podem avançar em arquivos separados; T003 começa após T002 e T006 após T003–T005.
- **US4**: T007 e T008 podem avançar em paralelo; depois, T009 (API) e T010 (frontend) podem avançar em paralelo.
- **US2**: T011 (favicon) e T012 (tema/layout) são independentes.
- **US3**: T013 (testes) precede T014/T015; após os testes, formulários/recuperação e navegação principal podem avançar em paralelo.
- **Entre histórias**: US1, US4 e US2 podem ser desenvolvidas por pessoas diferentes após T001; US3 aguarda o tema de T012.

### Parallel Example: User Story 4

```text
Em paralelo:
T007 — adicionar regressões de busca no endpoint em backend/tests/Agenda.IntegrationTests/Contacts/ReadContactsEndpointTests.cs
T008 — adicionar regressões do fluxo da tela/estado em frontend/src/views/ContactListView.spec.ts e frontend/src/stores/contactsStore.spec.ts

Depois que ambos falharem pelos motivos esperados:
T009 — corrigir correspondência por acentos na consulta backend
T010 — corrigir somente a falha comprovada no fluxo frontend
```

### MVP First

O MVP deve incluir **US1 + US4**: a agenda apresenta mensagens compreensíveis em pt-BR e a busca, função principal reportada como problemática, localiza os contatos corretamente. US2 e US3 podem ser entregues em incrementos seguintes sem alterar os contratos existentes.

### Incremental Delivery

1. Concluir T001 e estabelecer linha de base.
2. Entregar US1 e US4 em paralelo, validando cada uma independentemente.
3. Entregar US2 e medir as combinações da paleta.
4. Entregar US3 após os tokens visuais estarem disponíveis.
5. Executar T017 e T018 antes da entrega final.
