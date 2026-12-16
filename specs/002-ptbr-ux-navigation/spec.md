# Feature Specification: Interface em Português e Navegação Acessível

**Feature Branch**: `002-ptbr-ux-navigation`

**Created**: 2026-12-15

**Status**: Draft

**Input**: User description: "Altere a especificação para que as respostas ao usuário sejam em português pt-BR. No frontend, use princípios de UX/UI para ajustar as cores para uma melhor experiência do usuário. Acrescente botões de navegação entre as telas. Use #018D3E como base para o fundo, #FDF7E6 para texto e #E71506 para detalhes e botões, ajustando minimamente os tons para manter contraste acessível. Troque o favicon padrão por um SVG com a letra A. Corrija a busca dos contatos cadastrados."

## Clarifications

### Session 2026-12-16

- Q: A busca deve localizar “João” quando a pessoa digitar “Joao”, além de ignorar diferenças entre maiúsculas e minúsculas? → A: Ignorar maiúsculas/minúsculas e acentos.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Entender as mensagens da agenda (Priority: P1)

Como pessoa que usa a agenda, quero receber instruções, confirmações e mensagens de erro em português do Brasil para entender o que aconteceu e saber como prosseguir.

**Why this priority**: Mensagens claras são necessárias para que todas as pessoas consigam usar as funções existentes sem depender de conhecimento de outro idioma ou de suporte.

**Independent Test**: Percorrer cadastro, autenticação e operações de contatos, provocando estados de carregamento, sucesso, lista vazia e erro; verificar se todo texto apresentado pela aplicação está em português do Brasil.

**Acceptance Scenarios**:

1. **Given** uma pessoa está em qualquer tela da agenda, **When** a aplicação apresenta rótulos, instruções, mensagens de validação, carregamento, sucesso, lista vazia ou erro, **Then** o texto está em português do Brasil e explica a situação de forma compreensível.
2. **Given** uma operação falha por uma condição conhecida, **When** a aplicação informa a falha, **Then** a mensagem explica o que a pessoa pode fazer em seguida e não mostra detalhes técnicos internos.
3. **Given** a pessoa informa um nome ou outro conteúdo em um idioma diferente, **When** esse conteúdo é exibido na agenda, **Then** ele permanece como foi informado e não é traduzido.

---

### User Story 2 - Usar uma interface visualmente clara (Priority: P2)

Como pessoa que usa a agenda, quero distinguir conteúdo, ações e estados com cores consistentes e legíveis para encontrar informações e evitar erros.

**Why this priority**: Uma hierarquia visual clara reduz o esforço para entender cada tela e torna as ações importantes mais fáceis de reconhecer.

**Independent Test**: Avaliar as telas existentes em tamanhos de tela comuns, verificar contraste de textos e controles, e pedir a participantes que identifiquem as ações principais e mensagens de estado.

**Acceptance Scenarios**:

1. **Given** uma pessoa lê texto ou identifica um controle, **When** cores de texto, fundo ou contorno são comparadas, **Then** o contraste atende aos limites de acessibilidade definidos nesta especificação.
2. **Given** a aplicação apresenta sucesso, erro, seleção ou ação principal, **When** a pessoa identifica o estado, **Then** a hierarquia visual é consistente e o significado não depende somente da cor.
3. **Given** a pessoa usa uma tela estreita, **When** abre qualquer tela existente, **Then** o conteúdo e as ações permanecem legíveis e utilizáveis sem sobreposição ou corte.

---

### User Story 3 - Navegar entre as telas da agenda (Priority: P3)

Como pessoa que usa a agenda, quero encontrar controles de navegação claros em cada etapa para chegar à tela desejada ou voltar à agenda sem depender dos controles do navegador.

**Why this priority**: A navegação explícita torna os fluxos de cadastro e manutenção de contatos mais fáceis de descobrir e concluir.

**Independent Test**: Percorrer os fluxos de entrada e cadastro de conta e os fluxos de consulta, criação, edição e restauração de contatos usando os controles apresentados pela própria aplicação.

**Acceptance Scenarios**:

1. **Given** uma pessoa está na tela de entrada ou cadastro de conta, **When** precisa acessar a outra dessas telas, **Then** encontra um controle de navegação claramente identificado.
2. **Given** uma pessoa autenticada está na agenda, **When** deseja cadastrar um contato ou consultar contatos excluídos, **Then** pode navegar à tela correspondente por um controle visível.
3. **Given** uma pessoa está criando ou editando um contato ou consultando contatos excluídos, **When** escolhe voltar à agenda, **Then** retorna à lista de contatos sem executar uma alteração que não tenha confirmado.
4. **Given** uma pessoa conclui com sucesso o cadastro ou a edição de um contato, **When** a operação termina, **Then** a aplicação informa o resultado e oferece retorno claro à lista de contatos.
5. **Given** uma pessoa não autenticada tenta acessar uma tela protegida, **When** a aplicação restringe o acesso, **Then** apresenta uma orientação em português para entrar e mantém disponível a navegação entre entrada e cadastro.

---

### User Story 4 - Encontrar contatos cadastrados pela busca (Priority: P1)

Como pessoa que usa a agenda, quero localizar contatos cadastrados pelo nome ou email para encontrar seus dados sem percorrer manualmente toda a lista.

**Why this priority**: A busca é uma função central da agenda, e uma falha nela impede que a pessoa encontre contatos que já cadastrou.

**Independent Test**: Cadastrar contatos com nomes e emails distintos e testar buscas parciais, busca sem resultados e limpeza da busca, conferindo que a lista apresenta os registros correspondentes.

**Acceptance Scenarios**:

1. **Given** existem contatos cadastrados que correspondem a parte do nome ou email informado, **When** a pessoa pesquisa, **Then** a lista exibe os contatos correspondentes e nenhum contato sem correspondência, sem diferenciar maiúsculas/minúsculas ou acentos.
2. **Given** a pessoa está em outra página da lista, **When** realiza uma nova busca, **Then** os resultados começam pela primeira página.
3. **Given** a busca não corresponde a nenhum contato, **When** os resultados são exibidos, **Then** a aplicação apresenta um estado vazio claro em português do Brasil.
4. **Given** uma busca está ativa, **When** a pessoa limpa o termo e pesquisa novamente, **Then** a lista volta a exibir os contatos cadastrados sem filtro.
5. **Given** a busca falha, **When** a aplicação apresenta o erro, **Then** informa o problema em português do Brasil e permite tentar novamente.

### Edge Cases

- Uma mensagem de erro recebida de uma operação ou serviço contém termos em outro idioma ou detalhes técnicos; a aplicação deve apresentar uma mensagem compreensível em português do Brasil sem revelar esses detalhes.
- Não há contatos ativos ou excluídos; a tela apresenta um estado vazio em português e mantém os controles de navegação pertinentes.
- Uma mensagem de estado é indicada por uma cor que pode ser difícil de distinguir; seu texto, ícone ou outro sinal também deve comunicar o significado.
- Uma pessoa tenta usar os controles de navegação com teclado ou em uma tela estreita; os controles permanecem identificáveis, alcançáveis e utilizáveis.
- Uma pessoa sai de um formulário antes de confirmar; a navegação não grava os dados não confirmados.
- Uma sessão autenticada expira ou deixa de estar disponível enquanto a pessoa navega; a aplicação informa a necessidade de entrar novamente em português do Brasil.
- Uma busca não encontra correspondências, contém espaços no início ou no fim, ou é iniciada enquanto a pessoa está em uma página posterior da lista.
- A pessoa digita um nome sem acentos, como “Joao”, enquanto o contato cadastrado contém acentos, como “João”; a busca deve localizar o contato.
- A busca falha ao consultar os contatos; a interface não deve confundir o erro com uma lista sem resultados.
- Uma combinação das cores de base não alcança o contraste mínimo; a aplicação deve usar um ajuste tonal mínimo sem perder a identidade da paleta.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: Todo texto apresentado pela aplicação à pessoa usuária MUST estar em português do Brasil, incluindo rótulos, instruções, nomes acessíveis de controles, validações, estados de carregamento, estados vazios, confirmações e mensagens de erro.
- **FR-002**: Quando uma falha de operação não tiver uma mensagem compreensível em português do Brasil, a aplicação MUST apresentar uma mensagem clara nesse idioma, sem expor detalhes técnicos internos.
- **FR-003**: A aplicação MUST preservar sem tradução os nomes de contatos e demais conteúdos informados pela pessoa usuária.
- **FR-004**: A apresentação de datas e demais informações formatadas pela aplicação MUST seguir convenções compreensíveis para o público brasileiro.
- **FR-005**: As cores MUST formar uma hierarquia visual consistente para conteúdo, ações principais, ações secundárias e estados, mantendo legibilidade em todas as telas existentes. A paleta de base MUST usar `#018D3E` para o fundo, `#FDF7E6` para texto e `#E71506` para detalhes e botões; quando uma combinação não atingir o contraste exigido, os tons MUST ser ajustados minimamente.
- **FR-006**: O contraste MUST atender ao nível AA das diretrizes WCAG: pelo menos 4,5:1 para texto comum, 3:1 para texto grande e 3:1 para componentes e indicadores visuais essenciais.
- **FR-007**: A aplicação MUST comunicar estados e ações importantes por mais de uma indicação visual quando depender de cor puder impedir sua compreensão.
- **FR-008**: A aplicação MUST oferecer controles visíveis, com rótulos em português do Brasil e destino compreensível, para navegar entre as telas existentes de entrada e cadastro de conta, lista de contatos, criação e edição de contato e contatos excluídos.
- **FR-009**: Os controles MUST permitir retornar à lista de contatos a partir das telas de criação, edição e contatos excluídos; sair de um formulário sem confirmação MUST deixar os dados persistidos inalterados.
- **FR-010**: Após a criação ou edição confirmada de um contato, a aplicação MUST informar o resultado em português do Brasil e oferecer um caminho claro para a lista de contatos.
- **FR-011**: A navegação MUST respeitar as restrições de acesso existentes e orientar em português do Brasil a pessoa que precisa se autenticar.
- **FR-012**: Os controles de navegação MUST ter foco e identificação acessíveis e continuar utilizáveis em telas estreitas.
- **FR-013**: O ícone da aplicação exibido na aba do navegador MUST ser uma letra “A” identificável, em formato vetorial e com cores coerentes com a paleta definida.
- **FR-014**: A busca MUST localizar contatos cadastrados por correspondências parciais no nome ou email sem diferenciar maiúsculas/minúsculas ou acentos, apresentar somente resultados correspondentes, reiniciar a paginação ao pesquisar, restaurar a lista completa ao limpar o termo e distinguir erro de busca de ausência de resultados.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: 100% dos textos escritos ou apresentados pela aplicação em fluxos testados estão em português do Brasil; conteúdos informados pela pessoa usuária permanecem inalterados.
- **SC-002**: 100% dos textos, componentes e indicadores visuais essenciais avaliados atendem às proporções de contraste definidas nos requisitos.
- **SC-003**: Em testes com dez participantes representativos, pelo menos nove conseguem chegar à tela solicitada em até 60 segundos usando os controles de navegação da aplicação, sem ajuda externa.
- **SC-004**: Em testes com dez participantes representativos, pelo menos nove conseguem identificar a ação principal e interpretar corretamente as mensagens de sucesso e erro nas telas avaliadas.
- **SC-005**: Em todas as telas avaliadas em larguras estreitas e amplas, não há controle de navegação essencial cortado, encoberto ou impossível de alcançar.
- **SC-006**: 100% dos testes de busca por nome e email retornam todos e somente os contatos correspondentes, inclusive quando a caixa ou os acentos do termo diferem; limpar a busca restaura a lista e uma falha é apresentada como erro, não como resultado vazio.
- **SC-007**: Em todos os navegadores avaliados, a aba da aplicação exibe o ícone vetorial com a letra “A” e as cores acessíveis da identidade visual.

## Assumptions

- O escopo cobre as telas existentes de entrada, cadastro de conta, consulta de contatos, criação, edição e contatos excluídos; não adiciona novas áreas funcionais.
- Português do Brasil é o idioma padrão da experiência; não foi solicitada uma opção para alternar idiomas.
- A tradução cobre os textos apresentados à pessoa usuária, inclusive mensagens de falha exibidas pela interface; não altera logs internos, contratos técnicos ou conteúdo digitado pela pessoa usuária.
- A paleta fornecida define as cores de base; ajustes tonais mínimos são permitidos quando necessários para cumprir o contraste WCAG AA sem perder a identidade verde, creme e vermelha.
- Os controles de navegação devem complementar a navegação normal do navegador e respeitar a autenticação e as permissões já existentes.
- A busca deve manter a semântica já prevista para localizar contatos por nome ou email; a correção deve partir da reprodução do problema no fluxo atual, sem presumir antecipadamente uma causa específica.
