# Relatórios, exportação contabilística e resumo da carteira

> **TL;DR (EN):** Guide to the new **Relatórios** area and the **Portfolio overview** block.
> **Accounting export** (`/relatorios/exportacao-contabilidade`) lets you create CSV/XLSX profiles,
> map rents/receipts/expense origins to destination accounts, preview unmapped origins and
> reconciliation totals (file vs application), export only when they match, and keep a batch
> history. **Rent roll** (`/relatorios/rent-roll`) lists active leases with rent, deposit, dates and
> last increase and exports CSV/Excel/PDF. **Annual map** (`/relatorios/mapa-anual`) shows income by
> unit and expenses by category, month by month, with totals. **Valuations**
> (`/relatorios/avaliacoes`) keeps a per-unit valuation history for active units still in the
> portfolio and updates the unit's current value when the latest valuation is saved; the filter and
> history show all units with inactive/outside-portfolio labels. The **Portfolio overview** on the
> Home page shows occupancy, debt aging, top debtors, upcoming due dates (10 days), leases ending in
> 90 days and monthly received-vs-expenses flow. Accounting export does not issue certified
> invoices/SAF-T and expenses remain portfolio-wide (no cost centre per unit). Existing Dev/test
> databases must run the idempotent migration
> `PropertyManagerFL.Infrastructure/Database/AccountingExportAndReports.sql` (fresh installs already
> include it in the snapshot); Production only with backup and authorisation. Full rules in
> [DATABASE.md](DATABASE.md) and the in-app manual (section 10.4).

> **Idioma:** guia em português; o resumo em inglês (`TL;DR`) está acima. O manual completo está
> disponível dentro da aplicação (`?` na barra superior), secção **10.4 Relatórios e exportação
> contabilística**, e no [Guia de operações](../PropertyManagerFL.UI/docs/GuiaOperacoes.md) (secção 10).

---

## 1. Objetivo

O menu **Relatórios** e o bloco **Resumo da carteira** no Início respondem a quatro necessidades de
quem gere um património arrendado em Portugal, sem criar lançamentos novos nem duplicar registos:

| Situação | Onde resolver |
|---|---|
| Fechar o mês e entregar os movimentos ao contabilista para importação no software dele | **Exportação para contabilidade** |
| Saber que contratos estão ativos, com que renda, caução, datas e último aumento | **Rent roll** |
| Ter uma visão anual dos rendimentos por fração e das despesas por categoria, mês a mês | **Mapa anual** |
| Guardar a evolução do valor de cada fração e atualizar o valor atual usado em IMI/VPT, seguros e relatórios | **Avaliações** |
| Ver num relance ocupação, dívida em atraso, maiores devedores, próximos vencimentos, contratos a terminar e fluxo mensal | **Resumo da carteira** (Início) |

Tudo é calculado sobre os dados já existentes na aplicação (contratos, recebimentos, despesas,
frações e imóveis). **As despesas continuam globais ao património** — não são imputadas por fração;
por isso não existe resultado nem yield por fração.

## 2. Onde fica

- Menu **Relatórios**:
  - **Exportação para contabilidade** — `/relatorios/exportacao-contabilidade`
  - **Rent roll** — `/relatorios/rent-roll`
  - **Mapa anual** — `/relatorios/mapa-anual`
  - **Avaliações** — `/relatorios/avaliacoes`
- **Início** (`/`) — bloco **Resumo da carteira**, por baixo dos separadores de Pagamentos/Despesas,
  acompanha o ano selecionado.

---

## 3. Exportação para contabilidade

### Objetivo e situações que resolve

- Entregar mensalmente ao contabilista um ficheiro com os **rendimentos** (rendas/recebimentos) e as
  **despesas** do período, já com a **conta destino** escolhida por tipo de origem.
- Confirmar **antes de exportar** que todos os movimentos do período têm mapeamento e que os totais
  do ficheiro coincidem com os totais da aplicação.
- Produzir CSV para importação ou XLSX para leitura/arquivo, e manter um **histórico** dos lotes
  exportados.
- **Não substitui** a contabilidade nem a faturação certificada: a aplicação não emite faturas
  certificadas, recibos eletrónicos, e-fatura ou SAF-T, nem comunica à Autoridade Tributária.

### Como usar

1. Abra **Relatórios → Exportação para contabilidade**.
2. Escolha um perfil existente (na primeira utilização existe o perfil **Padrão**) ou selecione
   **Novo perfil** para criar outro.
3. Preencha os campos do perfil — todos obrigatórios:
   - **Nome do perfil** (único, até 100 caracteres);
   - **Formato** (`CSV` ou `XLSX`);
   - **Separador de campos** — exatamente um carácter, sem aspas nem mudança de linha (ex.: `;`, `,`,
     `|` ou tabulação), diferente do separador decimal;
   - **Separador decimal** — `,` ou `.`;
   - **Codificação** — `utf-8 (BOM)` ou `utf-8`;
   - **Formato de data** — tem de incluir dia, mês e ano e reconstruir uma data válida (ex.:
     `dd/MM/yyyy`, `yyyy-MM-dd`, `dd-MM-yyyy`; `abc` ou `yyyy` são rejeitados).
4. No **Mapeamento contabilístico**, para cada origem que use, indique a **Conta destino** e,
   opcionalmente, a **Descrição no destino**:
   - **Rendimento (rendas)** — recebimentos marcados como renda (`Renda = 1`);
   - **Tipo de recebimento** — outros recebimentos (usado quando não é renda);
   - **Categoria de despesa** e **Tipo de despesa** — para despesas, o mapeamento do **tipo** tem
     prioridade sobre o da **categoria** (se só a categoria estiver mapeada, é usada como fallback).
   - Linhas sem conta destino não são guardadas; uma linha com descrição mas sem conta bloqueia o
     guardar. Pode mapear apenas as origens que usa — as restantes só são exigidas se aparecerem
     movimentos no período.
5. Clique **Guardar perfil**. Se alterar qualquer campo do perfil ou do mapeamento sem guardar, a
   pré-visualização é limpa e **Pré-visualizar/Exportar ficam bloqueados** até guardar novamente.
6. Na secção **Exportação**, defina **Data início** e **Data fim** (obrigatórias, início ≤ fim) e
   escolha **Incluir rendas/recebimentos** e/ou **Incluir despesas** (pelo menos um).
7. Clique **Pré-visualizar**. A pré-visualização:
   - mostra as origens presentes no período **sem mapeamento** (bloqueia a exportação);
   - apresenta os **totais do ficheiro** e os **totais da aplicação** (rendimentos, despesas, total);
   - verifica o **fechamento** (se não coincidirem, bloqueia);
   - bloqueia quando não existem movimentos no período;
   - mostra as primeiras 50 linhas e os totais por conta/tipo.
8. Com a pré-visualização válida, clique **Exportar CSV** ou **Exportar XLSX**. O ficheiro é
   descarregado, o lote fica no **Histórico de exportações** e é mostrado um toast de confirmação.
   Se o mesmo perfil, período e opções já tiverem sido exportados, é pedida confirmação antes de
   gerar outro ficheiro.
9. Alterar datas, checkboxes ou o perfil depois de pré-visualizar limpa a pré-visualização; é
   necessário pré-visualizar novamente antes de exportar. O servidor volta sempre a validar os
   dados ao exportar (não confia apenas no ecrã).

### Ficheiros gerados

- **CSV** — um ficheiro de detalhe com cabeçalho e uma linha por movimento. Colunas:
  `Data; Tipo; Documento; Entidade; NIF; Fracao; Localizacao; Categoria; Descricao; FormaPagamento;
  Conta; DescricaoConta; Valor; ValorPrevisto; ValorEmFalta; Notas` (o separador é o do perfil; os
  nomes das colunas são fixos, sem acentos). Datas no formato do perfil e valores com duas casas
  decimais e o separador decimal escolhido. Por omissão o CSV leva **BOM UTF-8** para abrir
  corretamente no Excel; escolha `utf-8` no perfil para exportar sem BOM.
- **XLSX** — livro com duas folhas: **Movimentos** (mesmas colunas, datas e números formatados) e
  **Resumo** (período, totais do ficheiro, controlo contra a aplicação, totais por tipo e totais por
  conta).
- Nome do ficheiro: `contabilidade_AAAAMMDD_AAAAMMDD_AAAAMMDDhhmmss.csv|.xlsx`.
- Só são exportados recebimentos com `ValorRecebido <> 0` e despesas com `Valor_Pago <> 0`.
- Por segurança, campos de texto começados por `=`, `+`, `-`, `@`, tabulação ou CR são prefixados
  com `'` no CSV (evita fórmulas acidentais no Excel); valores numéricos não são alterados.
- As **despesas** são exportadas como globais do património (não têm centro de custo por fração). As
  **rendas/recebimentos** levam a fração e a localização (imóvel de referência) porque esses dados
  já existem no recibo.
- O **Histórico de exportações** guarda data/hora, perfil, período, formato, número de linhas,
  totais, utilizador (nome de sessão, apenas informativo) e nome do ficheiro. O aviso de período
  duplicado consulta os últimos 50 lotes.

### Validações e mensagens

- Erros de validação e de operação aparecem em **toast** (desaparecem ao fim de alguns segundos); a
  pré-visualização mostra avisos contextuais no próprio ecrã.
- Alterações ao perfil ou ao período limpam a pré-visualização; exportar com o perfil por guardar é
  recusado.
- O perfil guardado é revalidado no servidor antes de pré-visualizar/exportar.

---

## 4. Rent roll

### Objetivo e situações que resolve

Lista os **contratos ativos** com as condições essenciais para revisão de carteira, preparação de
negociações/renovações, passagem de pastas ou conferência com o contabilista: renda contratada,
caução, datas, estado de pagamento e último ano de aumento.

### Como usar

1. Abra **Relatórios → Rent roll**.
2. No topo vê o número de **contratos ativos** e a **renda mensal total**.
3. A grelha apresenta: contrato (Id), fração, imóvel (referência de localização), localização
   (morada/freguesia/concelho), inquilino, NIF, contacto, renda, caução (Sim/Não), data de início e
   fim, estado do pagamento, último aumento (ano) e notas. Pode ordenar e paginar.
4. Exporte com **Exportar CSV**, **Exportar Excel** ou **Exportar PDF**.

Inclui apenas arrendamentos com `Ativo = 1`. O contacto e o NIF são dados pessoais: partilhe os
ficheiros exportados com cuidado.

---

## 5. Mapa anual

### Objetivo e situações que resolve

Visão anual, mês a mês, para fecho de ano, conferência com o contabilista e análise de sazonalidade:

- **Rendimentos por fração** — soma dos recebimentos (`ValorRecebido`) de cada fração em cada mês;
- **Despesas por categoria** — soma das despesas (`Valor_Pago`) por categoria em cada mês
  (as despesas são globais, não por fração);
- **Totais por mês** — quadro com rendimentos, despesas e total anual.

Inclui **todas as frações com movimentos no ano escolhido** (inclui frações entretanto inativas ou
alienadas, para o mapa histórico continuar a fechar com os recebimentos); frações sem recebimentos
no ano não aparecem. Não é um resultado por fração.

### Como usar

1. Abra **Relatórios → Mapa anual**.
2. Escolha o **Ano** (últimos cinco anos, o atual e o seguinte).
3. Consulte as duas grelhas (rendimentos por fração; despesas por categoria) e o quadro de totais.
4. **Exportar CSV** gera um único ficheiro com os dois blocos e os totais; cada grelha tem também
   **Exportar Excel** e **Exportar PDF**.

---

## 6. Avaliações

### Objetivo e situações que resolve

Guarda o **histórico de avaliações por fração** (data, valor, avaliador e notas) para acompanhar a
valorização, preparar seguros, IMI/VPT ou uma venda, e manter atualizado o valor da fração usado nos
cálculos e relatórios (`ValorUltAvaliacao` e ano da última avaliação).

### Como usar

1. Abra **Relatórios → Avaliações**.
2. Use o filtro **Fração** para ver todas as frações ou apenas uma. O filtro e o histórico mostram
   todas as frações, incluindo as inativas ou fora do património, com a indicação
   `(Inativa)` / `(Fora do património)`.
3. **Nova avaliação** abre um diálogo: escolha a fração (só aparecem frações ativas e não
   alienadas), a data, o valor (> 0), o avaliador e as notas (opcionais). Clique **Gravar**.
4. Use os ícones de **editar** e **apagar** na coluna **Ações**; apagar pede confirmação e nunca
   apaga a fração nem outros dados.
5. Exporte a lista com **Exportar CSV**, **Exportar Excel** ou **Exportar PDF**.

Regras importantes:

- Só é possível **criar** avaliações para frações `Ativa = 1` e não alienadas; o servidor valida o
  mesmo.
- Uma avaliação histórica de uma fração entretanto inativa/alienada continua a poder ser corrigida
  (mantendo essa fração); se mudar de fração, a nova tem de ser elegível.
- Ao guardar uma avaliação mais recente, o valor atual da fração é atualizado se o ano dessa
  avaliação for igual ou posterior ao ano atual da fração (ou se a fração ainda não tiver valor/ano).
- Ao editar/apagar a avaliação que definia o valor atual, o histórico anterior passa a ser aplicado,
  se existir; sem histórico restante, o valor atual da fração mantém-se.
- Data e valor são obrigatórios (valor > 0); avaliador (até 150 caracteres) e notas (até 1000) são
  opcionais. Uma avaliação é um registo interno de gestão, não uma avaliação certificada.

---

## 7. Resumo da carteira (Início)

O bloco **Resumo da carteira** aparece no **Início** por baixo dos painéis de Pagamentos/Despesas e
acompanha o ano selecionado:

- **Ocupação** — frações ativas e não alienadas com contrato ativo a dividir pelo total de frações
  ativas e não alienadas.
- **Antiguidade da dívida** e **Total em falta** — recebimentos com `ValorEmFalta > 0`, agrupados
  pelos dias desde `DataMovimento`: `0–30`, `31–60`, `61–90` e `> 90` dias (inclui dívida antiga de
  frações entretanto alienadas/inativas; não é filtrada pelo ano).
- **Maiores dívidas por inquilino** — top 5 por soma de `ValorEmFalta`.
- **Próximos vencimentos (10 dias)** — contratos ativos com `Data_Pagamento` entre hoje e hoje+10
  dias (mesma regra dos alertas de renda a vencer).
- **Contratos a terminar (90 dias)** — contratos ativos com `Data_Fim` entre hoje e hoje+90 dias, com
  os dias restantes.
- **Fluxo mensal: recebido vs despesas** — gráfico e totais dos 12 meses do ano selecionado:
  recebimentos (`ValorRecebido`) vs despesas (`Valor_Pago`), globais.

---

## 8. Limites e o que não faz

- Não imputa despesas por fração; não calcula resultado nem yield por fração.
- Não emite faturação certificada, recibos eletrónicos, e-fatura, SAF-T, nem comunica à Autoridade
  Tributária; não substitui a contabilidade nem o apoio fiscal/legal.
- Não substitui avaliações certificadas nem cálculos oficiais de IMI/VPT/IRS.
- Os relatórios e o Resumo da carteira refletem os dados existentes na base de dados; corrigir um
  contrato, recebimento ou despesa reflete-se nos relatórios seguintes.
- Operações de exportação/avaliação usam diálogos e toasts da aplicação; não há exportações em
  segundo plano nem envio automático por e-mail.

---

## 9. Base de dados (instalação e atualização)

- **Instalação fresca:** o snapshot `SqlData_Script/PropertyManagerDB.sql` já inclui as tabelas
  `ContabilidadeExportPerfis`, `ContabilidadeExportMapeamentos`, `ContabilidadeExportLotes` e
  `FracoesAvaliacoes`, e o perfil de exportação **Padrão** (sem mapeamentos).
- **BD Dev/test já existente:** aplicar uma vez a migração idempotente
  `PropertyManagerFL.Infrastructure/Database/AccountingExportAndReports.sql` (com `-f 65001` para
  preservar acentos):

  ```powershell
  sqlcmd -S .\SQLEXPRESS -E -d PropertyManagerDB -f 65001 `
    -i PropertyManagerFL.Infrastructure\Database\AccountingExportAndReports.sql -b
  ```

  A migração só cria objetos novos e o perfil Padrão; não altera nem apaga dados existentes.
- **Produção:** o CD não aplica SQL; aplicar apenas com backup prévio e autorização, como descrito
  em [DATABASE.md](DATABASE.md). Nunca executar o snapshot numa BD com dados.

---

## 10. Verificação rápida

- Criar/guardar um perfil com mapeamentos e confirmar que alterar um campo sem guardar bloqueia
  pré-visualizar/exportar.
- Pré-visualizar um período com rendas e despesas: confirmar origens sem mapeamento, totais do
  ficheiro = totais da aplicação e exportar CSV e XLSX.
- Abrir **Rent roll**, **Mapa anual** e **Avaliações**, testar as exportações e criar/editar/apagar
  uma avaliação numa fração ativa.
- Confirmar no **Início** o bloco **Resumo da carteira** e o ano selecionado.
- Testes automáticos: `dotnet test PropertyManagerFL.Tests/PropertyManagerFL.Tests.csproj`.
