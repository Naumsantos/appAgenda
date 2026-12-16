# Research: Interface em Português e Navegação Acessível

## Decisões

### 1. Preservar a intenção da paleta e ajustar combinações para WCAG AA

- **Decisão**: Usar `#018D3E`, `#FDF7E6` e `#E71506` como cores-base para fundo, texto e detalhes/botões. Ajustar minimamente os tons usados em pares de texto, fundo ou controles quando necessário para atingir WCAG AA.
- **Racional**: Os pares originais não satisfazem todos os contrastes da especificação. A razão calculada entre o verde e o creme é 4,02:1; entre verde e vermelho, 1,08:1; entre creme e vermelho, 4,35:1. O requisito WCAG AA pede pelo menos 4,5:1 para texto comum e 3:1 para texto grande e componentes gráficos essenciais.
- **Alternativas consideradas**: Aplicar os três valores sem ajuste foi descartado porque violaria o requisito de acessibilidade confirmado pelo usuário. Trocar a identidade da paleta foi descartado; os tons devem ser alterados apenas o necessário.
- **Fontes**: [WCAG 2.2 — 1.4.3 Contrast (Minimum)](https://www.w3.org/TR/WCAG22/#contrast-minimum); [WCAG 2.2 — 1.4.11 Non-text Contrast](https://www.w3.org/TR/WCAG22/#non-text-contrast).

### 2. Resolver o hostname da API durante as requisições do Nginx

- **Decisão**: Manter o DNS resolver do Docker (`127.0.0.11`) e um `proxy_pass` com variável para que o hostname do serviço seja resolvido em tempo de requisição, sem falhar na leitura estática da configuração ao iniciar. Preservar os caminhos `/api/...` existentes.
- **Racional**: Os logs mostram erro fatal de resolução de `api` no início do Nginx. A configuração atual em `frontend/nginx.conf` já usa `resolver 127.0.0.11 valid=10s ipv6=off` e `proxy_pass http://$api_upstream` sem URI; o alvo é validar e manter esse comportamento, além de testar que o frontend inicia sem a API resolvível naquele instante.
- **Alternativas consideradas**: Resolução estática do hostname durante o carregamento da configuração reproduz a falha observada. Reescrever ou remover o prefixo `/api` quebraria a rota já exposta pela API (`/api/contacts`).
- **Fontes**: [NGINX `proxy_pass`](https://nginx.org/en/docs/http/ngx_http_proxy_module.html#proxy_pass); [NGINX `resolver`](https://nginx.org/en/docs/http/ngx_http_core_module.html#resolver); [Docker Engine — DNS services](https://docs.docker.com/engine/network/#dns-services).

### 3. Diagnosticar a busca por reprodução, sem presumir a causa

- **Decisão**: Fazer a correção de busca começar por uma reprodução automatizável no fluxo de interface e pela inspeção da solicitação, resposta e estado exibido; alterar somente a camada em que o defeito for reproduzido.
- **Racional**: O caminho atual conecta o envio do formulário em `frontend/src/views/ContactListView.vue`, o estado em `frontend/src/stores/contactsStore.ts`, a serialização do termo em `frontend/src/services/contactsApi.ts`, a rota `api/contacts` em `backend/src/Agenda.Api/Controllers/ContactsReadController.cs` e a consulta Dapper em `backend/src/Agenda.Infrastructure/Contacts/Queries/ContactReadRepository.cs`. A consulta filtra nome e email por correspondência parcial usando `LOWER`, portanto ignora caixa mas não acentos; a especificação agora exige ignorar ambos. `backend/tests/Agenda.IntegrationTests/Contacts/ReadContactsEndpointTests.cs` já contém cobertura de busca, mas não para acentos; não há testes Vitest de frontend neste momento. O código lido não reproduz o sintoma geral informado, então a implementação ainda deve verificar o fluxo completo.
- **Alternativas consideradas**: Alterar SQL, rota ou modelo de estado antes de observar uma falha foi descartado por ser especulativo. Manter a funcionalidade sem teste de interface foi descartado porque não verifica o caminho que a pessoa usuária relata como problemático.

### 4. Substituir o favicon existente sem adicionar dependências

- **Decisão**: Substituir o desenho vetorial genérico em `frontend/public/favicon.svg` por um ícone SVG simples com a letra “A”, usando a identidade de cores acessível; manter a referência do favicon e atualizar metadados HTML para pt-BR e um título descritivo.
- **Racional**: `frontend/index.html` já referencia `/favicon.svg`; trocar o arquivo evita nova configuração ou dependência. O mesmo documento ainda declara `lang="en"` e o título genérico `frontend`, que devem ser alinhados à experiência localizada.
- **Alternativas consideradas**: Instalar gerador de ícones ou criar asset rasterizado foi descartado por não ser necessário para o requisito.
