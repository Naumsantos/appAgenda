# Feature Specification: Agenda de Contatos

**Feature Branch**: `001-contact-management`

**Created**: 2026-12-14

**Status**: Draft

**Input**: User description: "Uma agenda de contatos onde uma pessoa autenticada cadastra, consulta, edita e remove seus contatos (nome, email e telefone)."

## Clarifications

### Session 2026-12-14

- Q: Como os usuários devem obter acesso autenticado à agenda? → A: A aplicação gerencia contas por email e senha, incluindo cadastro e entrada.
- Q: Quando você diz que uma pessoa pode ter dois emails ou telefones, quer vários valores no mesmo contato ou contatos separados que podem repetir esses dados? → A: Um contato pode ter vários emails e telefones; nome é único. Restaurar com mesmo nome combina os dados e descarta apenas valores já presentes.
- Q: Se a restauração remover valores que já pertencem a outros contatos e não sobrar ao menos um email ou telefone, o contato pode ser restaurado incompleto? → A: Exigir ao menos um dos dois, email ou telefone, mas permitir que o outro fique vazio.
- Q: Como deve ser verificada a unicidade do nome de um contato após remover espaços nas pontas? → A: Comparar sem diferenciar maiúsculas/minúsculas, mas diferenciar acentos.
- Q: Se um contato excluído tiver o mesmo nome de um contato ativo, a restauração deve concluir a mesclagem mesmo quando todos os emails e telefones da origem já estiverem em uso? → A: Sim. Mesclar no contato ativo e marcar a origem como mesclada/inativa, mesmo que nenhum valor novo seja transferido; a regra de manter ao menos um email ou telefone aplica-se à restauração sem contato ativo de mesmo nome.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Criar conta e autenticar (Priority: P1)

Como usuario, quero criar uma conta e entrar com email e senha para que somente eu acesse
minha propria agenda.

**Why this priority**: Sem isolamento por usuario, os dados pessoais podem ser expostos ou alterados
por outra pessoa. Esta historia e o requisito base de seguranca da funcionalidade.

**Independent Test**: Pode ser testada criando contas, entrando com credenciais validas e
verificando que cada usuario enxerga somente os contatos da propria agenda.

**Acceptance Scenarios**:

1. **Given** dados validos para uma nova conta, **When** a pessoa se cadastra e entra,
   **Then** pode acessar sua agenda.
2. **Given** uma conta existente, **When** a pessoa fornece email e senha corretos,
   **Then** o sistema autentica e permite acesso somente a agenda daquela conta.
3. **Given** credenciais incorretas ou uma pessoa nao autenticada,
   **When** tenta acessar a agenda, **Then** o acesso e recusado.

---

### User Story 2 - Cadastrar contatos validos (Priority: P1)

Como usuario, quero cadastrar um contato com nome, um ou mais emails e um ou mais telefones
para manter a agenda atualizada.

**Why this priority**: O cadastro e a operacao principal que cria a lista de contatos.

**Independent Test**: Pode ser testada criando um contato valido com varios emails e telefones
e confirmando que seus dados aparecem normalizados na agenda.

**Acceptance Scenarios**:

1. **Given** dados validos, **When** o usuario salva o contato, **Then** o contato e criado e aparece na agenda.
2. **Given** um email ja existente na agenda do usuario, **When** tenta cadastrar outro contato,
   **Then** nada e gravado e o usuario recebe erro claro indicando conflito no email.
3. **Given** um telefone ja existente na agenda do usuario, **When** tenta cadastrar outro contato,
   **Then** nada e gravado e o usuario recebe erro claro indicando conflito no telefone.
4. **Given** um contato ativo com determinado nome, **When** o usuario tenta criar outro contato com o mesmo nome ignorando maiusculas/minusculas,
   **Then** o cadastro e recusado e o usuario e informado sobre o conflito de nome.
5. **Given** um contato ativo chamado "Joao", **When** o usuario cria um contato chamado "João",
   **Then** o cadastro e aceito porque os acentos diferenciam os nomes.

---

### User Story 3 - Consultar, pesquisar e paginar contatos (Priority: P1)

Como usuario, quero consultar minha agenda ordenada e paginada, pesquisando por nome ou email,
para encontrar contatos rapidamente.

**Why this priority**: A consulta paginada e pesquisavel torna a agenda util em listas maiores.

**Independent Test**: Pode ser testada com uma agenda com mais de dez contatos, verificando a pagina
inicial, a navegacao e a busca por nome ou email.

**Acceptance Scenarios**:

1. **Given** uma lista com mais de 10 contatos, **When** o usuario abre a tela,
   **Then** sao exibidos no maximo 10 contatos na primeira pagina.
2. **Given** uma lista com varias paginas, **When** o usuario navega entre as paginas,
   **Then** recebe a pagina solicitada sem repetir ou omitir contatos ativos.
3. **Given** contatos cujo nome ou email corresponde ao texto pesquisado,
   **When** o usuario realiza a busca, **Then** apenas contatos correspondentes sao exibidos.
4. **Given** uma lista de contatos, **When** o usuario solicita uma ordenacao,
   **Then** os contatos sao apresentados na ordem selecionada de forma consistente.

---

### User Story 4 - Editar dados de contatos (Priority: P2)

Como usuario, quero editar os dados de um contato para corrigir ou atualizar suas informacoes.

**Why this priority**: Permite manter a agenda confiavel apos o cadastro inicial.

**Independent Test**: Pode ser testada editando nome, email ou telefone de um contato ativo e
verificando a persistencia e a atualizacao da data de alteracao.

**Acceptance Scenarios**:

1. **Given** um contato ativo, **When** o usuario altera dados validos e salva,
   **Then** os novos dados substituem os anteriores e a data de atualizacao e registrada.
2. **Given** um contato ativo, **When** o usuario tenta repetir email ou telefone de outro contato ativo,
   **Then** o sistema rejeita a alteracao e informa o campo conflitante.
3. **Given** um contato ativo, **When** o usuario adiciona um email ou telefone ainda nao associado a outro contato por meio da edicao,
   **Then** o valor e associado ao mesmo contato sem criar um segundo contato.

---

### User Story 5 - Excluir e restaurar contatos (Priority: P2)

Como usuario, quero excluir um contato logicamente e restaura-lo caso a exclusao tenha sido engano.

**Why this priority**: Diminui perdas acidentais e permite recuperacao sem desfazer dados permanentemente.

**Independent Test**: Pode ser testada excluindo um contato, confirmando que ele sai da lista ativa
e restaurando-o para confirmar seu retorno.

**Acceptance Scenarios**:

1. **Given** um contato ativo, **When** o usuario solicita a exclusao,
   **Then** o contato deixa de aparecer na lista ativa e permanece recuperavel.
2. **Given** um contato excluido, **When** o usuario o restaura,
   **Then** o contato volta a aparecer na lista ativa.
3. **Given** um contato excluido, **When** outro contato ativo usa o mesmo email ou telefone,
   **Then** o sistema permite o cadastro ou reativacao sem considerar o excluido como duplicado.
4. **Given** um contato excluido e outro contato ativo com o mesmo nome,
   **When** o usuario restaura o contato excluido,
   **Then** os dados sao combinados no contato ativo e emails ou telefones repetidos nao sao duplicados.
5. **Given** um contato excluido sem contato ativo de mesmo nome e cujos emails e telefones conflitam com valores de outros contatos ativos,
   **When** a restauracao nao deixa nenhum email nem telefone disponivel,
   **Then** a restauracao e recusada e o contato permanece excluido.
6. **Given** um contato excluido e outro contato ativo com o mesmo nome, enquanto todos os valores da origem já estão associados a contatos ativos,
   **When** o usuário restaura o contato excluído,
   **Then** a mesclagem é concluída, o contato ativo permanece inalterado e a origem fica marcada como mesclada/inativa.

---

### Edge Cases

- Nome com menos de 3 ou mais de 100 caracteres deve ser rejeitado.
- Nome com espacos nas pontas deve ser armazenado sem esses espacos.
- Email sem formato valido deve ser rejeitado.
- Emails em qualquer caixa devem ser tratados como o mesmo valor e armazenados em minusculas.
- Telefone com letras ou caracteres diferentes de parenteses, traco e espacos deve ser rejeitado,
  mesmo quando a quantidade de digitos restante for valida.
- Telefone com 9 digitos deve gerar uma mensagem indicando a ausencia do DDD.
- Exclusoes devem manter os dados originais e permitir restauracao.
- Contatos excluidos nao devem aparecer em buscas da lista ativa nem bloquear duplicidades.
- Um contato pode ter varios emails e telefones; cada valor so pode estar associado a um contato ativo.
- O nome deve ser unico entre contatos ativos da mesma agenda.
- A unicidade do nome ignora diferencas entre maiusculas e minusculas, mas distingue acentos.
- Ao editar o proprio contato, emails e telefones ja associados a ele nao devem ser tratados como conflito.
- Ao restaurar, valores ja associados a outros contatos ativos nao devem ser duplicados.
- Sem contato ativo de mesmo nome, um contato restaurado pode ficar sem email ou sem telefone, mas não pode ficar sem ambos.
- Quando a restauração mesclar com um contato ativo de mesmo nome, ela deve concluir mesmo que nenhum valor da origem seja transferido; o destino mantém os valores existentes e a origem fica mesclada/inativa. Sem destino de mesmo nome, a restauração exige ao menos um valor não conflitante.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: O sistema MUST exigir autenticacao para todas as operacoes da agenda.
- **FR-002**: O sistema MUST restringir cadastro, consulta, alteracao e restauracao aos contatos do usuario autenticado.
- **FR-003**: O usuario MUST poder cadastrar um contato com nome, um ou mais emails e um ou mais telefones.
- **FR-004**: O nome MUST ser obrigatorio, ter de 3 a 100 caracteres e ter espacos das pontas removidos.
- **FR-005**: Cada contato MUST ter um ou mais emails validos, armazenados em minusculas.
- **FR-006**: Cada email MUST aparecer uma vez por contato e estar associado a no maximo um contato ativo na agenda do usuario autenticado.
- **FR-007**: Cada contato MUST ter um ou mais telefones, aceitando formato visual e armazenando somente digitos.
- **FR-008**: Cada telefone armazenado MUST ter exatamente 10 ou 11 digitos.
- **FR-009**: Cada telefone MUST aparecer uma vez por contato e estar associado a no maximo um contato ativo na agenda do usuario autenticado.
- **FR-010**: O sistema MUST informar claramente o campo que conflitou quando email ou telefone estiver duplicado.
- **FR-011**: Uma tentativa duplicada MUST deixar o banco ou o estado da agenda sem nenhuma alteracao.
- **FR-012**: O usuario MUST poder consultar contatos ativos em uma lista paginada.
- **FR-013**: A primeira pagina MUST conter no maximo 10 contatos.
- **FR-014**: O usuario MUST poder pesquisar contatos ativos por parte do nome ou do email.
- **FR-015**: O usuario MUST poder ordenar a lista de contatos de forma consistente.
- **FR-016**: O usuario MUST poder editar o nome e adicionar, alterar ou remover emails e telefones de um contato ativo, mantendo pelo menos um email e um telefone.
- **FR-017**: A alteracao de um contato MUST registrar ou atualizar sua data de atualizacao.
- **FR-018**: O cadastro e a restauracao de contatos MUST registrar ou manter a data de criacao.
- **FR-019**: O sistema MUST realizar exclusao logica dos contatos.
- **FR-020**: O usuario MUST poder restaurar um contato excluido da propria agenda; se ja existir contato ativo com nome equivalente sem diferenciar maiusculas/minusculas e distinguindo acentos, os dados devem ser combinados nele, sem duplicar emails ou telefones.
- **FR-021**: Contatos excluidos MUST ficar fora da lista ativa e das verificacoes de duplicidade.
- **FR-022**: O sistema MUST devolver mensagens de validacao compreensiveis sem expor dados internos.
- **FR-023**: O sistema MUST impedir que um usuario acesse ou modifique contatos de outro usuario.
- **FR-024**: O sistema MUST permitir cadastro de conta e autenticacao por email e senha.
- **FR-025**: O nome MUST ser unico entre contatos ativos da agenda do usuario autenticado, ignorando maiusculas/minusculas e preservando a distincao de acentos.
- **FR-026**: Na restauração sem contato ativo de nome equivalente, o sistema MUST manter apenas emails e telefones que não estejam associados a outro contato ativo e MUST recusar a restauração se nenhum valor puder ser mantido. Quando houver contato ativo de nome equivalente, o sistema MUST mesclar nele os valores não conflitantes e concluir a operação mesmo que nenhum valor da origem possa ser transferido; o contato de destino permanece ativo e a origem fica mesclada/inativa.

### Key Entities *(include if feature involves data)*

- **Usuario**: Pessoa com conta autenticada por email e senha, proprietaria da agenda e dos contatos.
- **Contato**: Registro pertencente a um usuario, contendo nome, um ou mais emails, um ou mais telefones, data de criacao,
  data de atualizacao e estado ativo/excluido.

## Success Criteria *(mandatory)*

### Measurable Outcomes

SC-001 e SC-007 sao metas de sucesso do usuario para avaliacao pos-lancamento, nao gates de implementacao. Devem ser medidas em sessoes de usabilidade com participantes representativos; registrar numerador, denominador e se houve ajuda. Para SC-001, contar tentativas validas de cadastro concluidas sem correcao ou conflito na primeira tentativa. Para SC-007, contar participantes que concluem cadastro, busca e edicao sem suporte.

- **SC-001**: Pelo menos 95% das tentativas de cadastro valido sao concluidas em uma unica tentativa,
  sem apresentar dados conflitantes.
- **SC-002**: 100% das tentativas com email duplicado rejeitam o cadastro e nao produzem registro adicional.
- **SC-003**: 100% dos telefones com 9 digitos recebem uma mensagem clara sobre a ausencia do DDD.
- **SC-004**: Em uma lista com mais de 10 contatos, o usuario visualiza no maximo 10 itens na primeira
  pagina e consegue pesquisar por parte do nome.
- **SC-005**: 100% das restaurações com contato ativo de mesmo nome concluem a mesclagem, mesmo quando nenhum valor da origem pode ser transferido. Sem contato de mesmo nome, a restauração conclui quando ao menos um email ou telefone da origem está disponível; se nenhum puder ser mantido, a origem permanece excluída e o usuário recebe o motivo.
- **SC-006**: Em testes de isolamento, nenhum usuario consegue consultar ou alterar um contato de outro usuario.
- **SC-007**: Pelo menos 90% dos usuarios concluem cadastro, busca e edicao sem suporte adicional.

## Assumptions

- A aplicacao gerencia cadastro de contas e entrada por email e senha; recuperacao de senha nao faz parte do escopo atual.
- Senhas de cadastro exigem pelo menos oito caracteres, com letra maiuscula, letra minuscula, digito e simbolo.
- Cada contato tem um unico nome e pode ter varios emails e telefones; emails e telefones nao podem pertencer a contatos ativos diferentes.
- Nomes sao comparados sem diferenciar maiusculas/minusculas e com distincao de acentos, inclusive ao combinar dados durante a restauracao.
- A pagina inicial exibe dez contatos por padrao.
- A ordenacao padrao sera pelo nome em ordem alfabetica crescente, salvo especificacao posterior.
- Parenteses, traco e espacos sao os unicos caracteres de formatacao aceitos para telefone; os demais
  caracteres devem ser rejeitados.
- A restauração preserva o nome e mantém somente emails e telefones não conflitantes; se o nome já
  estiver ativo, os valores disponíveis são combinados no contato existente, mesmo que nenhum valor
  novo possa ser transferido.
- O desafio cobre somente agenda pessoal; nao haveria compartilhamento de contatos.
- Grupos, importacao/exportacao e fotos de contato ficam fora do escopo atual.
