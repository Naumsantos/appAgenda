# Agenda de Contatos

Aplicacao full-stack para manter uma agenda pessoal de contatos. O projeto usa uma API
.NET 10 com Clean Architecture e CQRS, PostgreSQL, e uma interface Vue 3 + TypeScript +
PrimeVue. O escopo prioriza autenticação, isolamento por usuário, validação e operações
confiáveis de contatos; funcionalidades fora do requisito ficam de fora.

Usuários autenticados podem cadastrar, pesquisar, ordenar, paginar, editar e excluir contatos.
A exclusão é lógica; a restauração reativa somente valores ainda disponíveis ou mescla valores
compatíveis em um contato ativo com o mesmo nome.

## Arquitetura e decisões técnicas

- `backend/src/Agenda.Domain`: entidades e regras de negócio, sem dependências externas.
- `backend/src/Agenda.Application`: casos de uso MediatR, validadores FluentValidation,
  contratos e mapeamentos Mapster.
- `backend/src/Agenda.Infrastructure`: ASP.NET Core Identity, EF Core/Npgsql para escrita
  e Dapper para leitura.
- `backend/src/Agenda.Api`: composição, autenticação JWT, ProblemDetails, Serilog,
  Swagger e health check.
- `frontend`: Vue 3, TypeScript, Vite, Pinia, Vue Router e PrimeVue.

EF Core é usado para alterações transacionais; Dapper mantém as consultas desacopladas dos
modelos de escrita. A chave JWT de Development é efêmera para evitar segredos no repositório;
em outros ambientes, `Jwt__SigningKey` deve ser fornecida externamente em Base64 com ao menos
256 bits. O Compose aplica migrations na inicialização da API e mantém os dados PostgreSQL em
um volume nomeado. O frontend encaminha `/api` à API por proxy, evitando CORS no ambiente local.
Senhas de cadastro exigem oito caracteres ou mais, incluindo maiúscula, minúscula, dígito e símbolo.

RabbitMQ/eventos não fazem parte do caminho principal e só serão considerados após a entrega
e validação do escopo essencial.

As versões dos pacotes .NET são declaradas explicitamente nos arquivos `.csproj`. No frontend,
`package-lock.json` fixa a árvore instalada e `npm ci` reproduz essa resolução. Antes de adicionar
dependências, confira a licença publicada pelo mantenedor e mantenha manifest e lockfile alinhados.

## Executar com Docker Compose

Requisitos: Docker Desktop com containers Linux e Docker Compose v2.

```powershell
docker compose up --build
```

- Web: <http://localhost:8080>
- Swagger: <http://localhost:8081/swagger>
- Health check da API: <http://localhost:8081/health>

Para parar os serviços sem apagar o banco:

```powershell
docker compose down
```

O volume `postgres_data` é preservado. A senha padrão do PostgreSQL é apenas para uso local;
defina `POSTGRES_PASSWORD` no ambiente antes de iniciar se desejar substituí-la.

## Desenvolvimento e testes

Requisitos: .NET 10 SDK, Node.js 22.12+ e npm.

```powershell
dotnet build backend\Agenda.sln
dotnet test backend\Agenda.sln
npm ci --prefix frontend
npm run build --prefix frontend
npm run test:run --prefix frontend
```

Os testes de integração iniciam PostgreSQL real via Testcontainers e requerem Docker em execução.
Para medir cobertura das assemblies usadas pelos testes unitários, execute
`dotnet test backend\tests\Agenda.UnitTests\Agenda.UnitTests.csproj --collect:"XPlat Code Coverage"`.
A última medição foi 69,94% de linhas em Domain e Application; esse número não representa o
backend completo. A meta global de 70% ainda depende da execução dos testes de integração com Docker.
