# Agenda de Contatos

Criei esta aplicação full-stack como uma agenda pessoal de contatos. Escolhi uma API
.NET 10 com Clean Architecture e CQRS, PostgreSQL e uma interface Vue 3 + TypeScript +
PrimeVue. Priorizei autenticação, isolamento por usuário e operações confiáveis, mantendo
o escopo deliberadamente pequeno.

Com uma conta autenticada, é possível cadastrar, pesquisar, ordenar, paginar, editar e
excluir contatos. A exclusão é lógica; ao restaurar, reativo os valores ainda disponíveis
ou mesclo os valores compatíveis em um contato ativo com o mesmo nome.

## Arquitetura e decisões técnicas

- Em `backend/src/Agenda.Domain`, mantenho as entidades e regras de negócio sem dependências
  externas.
- Em `backend/src/Agenda.Application`, organizo os casos de uso com MediatR, validação com
  FluentValidation, contratos e mapeamentos Mapster.
- Em `backend/src/Agenda.Infrastructure`, concentro ASP.NET Core Identity e acesso a dados:
  EF Core/Npgsql para escrita e Dapper para leitura.
- Em `backend/src/Agenda.Api`, componho a aplicação e configuro JWT, ProblemDetails, Serilog,
  Swagger e health check.
- Em `frontend`, uso Vue 3, TypeScript, Vite, Pinia, Vue Router e PrimeVue.

## Trade-offs que considerei

### Clean Architecture e CQRS

Separei domínio, casos de uso, infraestrutura e API para deixar explícito onde cada regra
pertence e facilitar testes isolados. Também usei EF Core para comandos e Dapper para consultas,
conforme os requisitos do projeto. Essa separação torna as consultas mais controláveis, mas
adiciona projetos, interfaces, handlers e mapeamentos. Para uma agenda pequena, é mais estrutura
do que eu escolheria sem esses requisitos.

### Unicidade, exclusão lógica e restauração

Guardo emails e telefones em entidades próprias e uso índices únicos parciais no PostgreSQL para
impedir duplicidades entre contatos ativos. Isso protege a regra também contra gravações
concorrentes. Em contrapartida, preciso manter o estado de cada valor sincronizado com o ciclo de
vida do contato e fazer edição, exclusão e restauração em transações. A restauração é
intencionalmente mais complexa porque pode descartar valores já atribuídos ou mesclar contatos
com o mesmo nome.

### Busca e paginação

Faço busca, ordenação e paginação no servidor para manter o comportamento consistente e evitar
carregar a agenda inteira no navegador. A busca atual procura trechos de nome e email; é simples
e adequada ao volume esperado, mas não oferece busca aproximada e pode exigir índices
especializados se o conjunto de dados crescer.

### Autenticação JWT

Guardo o token apenas em memória no frontend, em vez de persistir no `localStorage`. Isso evita
que a sessão sobreviva a uma atualização da página, mas também significa que a pessoa precisa
entrar novamente. Não implementei renovação nem revogação de tokens; para uma aplicação com
sessões mais longas, eu avaliaria esses recursos ou uma sessão baseada em cookie.

Em Development, gero uma chave JWT efêmera para não guardar segredo no repositório; tokens
deixam de valer quando a API reinicia. Fora de Development, exijo `Jwt__SigningKey` fornecida
externamente em Base64, com pelo menos 256 bits. A senha fixa do PostgreSQL no Compose é apenas
para uso local: não reutilize essa configuração em produção.

### Docker Compose e migrations

Configurei o Compose com API, interface web e PostgreSQL, e aplico migrations quando a API inicia.
Isso simplifica a execução local e o desafio técnico. Em um ambiente com várias réplicas, eu
separaria a aplicação das migrations para evitar que várias instâncias tentem atualizar o schema
ao mesmo tempo. O Compose atual é voltado a Development, não a produção.

### Escopo e dependências

Adiei RabbitMQ e o evento `ContatoCriado`: prefiro validar primeiro os fluxos essenciais sem
adicionar um serviço operacional extra. No frontend, mantenho validações de negócio no backend;
essa decisão evita duplicar regras determinantes, embora limite a validação do cliente ao que é
útil para a experiência de uso.

Declaro as versões dos pacotes .NET nos arquivos `.csproj` e uso `package-lock.json` para
reproduzir as dependências do frontend com `npm ci`. Antes de acrescentar uma dependência, verifico
a licença publicada pelo mantenedor e mantenho o manifesto e o lockfile alinhados.

## Executar com Docker Compose

Para executar localmente, instale Docker Desktop com containers Linux e Docker Compose v2. Na
raiz do repositório, rode:

```powershell
docker compose up --build
```

Endereços locais:

- Aplicação web: <http://localhost:8080>
- Swagger: <http://localhost:8081/swagger>
- Health check da API: <http://localhost:8081/health>

Para parar os serviços sem apagar o banco:

```powershell
docker compose down
```

O volume `postgres_data` é preservado. Para substituir a senha local padrão, defina
`POSTGRES_PASSWORD` no ambiente antes de iniciar os serviços.

## Desenvolver e testar

Para executar os comandos localmente, instale o .NET 10 SDK, Node.js 22.12 ou superior e npm.
Na raiz do repositório:

```powershell
dotnet build backend\Agenda.sln
dotnet test backend\Agenda.sln
npm ci --prefix frontend
npm run build --prefix frontend
npm run test:run --prefix frontend
```

Os testes de integração usam PostgreSQL real via Testcontainers e precisam de Docker em execução.
Para medir a cobertura de linhas das assemblies cobertas pelos testes unitários, uso:

```powershell
dotnet test backend\tests\Agenda.UnitTests\Agenda.UnitTests.csproj --collect:"XPlat Code Coverage"
```

A medição registrada foi 69,94% em Domain e Application; ela não representa a cobertura do backend
completo. Ainda preciso confirmar a meta global de 70% executando e medindo a suíte completa com
os testes de integração.
