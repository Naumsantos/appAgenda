<!--
SYNC IMPACT REPORT
Version change: 0.0.0 -> 1.0.0
Modified principles: none (initial constitution; all scaffold placeholders replaced)
Added sections:
- I. Clean Architecture e Dependencias
- II. Padroes de Projeto e CQRS
- III. Qualidade e Testes
- IV. Validacao e Contratos de Erro
- V. Operabilidade
- VI. Frontend Orientado a Componentes
- VII. Simplicidade e Escopo
- VIII. Documentacao e Historico
- Restricoes Tecnicas
- Fluxo de Desenvolvimento
Removed sections: none
Follow-up TODOs: none
-->
# Agenda de Contatos Constitution

## Core Principles

### I. Clean Architecture e Dependencias

O backend MUST ser organizado nas camadas Domain, Application, Infrastructure e Api.
As dependencias MUST apontar para dentro: Domain nao depende de nenhuma outra camada;
Application depende apenas de Domain; Infrastructure implementa interfaces e integra tecnologias;
Api compoe a aplicacao e expõe os casos de uso. Nenhuma regra de negocio MUST ser implementada
em controllers ou na camada Infrastructure. Entidades, casos de uso e contratos pertencem as
camadas adequadas a sua responsabilidade.

### II. Padroes de Projeto e CQRS

O projeto MUST usar repositorios, services ou handlers, interfaces e injecao de dependencia.
A escrita MUST ser realizada por Entity Framework Core, utilizando transacoes e unidades de
persistencia quando necessarias. A leitura MUST ser realizada por Dapper. Os modelos de leitura
podem ser desacoplados dos modelos de escrita; abstracoes MUST impedir vazamento de EF Core,
Dapper ou outras tecnologias para Domain e Application.

### III. Qualidade e Testes

Toda regra de negocio e todo validator MUST ter testes unitarios. Os endpoints principais
MUST ter testes de integracao contra banco real executado por Testcontainers. O backend MUST
buscar cobertura realista de pelo menos 70%. O frontend MUST ter testes dos componentes
principais. Testes MUST verificar comportamento observavel e nao detalhes de implementacao;
uma mudanca que quebra contrato ou regra existente MUST incluir ou atualizar testes.

### IV. Validacao e Contratos de Erro

Toda entrada externa MUST ser validada com FluentValidation antes de executar um caso de uso.
Validacoes de formato e obrigatoriedade pertencem a validacao de entrada; invariantes do dominio
pertencem ao Domain. Erros de validacao e falhas da aplicacao MUST ser devolvidos no padrao
ProblemDetails, conforme RFC 7807. Respostas de erro MUST ter status HTTP apropriado, sem
expor stack traces, detalhes internos, strings de banco ou informacoes sensiveis.

### V. Operabilidade

A aplicacao MUST emitir logs estruturados com contexto suficiente para diagnostico, sem registrar
dados sensiveis. A API MUST disponibilizar endpoint de health check e Swagger documentado.
Configuracoes dependentes de ambiente MUST ser externalizadas. O projeto completo MUST subir
com `docker compose up`, incluindo backend, frontend e suas dependencias necessarias.

### VI. Frontend Orientado a Componentes

O frontend MUST ser implementado em Vue 3 com componentes pequenos e reutilizaveis. PrimeVue
MUST ser usado para construir a interface de maneira consistente. Regras de negocio e validacoes
de dominio MUST viver no backend; o frontend pode manter somente validacao ergonomica, estado
de apresentacao e integracao com a API, sem duplicar regras determinantes da aplicacao.

### VII. Simplicidade e Escopo

Escopo pequeno e bem executado MUST prevalecer sobre quantidade de funcionalidades. Nenhuma
funcionalidade MUST ser adicionada sem requisito explicito ou justificativa tecnica documentada.
Solucoes MUST ser diretas e proporcionais ao problema, evitando abstracoes, frameworks ou
integracoes sem necessidade comprovada.

### VIII. Documentacao e Historico

O README MUST explicar a visao geral, as decisoes tecnicas, os trade-offs e os procedimentos
para executar o projeto localmente e por Docker. Alteracoes MUST ser registradas em commits
pequenos e semanticos, usando os prefixos `feat:`, `fix:`, `test:` e `chore:`. Decisoes
arquiteturais relevantes MUST ser atualizadas na documentacao ou em registro de decisao adequado.

## Restricoes Tecnicas

- O backend MUST usar .NET 8 ou superior.
- O backend MUST usar Entity Framework Core para persistencia e escrita.
- A API MUST fornecer documentacao via Swagger/OpenAPI.
- A leitura dos endpoints MUST observar a separacao CQRS definida nesta constituicao.
- O frontend MUST usar Vue.js com PrimeVue.
- A entrega MUST ser executavel por `docker compose up`.

## Fluxo de Desenvolvimento

Toda implementacao MUST respeitar estas regras:

- Requisitos e restricoes MUST ser derivados do escopo aprovado antes da implementacao.
- Mudancas arquiteturais MUST justificar impacto nas camadas, contratos e testes.
- Endpoints, regras de negocio, validadores e componentes principais MUST ser cobertos pelos
  testes aplicaveis antes da entrega.
- Pull requests e revisoes MUST verificar conformidade com os principios desta constituicao.
- Aumentar complexidade sem justificativa documentada MUST ser evitado.

## Governance

Esta constituicao substitui praticas conflitantes no projeto "Agenda de Contatos".
As emendas MUST ser documentadas, aprovadas pelo responsavel tecnico e incluir data efetiva,
plano de migracao quando aplicavel e atualizacao das regras afetadas. A governanca segue
versionamento semantico:

- MAJOR para remocao ou redefinicao incompativel de principios.
- MINOR para adicao de principio ou ampliacao material de obrigacoes.
- PATCH para esclarecimentos, correcoes ou refinamentos sem mudanca semantica.

Versoes antigas permanecem disponiveis no historico do repositorio. Revisoes periodicas MUST
verificar alinhamento entre arquitetura, codigo, testes, operacao e documentacao. Qualquer
desvio somente MUST ser aceito por emenda formal ou justificativa registrada e aprovada.

**Version**: 1.0.0 | **Ratified**: 2026-12-14 | **Last Amended**: 2026-12-14
