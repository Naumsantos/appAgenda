# Data Model: Interface em Português e Navegação Acessível

## Resultado

Esta feature não introduz entidades persistidas, tabelas, campos de domínio ou alterações de esquema. O contato e a conta existentes mantêm seus contratos e regras.

## Dados existentes relevantes

### Contato

- **Representa**: Um registro da agenda pertencente à pessoa autenticada.
- **Dados usados pela feature**: identificador, nome, emails, telefones e estado ativo/excluído.
- **Relação**: pertence a uma conta; a busca deve continuar limitada à conta autenticada.
- **Persistência**: sem alteração planejada.

### Estado transitório da busca

- **Representa**: O termo atual, página selecionada, resultados, carregamento, erro ou estado vazio da lista.
- **Origem**: interação da pessoa e resposta da consulta paginada existente.
- **Regras**: termo vazio remove o filtro; nova busca inicia na primeira página; falha é distinta de ausência de resultados.
- **Persistência**: somente estado de apresentação; não gravar como entidade.

## Dados de apresentação

Idioma, paleta, navegação e favicon são decisões de apresentação; não criam dados de usuário nem exigem migração.
