# Demonstração técnica para a Decimal

## Narrativa (2–3 minutos)
"O ObraControl resolve um problema de gestão de faturas de fornecedores e controlo de custos por obra. Reimplementei o núcleo em C#/.NET: uma API ASP.NET Core centraliza as regras de validação, permissões e persistência MySQL. Os clientes WinForms e MAUI consomem os mesmos endpoints REST, evitando duplicar lógica de negócio."

## Fluxo para demonstrar
1. Iniciar a API e abrir Swagger.
2. Autenticar como operador; submeter uma fatura com NIF/IVA/total corretos.
3. Submeter outra com total ou NIF incorreto; deve ficar em revisão com motivos.
4. Autenticar como revisor; consultar a fatura e aprovar/rejeitar com nota.
5. Consultar dashboard e auditoria.
6. Mostrar o cliente WinForms e a versão MAUI a consumir a mesma API.

## Perguntas técnicas para preparar
- Por que razão as regras de negócio ficam na API e não nos formulários?
- Como funciona o middleware de autenticação JWT e a autorização por roles?
- Como o EF Core mapeia entidades para tabelas MySQL?
- Qual a diferença entre validação sintática e validação de negócio?
- Como impedir duplicados em concorrência? (A versão de demonstração deve evoluir para índice/chave idempotente e tratamento de conflito.)
- Como migrar `EnsureCreated` para migrations em produção?

## Transparência
O projeto original era Python + SQLite. Esta é uma reimplementação em C#/.NET inspirada nos requisitos funcionais do original, não uma conversão automática. Os clientes ainda são starters. Compilar, testar e validar no Windows antes de partilhar como demonstração.
