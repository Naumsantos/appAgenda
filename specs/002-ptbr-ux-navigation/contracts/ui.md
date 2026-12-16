# Contrato de Interface: Agenda em pt-BR

## Idioma e mensagens

- Todo texto controlado pela aplicação é apresentado em português do Brasil, incluindo título da página, estados, validações, erros, botões e identificadores acessíveis.
- Conteúdo fornecido pela pessoa (como nomes e emails) permanece inalterado.
- Mensagens de erro não revelam detalhes internos e não são apresentadas como estado vazio.

## Navegação

- Entrada e cadastro de conta oferecem navegação visível entre si.
- A lista de contatos oferece navegação para criar contato e consultar contatos excluídos.
- Criação, edição e contatos excluídos oferecem retorno identificável à lista.
- Salvar com sucesso informa o resultado e leva ou oferece retorno à lista.
- Navegação não contorna autenticação nem persiste alterações não confirmadas.
- Controles têm rótulos compreensíveis, ordem de foco utilizável e permanecem disponíveis em telas estreitas.

## Busca de contatos

- O termo encontra correspondências parciais em nome ou email dos contatos ativos da pessoa autenticada, sem diferenciar maiúsculas/minúsculas ou acentos (por exemplo, “Joao” localiza “João”).
- Termo novo reinicia a lista na primeira página; limpar o termo restaura a consulta sem filtro.
- Uma lista sem correspondências informa estado vazio em pt-BR; uma falha de consulta informa erro em pt-BR e permite nova tentativa.
- A resposta não contém contatos de outra conta e mantém a paginação e ordenação existentes.

## Identidade visual e favicon

- Cores-base: fundo `#018D3E`, texto `#FDF7E6`, detalhes e botões `#E71506`.
- Ajustar minimamente os tons de combinações que não atinjam WCAG AA: 4,5:1 para texto comum e 3:1 para texto grande e componentes/indicadores essenciais.
- Estados não dependem apenas da cor para transmitir significado.
- O favicon vetorial apresenta uma letra “A” identificável com cores da identidade visual.

## Integração do frontend e API

- A interface continua usando a rota pública `/api/...` para autenticação e contatos.
- O proxy do frontend encaminha a rota original ao serviço `api:8080` sem remover o prefixo `/api`.
- O Nginx pode iniciar mesmo quando o nome do serviço ainda não é resolvível no instante de inicialização; resolução é feita quando a solicitação é encaminhada.
- Não há mudança planejada no contrato HTTP, autenticação ou formato de dados da API.
