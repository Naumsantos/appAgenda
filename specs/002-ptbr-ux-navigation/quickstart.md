# Quickstart: Validar a Interface e a Busca

## Pré-requisitos

- Node.js e npm compatíveis com o frontend.
- .NET SDK 10 para os testes de integração da API.
- Docker Desktop com Docker Compose v2 e containers Linux.

## Build e testes direcionados

Na raiz do repositório:

```powershell
npm ci --prefix frontend
npm run test:run --prefix frontend
npm run build --prefix frontend
dotnet test backend\tests\Agenda.IntegrationTests\Agenda.IntegrationTests.csproj --filter "FullyQualifiedName~ReadContactsEndpointTests"
docker compose config
docker compose build web
docker compose run --rm --no-deps web nginx -t
```

Os testes de interface novos devem cobrir submissão da busca, resultados, estado vazio, erro e limpeza do filtro. Os testes de integração existentes devem continuar cobrindo busca parcial por nome e email; adicionar casos de regressão para qualquer falha reproduzida.

## Validação de ponta a ponta

1. Inicie os serviços com `docker compose up --build -d` e confirme que API e frontend ficam saudáveis.
2. Entre na agenda, cadastre contatos com nomes e emails distintos (incluindo um nome acentuado, como “João”) e pesquise por parte de cada valor, incluindo uma busca sem acento (“Joao”).
3. Confirme que apenas correspondências aparecem, nova busca volta à primeira página, busca sem correspondência mostra estado vazio e limpar o termo restaura a lista.
4. Provoque uma falha de consulta e confirme que ela é exibida em pt-BR, separada do estado sem resultados.
5. Teste os controles de navegação entre entrada/cadastro, lista, criação, edição e contatos excluídos, inclusive com teclado e viewport estreita.
6. Confira a identidade visual em todas as telas: tons base pedidos, combinações ajustadas para atingir as razões WCAG AA e estados identificáveis sem depender somente da cor.
7. Abra a aplicação no navegador e confirme título em português, idioma `pt-BR` e favicon vetorial com a letra “A”.
8. Examine `docker compose logs web` e confirme que não aparece o erro fatal `host not found in upstream "api"`.

## Teste isolado de inicialização do Nginx sem a API

Após `docker compose build web`, inicie o container do frontend fora da rede Compose para que não exista um serviço `api` resolvível. Em PowerShell:

```powershell
$containerId = docker run --detach --rm --name appagenda-web-dns-check -p 127.0.0.1:18080:80 appagenda-web
try {
    (Invoke-WebRequest -Uri http://127.0.0.1:18080/ -UseBasicParsing).StatusCode
} finally {
    docker stop $containerId
}
```

**Resultado esperado**: Nginx inicia sem erro de resolução no startup e a página estática responde HTTP 200. Uma requisição de proxy sem API disponível pode falhar até o serviço existir; após a API entrar na rede Compose, as rotas `/api/...` devem funcionar com a resolução DNS dinâmica.
