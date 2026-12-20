# Guia de operações do dia a dia

> Este guia complementa o **Manual de utilização** (botão `?` na barra superior). Serve para os
> passos que não são imediatamente óbvios: o que fazer quando um inquilino não paga ou paga só
> parte, como funcionam os alertas e o que significam as operações de “Acertar” e de “Marcar como
> não paga”.
>
> 💡 O guia abre no botão com o ícone de livro, ao lado do `?`, sem sair da página onde está.

## Índice

- [1. O mês de rendas](#1-o-mês-de-rendas)
- [2. Notificações: porque aparecem e como fechar](#2-notificações-porque-aparecem-e-como-fechar)
- [3. Contratos: renovação, termo e dívida](#3-contratos-renovação-termo-e-dívida)
- [4. Aumento de rendas](#4-aumento-de-rendas)
- [5. Onde consultar os valores](#5-onde-consultar-os-valores)
- [6. Backups e logs](#6-backups-e-logs)
- [7. Perguntas rápidas](#7-perguntas-rápidas)
- [8. Documentos: idioma e traduções de cortesia](#8-documentos-idioma-e-traduções-de-cortesia)
- [9. Litígios: dossier e fecho](#9-litígios-dossier-e-fecho)
- [10. Relatórios e exportação contabilística](#10-relatórios-e-exportação-contabilística)
- [11. Proprietário: remetente das cartas e outorgante do contrato](#11-proprietário-remetente-das-cartas-e-outorgante-do-contrato)

---

## 1. O mês de rendas

### 1.1 Antes de processar

1. Confirme que a **renda da fração** está correta. O processamento usa o valor atual da fração,
   não o valor que ficou gravado no contrato.
2. Confirme que os contratos estão **ativos** e com as datas de início/fim corretas.
3. Abra **Pagamentos → Processar rendas** (`/monthlyrentprocessing`).

> ℹ️ Só é possível processar o **mês corrente** ou o **mês seguinte**, e um mês já processado não
> pode ser processado outra vez.

> ℹ️ Os contratos começam no **dia 1 do mês**. Por isso, o mês de início entra no processamento
> desse mês, desde que o contrato esteja ativo e a renda da fração esteja preenchida.

### 1.2 O que a aplicação cria

O processamento cria **uma linha por contrato ativo elegível**:

- **Data do movimento:** dia 1 do mês escolhido. Não é usada a data de pagamento do contrato.
- **Valor previsto:** renda atual da fração.
- **Por omissão:** a linha é criada como **Paga** (`ValorRecebido` = valor previsto,
  `ValorEmFalta` = 0).

> ⚠️ **O ponto mais importante:** a aplicação **não sabe quem pagou**. Assume que todos pagaram e
> apresenta o lote já preenchido. O ecrã de confirmação existe para corrigir essa suposição antes
> de gravar.

### 1.3 Os quatro estados

| Estado | Significado | Valor recebido | Valor em falta |
|---|---|---|---|
| **Pago** | Recebeu a renda toda. | Igual ao previsto. | 0. |
| **Pago parcialmente** | Recebeu uma parte. | Entre 0 e o previsto. | O que resta. |
| **Em atraso / Não pagou** | Não recebeu nada. | 0. | Igual ao previsto. |
| **Por confirmar** | Linha temporária, ainda não gravada. | — | — |

Na grelha de confirmação, o estado 3 aparece como **Não pagou**; depois de gravado, aparece como
**Em atraso**.

### 1.4 Cenário A — todos pagaram

Reveja a lista e confirme o processamento. Não precisa de alterar nada.

### 1.5 Cenário B — um inquilino pagou só parte

No ecrã de confirmação:

1. Clique na célula **Valor pago** da linha desse inquilino.
2. Introduza o valor efetivamente recebido (maior que 0 e menor que a renda).
3. A aplicação passa a linha a **Pago parcialmente** e calcula o **Em falta**.
4. Confirme o processamento.

Se o inquilino voltar a pagar mais tarde:

- **Pagamentos → Manutenção → Editar** e indique o **total pago até à data** (a soma das
  prestações); ou
- **Acertar** quando receber o valor que falta.

> ⚠️ Não crie uma segunda renda para o mesmo mês. Atualize sempre a linha existente.

### 1.6 Cenário C — um inquilino não pagou

No ecrã de confirmação:

1. Clique na célula **Valor pago** da linha.
2. Introduza **0**.
3. A aplicação passa a linha a **Não pagou**, com o valor todo em falta.
4. Confirme o processamento.

Se já confirmaste o lote e precisas de corrigir uma renda, também podes usar o **caixote do lixo**:

1. Abra **Pagamentos → Manutenção**.
2. Na linha da renda, use o **caixote do lixo**.
3. Confirme a operação **“Marcar renda como não paga”**.

> ⚠️ Numa renda, o caixote do lixo **não apaga o histórico**: marca a renda como não paga e
> mantém a dívida. O registo continua na grelha, com `ValorRecebido = 0` e `ValorEmFalta` igual ao
> previsto.
>
> A operação também:
> - lança a dívida na **conta corrente do inquilino**;
> - coloca o contrato como **“Pendente de regularização”**;
> - permite gerar a **carta de aviso** correspondente.
>
> Para outros tipos de recebimento (não renda), o caixote do lixo apaga mesmo o registo.

### 1.7 Cenário D — o inquilino paga depois

Na grelha **Pagamentos → Manutenção**, cada renda em dívida ou paga parcialmente tem duas ações:

- **Acertar (✓)** — regista o **valor total em falta** como recebido, passa a linha a **Pago**,
  atualiza o saldo do inquilino e fecha as cartas de aviso desse mês.
- **Editar (✏️)** — permite indicar o **total pago até à data**. Use quando o pagamento é feito em
  várias prestações e quer manter o registo como parcial.

> ℹ️ **Acertar** só está disponível para rendas **em atraso** ou **pagas parcialmente**. Numa renda
> já paga não há nada para acertar e a aplicação recusa a operação.

### 1.8 Limitações e cuidados

- **Não há “anular processamento” na interface.** Um mês processado não pode ser processado outra
  vez. Se processou o mês errado, corrija as linhas uma a uma; para reverter o mês inteiro é
  necessário intervenção do administrador na base de dados.
- **A data do movimento é o dia 1.** O dia de pagamento do contrato não é usado para criar a linha.
- **O alerta “Rendas em atraso” considera qualquer valor em falta**, mesmo que a data de
  vencimento ainda não tenha chegado. Marque “não pagou” apenas depois do vencimento, para evitar
  falsos alertas.
- **O IRS e o valor líquido ficam gravados no momento do processamento.** Alterar a taxa mais tarde
  não recalcula meses anteriores.
- **Apagar ou marcar uma renda como não paga altera o saldo e a data do último pagamento.**
  Confirme o resultado no **Dashboard de pagamentos** e na ficha do inquilino.

---

## 2. Notificações: porque aparecem e como fechar

### 2.1 Como funcionam

- O **sino** na barra superior abre a caixa de notificações; a página completa está em
  `/notifications`.
- A aplicação é de **utilizador único** (o senhorio): existe uma só caixa de notificações.
- Os alertas são gerados no **arranque da API** e quando a caixa/sino é aberto. Não são tempo real.
- A **sugestão** apresentada em cada alerta é uma indicação do próximo passo, não uma explicação
  completa. Este guia detalha o que fazer em cada caso.

> ⚠️ **“Concluir” não resolve o problema.** Apenas arquiva o alerta para o utilizador atual. Se o
> problema continuar, o alerta **não volta a aparecer sozinho**; para o ver outra vez, use
> **Reabrir**.

### 2.2 Tabela de alertas

| Alerta | Quando aparece | O que fazer | Como fecha |
|---|---|---|---|
| **Renda a vencer** | A data de pagamento do contrato está nos próximos **10 dias**. | Confirme a data e prepare o movimento. | Depois de tratar, **Concluir**. |
| **Rendas em atraso** | Existe pelo menos uma renda com estado **Em atraso** ou **ValorEmFalta > 0**, agrupada por inquilino. | Abra **Pagamentos → Manutenção**, identifique os meses e registe o pagamento, o pagamento parcial ou a carta de aviso. | Corrigir **não** fecha sozinho; **Concluir** quando estiver tratado. |
| **Faltam cartas de aviso** | Há **mais de 2 meses** em dívida e menos cartas de aviso registadas do que os meses em falta (menos uma). | Gere as **cartas de aviso** em falta a partir da ficha do inquilino. | **Concluir** depois de emitir. |
| **Carta de revogação sem resposta** | A carta foi registada como enviada e passaram os dias de resposta configurados (por omissão, **10**). | Contacte o inquilino, registe a resposta ou avance com a oposição à renovação. | Registar a resposta no contrato **fecha automaticamente**; caso contrário, **Concluir**. |
| **Contrato a terminar** | A data-fim está a **4 meses** ou menos. | Estenda o prazo ou envie a carta de revogação. A renovação automática só avisa; não altera datas. | **Concluir** depois de decidir. |
| **Contrato terminado com dívida** | O contrato foi terminado mas ficaram rendas em dívida. | Regularize a dívida com o inquilino. | **Concluir** depois de regularizar. |
| **Contrato emitido sem documento** | O contrato está assinalado como emitido mas não tem ficheiro gerado. | Selecione o **contrato ativo** em **Arrendamentos** e use **Emitir contrato**; a aplicação gera o documento e atualiza o registo. | **Concluir** depois de emitir. |
| **Cartas de atualização de rendas** | Modo manual de cartas: faltam cartas do ano ou há cartas de anos anteriores por enviar. | Gere/atualize as cartas em **Arrendamentos → Atualização de rendas**. | **Concluir**. |
| **Compromisso de hoje** | Existe um compromisso na agenda para hoje. | Consulte a agenda. | **Concluir** (é informativo). |

> ℹ️ A lista exata pode variar com as definições e com os documentos registados na aplicação.

### 2.3 O que “Concluir” faz — e não faz

- Marca o alerta como **concluído**.
- **Não** corrige a dívida, **não** envia cartas e **não** altera contratos.
- **Não** volta a aparecer automaticamente enquanto o problema persistir. Se foi concluído por
  engano, use **Reabrir**.
- A aba **Por tratar** mostra os pendentes; **Todas** mostra pendentes e concluídos. O contador do
  sino conta apenas os pendentes.

### 2.4 Alertas que dependem de configuração

- **Cartas de aumento automáticas** (`Admin → Definições`): quando ativa, os alertas de cartas de
  atualização deixam de ser gerados no modo manual. A carta continua a ser gerada manualmente.
- **Renovação automática**: só muda o texto do alerta de fim de contrato; **não** altera a
  data-fim.
- **Prazo de resposta à carta de revogação**: usa o valor de **Admin → Definições**; se estiver a
  **0**, o alerta e o lembrete correspondentes **não são gerados**.
- **Documentos**: os alertas de cartas só sabem o que foi gerado/registado **na aplicação**. Uma
  carta enviada por fora não é detetada.

### 2.5 Agenda: lembretes automáticos

A agenda (`/scheduler`) recebe automaticamente **lembretes `[PMFL]`** com hora (a partir das
09:00), calculados a partir dos prazos de **Admin → Definições → Geral → Prazos e valores**:

- **Enviar carta de atualização de renda** — anuidade do contrato menos `PrazoEnvioCartaAumento`.
- **Atualização de renda (nova renda em vigor)** — data da anuidade.
- **Rever termo do contrato** — data-fim menos `PrazoEnvioCartaRevogacao` (nunca a data de fim).
- **Prazo de resposta** e **Resposta em falta** — só para cartas efetivamente enviadas
  (revogação/atraso), usando o respetivo `PrazoRespostaCarta*`; há um novo registo quando a
  resposta não chega.
- **Carta de atualização de renda enviada** — data do documento registado no inquilino.
- **Renda a vencer** — data de pagamento nos próximos 10 dias.

Os lembretes são criados no arranque da API e ao abrir o sino/notificações; não são duplicados
(não recria o mesmo assunto no mesmo dia) e não são apagados automaticamente. Pode eliminá-los na
agenda como qualquer outro evento.

---

## 3. Contratos: renovação, termo e dívida

### 3.1 Registar um contrato: Novo ou Existente

Em **Arrendamentos** há dois botões:

- **Novo** — contrato que começa agora. A aplicação cria o arrendamento e gera os movimentos
  iniciais de renda e caução; o saldo corrente do inquilino é atualizado com esses pagamentos.
- **Existente** — contrato já assinado ou em curso que ainda não está na aplicação. Não cria a renda
  nem a caução iniciais: regista o contrato e o saldo à data do último pagamento. Indique a data do
  último pagamento (a partir do 1.º dia do mês de há dois meses) e marque **Pagamentos em dia** ou
  confirme o valor **Em dívida**.

> ⚠️ **Existente** não serve para contratos novos: se usar este fluxo, a renda e a caução iniciais não
> são criadas e o valor em dívida fica apenas registado na conta corrente do inquilino, sem os
> movimentos iniciais.
>
> ⚠️ Nos dois casos a fração não pode ter outro arrendamento ativo registado. No fim, a aplicação
> pergunta se quer **Emitir contrato**; no fluxo **Existente** isso serve para anexar o documento já
> assinado.

### 3.2 Renovação, termo e dívida

- A **renovação automática** é apenas um aviso para confirmar o termo. Para alterar a data-fim, use
  **Estender o prazo do contrato**.
- **Fiador opcional:** se o contrato não tiver fiador, o bloco do terceiro outorgante (título,
  identificação, cláusula, declaração e assinatura) é omitido no documento gerado. Com fiador, o
  bloco é mantido e o NIF do fiador é preenchido.
- **Terminar contrato** não é apagar: o contrato passa para **Histórico**, a fração é libertada e o
  inquilino é arquivado. Nada é eliminado.
- **Rendas em dívida não impedem** terminar o contrato, mas geram o alerta **Contrato terminado com
  dívida**.
- O fiador só é arquivado se não estiver noutro contrato ativo.
- Não é possível arquivar um inquilino com contrato ativo: termine primeiro o contrato.
- Na lista de **Inquilinos**, o filtro **Ativos** (por omissão) esconde os arquivados; use **Todos**
  para os ver. No separador de fiadores do inquilino, cada linha mostra **Arquivar** ou **Reativar**
  conforme o estado.
- Um inquilino ou fiador arquivado pode ser **reativado** no filtro **Todos** (ícone de reativação).
  Voltar a arquivar um registo já arquivado mostra apenas um aviso, sem alterar dados.

### 3.3 Retirar uma fração do património

Em **Imóveis**, a fração tem a ação **Retirar do património** (venda, doação, permuta ou outra
transmissão). A operação **não apaga nada**: a fração fica em histórico, apenas de leitura, e o
imóvel só desaparece do filtro normal quando não tiver outras frações ativas.

- A fração apresenta o estado **Vendida**, **Doada**, **Permutada** ou **Transferida**, conforme o
  motivo escolhido.
- Só é permitido retirar sem contrato ativo, sem rendas em dívida e sem lote de rendas por
  confirmar. Termine o contrato e regularize os valores primeiro.
- As cartas e comunicações legais são tratadas fora da aplicação; a confirmação apenas pede
  que assuma essa responsabilidade.
- Contratos, inquilinos, fiadores, pagamentos, despesas, documentos, imagens, seguros e
  condomínios mantêm-se na base de dados. Os pagamentos de renda continuam nas estatísticas.
- A fração fora do património não pode ser reativada, editada, apagada, nem receber novos
  contratos ou pagamentos.
- O filtro **Alugados** mostra os imóveis com frações alugadas; **Mostrar todos** inclui imóveis
  vagos, sem frações e históricos.
- Em **Pagamentos**, o filtro **Atuais / Histórico** separa os pagamentos de frações fora do
  património, que ficam apenas de leitura.

---

## 4. Aumento de rendas

Existem dois caminhos:

1. **Manual, por inquilino:** em **Arrendamentos**, selecione o contrato e use **Atualizar valor da
   renda**. No diálogo escolha o **ano do coeficiente** (por omissão, o ano corrente); o valor é
   `renda × coeficiente`, arredondado ao cêntimo. O novo valor passa a ser usado no processamento seguinte.
2. **Por carta, para o ano:** em **Arrendamentos → Atualização de rendas**
   (`/updaterentsletter`), a aplicação gera as cartas para os contratos elegíveis.

> ℹ️ A carta anual usa o **coeficiente do ano** definido em **Coeficientes**
> (`/updatecoefficients`). O coeficiente é introduzido manualmente.
>
> ℹ️ A carta do inquilino emitida a partir de **Arrendamentos** usa o aumento manual mais recente e o
> respetivo **ano de referência**; o aviso "já atualizado" é verificado por esse ano.
>
> ℹ️ A carta só é gerada para contratos com pelo menos **um ano** de vigência. Se as cartas do ano
> já foram emitidas, a aplicação bloqueia uma segunda emissão.
>
> ℹ️ A janela válida para enviar a carta de atualização vai de `Data_Fim - PrazoEnvioCartaAumento`
> até `Data_Fim`. Fora dela há um aviso, mas não um bloqueio.
>
> ⚠️ A opção **Cartas de aumento automáticas** não gera cartas sozinha: controla os alertas e a
> visibilidade do botão. A emissão continua a ser uma ação do utilizador.

> ℹ️ A portaria, a regra e o modelo de carta usados no aumento devem ficar na biblioteca de
> referência do senhorio: **Documentação** (`/documentos`). Cole o URL da portaria ou carregue o PDF
> em **Outros → Regras e regulamentações** e o ícone de PDF abre a página ou o ficheiro quando precisar.
> Veja [secção 10.3 do manual](Help.md#103-documentos).

---

## 5. Onde consultar os valores

- **Pagamentos → Manutenção** (`/recebimentos/manutencao`): a lista de rendas e outros
  recebimentos, com **Valor previsto**, **Valor recebido**, **Valor em falta** e **Estado**. É a
  vista mais fiável para saber o que está pago e o que está em dívida.
- **Dashboard de pagamentos** (`/payments/dashboard`): totais por período, **valor líquido** e
  **IRS retido**.
- **Ficha do inquilino**: saldo corrente, conta corrente e documentos.
- **Documentação** (`/documentos`): biblioteca de referência com portarias, regras de IRS/IMI, modelos de cartas e cadernetas; os links externos abrem num separador e os PDF locais no visualizador ([secção 10.3 do manual](Help.md#103-documentos)).
- **Dashboard inicial** (`/`): resumo geral e alertas.

> ⚠️ A página antiga **Saldo corrente do inquilino** (`/saldocorrenteinquilino`) está incompleta
> nesta versão e não deve ser usada para decidir se uma renda está paga. Use a grelha de
> **Pagamentos → Manutenção**.

> ℹ️ A aplicação registra **recebimentos internos**. Não faz reconciliação bancária nem substitui
> extratos, faturas ou recibos oficiais.

---

## 6. Backups e logs

- **Backup da base de dados** (`/BackupDatabase`): cria uma cópia da base de dados.
- **Backup de ficheiros/uploads** (`/backupuploads/1`): cria uma cópia das pastas de ficheiros
  carregados.
- **Logs da aplicação** (`/admin/viewapplogs`) e **informação de logins** (`/admin/logininfo`).

> ⚠️ A aplicação **não tem restauro de backups na interface**. O restauro é uma operação do
> administrador, diretamente no servidor. Teste periodicamente que os backups são restauráveis e
> guarde cópias fora do servidor.
>
> ⚠️ Nunca execute os scripts SQL do repositório na base de dados de produção.

---

## 7. Perguntas rápidas

**Processei o mês errado. Posso anular?**
Não há anulação na interface. Corrija as linhas uma a uma ou peça ao administrador para reverter o
processamento na base de dados. O mês não pode ser processado outra vez enquanto o registo de
processamento existir.

**O inquilino não pagou. Apago a renda?**
Não é um apagamento: o caixote do lixo marca a renda como **não paga**, mantém a dívida e atualiza a
conta corrente. Na confirmação do lote também pode indicar **0** no valor pago.

**O inquilino pagou parte. Crio outra renda?**
Não. Edite a linha existente e indique o total pago até à data, ou use **Acertar** quando receber o
resto.

**O que faz exatamente o botão “Acertar”?**
Regista o valor total em falta como recebido, passa a linha a **Pago**, atualiza o saldo do
inquilino e fecha as cartas de aviso daquele mês. Não deve ser usado numa renda já paga.

**Corrigi o problema mas o alerta continua. Porquê?**
Os alertas não desaparecem sozinhos. Depois de resolver, abra o alerta e clique **Concluir**. Se
concluiu sem resolver, use **Reabrir**.

**Porque é que a renda aparece com data do dia 1?**
O processamento usa o dia 1 do mês escolhido, independentemente do dia de pagamento do contrato.

**Porque é que o primeiro mês do contrato não foi gerado?**
Os contratos começam no dia 1, por isso o mês de início deve entrar no lote desse mês. Se não entrou,
confirme que o contrato estava ativo, que a renda da fração estava preenchida e que o lote foi
processado para esse mês (e não apenas para o seguinte).

**Posso processar dois meses de uma vez?**
Não. Só o mês corrente ou o seguinte, e nunca um mês já processado.

**Alterei a taxa de IRS. Os meses anteriores mudam?**
Não. A taxa e o valor líquido ficam gravados no momento de cada processamento.

## 8. Documentos: idioma e traduções de cortesia

- Os contratos e cartas **emitidos** são sempre em **português** — é a versão que prevalece. O idioma da
  interface (barra superior) só muda os menus e os textos do ecrã; não altera os documentos gerados.
- Os valores são sempre em **euros** (`€`), em qualquer idioma. A cultura ativa muda apenas os
  separadores, as casas decimais e a ordem dos símbolos.
- Em **Cartas Modelo** (`/LetterTemplates`) existe o seletor **Idioma do documento** (PT/EN/ES/FR),
  independente do idioma da interface. É útil para consultar ou editar uma tradução.
- As versões **EN/ES/FR** são **traduções de cortesia**: a pré-visualização e o PDF descarregado levam
  marca de água e rodapé a dizer que a versão portuguesa prevalece. A versão **PT não tem marca**.
- Uma tradução de cortesia **não substitui** o contrato português para assinatura. Se precisar de um
  documento para assinar/enviar, emita-o em português.
- Não é preciso mudar o idioma da aplicação para emitir documentos em português: a emissão já é sempre
  em PT.

## 9. Litígios: dossier e fecho

- **O que é**: cada litígio é um dossier da **fração + inquilino** (não do contrato). Um dossier já existente não desaparece quando o contrato passa para **Histórico**: fica em **Litígios** para consulta (e edição, se ainda estiver aberto). Não é possível criar um dossier a partir de um contrato em Histórico — **Novo litígio** exige fração alugada com contrato ativo. A referência `LIT-AAAA-NNN` é gerada automaticamente.
- **Quando abrir**: só quando a situação não se resolve a bem — rendas em atraso sem acordo, incumprimento de obras ou recusa em libertar a fração no fim do contrato após a carta de revogação. Um acordo de pagamento em prestações acompanha-se em **Pagamentos → Manutenção** (pagamentos parciais), sem dossier. Se o dossier for aberto e depois houver acordo, fecha-se como **Resolvido — Situação mantém-se (alugada)**. A aplicação não regista quem ganhou ou perdeu: use o motivo e as notas para o desfecho; as cartas e os alertas não abrem dossiers automaticamente.
- **Abrir**: em **Litígios** (`/litigios`), **Novo litígio**. Escolha primeiro o **imóvel** (só imóveis ativos com frações alugadas) e depois a **fração alugada** desse imóvel; o **inquilino** é apenas informativo e vem do contrato ativo da fração. A categoria é obrigatória (pode criar/desativar categorias em **Categorias**). Só se criam litígios para frações alugadas (contrato ativo); situações posteriores ao fim do contrato não são tratadas na aplicação.
- **Um aberto por fração + inquilino**: se já existir um dossier aberto para a mesma fração e inquilino, o pedido é recusado — acrescente o novo motivo como acontecimento no dossier existente. Dossiers de outros inquilinos ou já fechados não impedem novos.
- **Porque a fração fica bloqueada**: enquanto o inquilino/contrato atual tiver um dossier aberto, a fração aparece **Em litígio** e não pode ser editada nem eliminada. Rendas, pagamentos e recibos continuam normais. Um dossier de um inquilino antigo não bloqueia a fração.
- **Estados**: **Aberto**, **Em negociação**, **Em tratamento**, **Em fase judicial**, com passagem livre entre estes quatro. O fecho faz-se com **Resolver litígio** para **Resolvido** ou **Sem resolução**; não há reabertura.
- **Fechar**: a data de fecho tem de ser entre o início do dossier (e o último acontecimento não anulado) e hoje. Em **Resolvido**, escolha **Situação mantém-se (alugada)** ou **Fração ficou livre** — a segunda opção termina o contrato pelo fluxo normal de fim de contrato (liberta a fração e arquiva o inquilino). O resultado descreve o destino da fração, não quem ganhou: use **Situação mantém-se (alugada)** também quando o inquilino regularizou ou aceitou o acordo. Registe as **notas de fecho**.
- **Acontecimentos**: **Nota**, **Comunicação**, **Tribunal**, **Pagamento**, **Outro**. Nunca são apagados; se um registo estiver errado, use **Anular** e escreva o motivo. Um acontecimento anulado fica visível, mas não conta para as regras de datas.
- **Ações**: pequenas tarefas do dossier (ex.: "enviar carta registada"), com data limite opcional e **Acontecimento associado (opcional)**. Essa lista mostra os acontecimentos do próprio dossier ainda não anulados (`data - descrição`); se ainda não houver acontecimentos, aparece apenas **Sem acontecimento associado** com a indicação para criar primeiro um acontecimento em **Acontecimentos**. Escolha **Sem acontecimento associado** para remover a ligação; se o acontecimento associado for anulado, continua visível marcado como **(anulado)**. Conclua ou cancele as ações; as pendentes em atraso aparecem no dashboard e o dossier não fecha com ações pendentes.
- **Documentos**: clique em **Anexar documento**, indique uma descrição (opcional) e escolha o ficheiro (até 20 MB por ficheiro; PDF, Word, Excel, texto, imagens, `.msg`/`.eml`, `.zip`); o envio é imediato. Evite repetir nomes no mesmo dossier. Os PDFs abrem no visualizador da aplicação; ao apagar, o ficheiro também é removido.
- **Categorias**: geridas em **Categorias**; uma categoria inativa deixa de aparecer em novos dossiers mas mantém-se nos existentes e não pode ser desativada enquanto estiver em uso.
- **Cartas do arrendamento**: o detalhe do dossier mostra as cartas de atraso de renda e de revogação (envio/resposta) registadas no contrato; o aviso no topo da página recorda que fazem parte do processo.
- Em dossiers existentes, **Editar litígio** permite alterar categoria, motivo, notas, estado, fração e arrendamento (o arrendamento tem de pertencer à fração escolhida).
- **Depois do fecho**: tudo fica apenas de leitura — dados, acontecimentos, ações e documentos.
- **Exportar PDF**: no detalhe do dossier, **Exportar PDF** gera o dossier completo em PDF — identificação, ações, acontecimentos (por ordem cronológica), documentos anexados e cartas do arrendamento — no idioma da interface, com pré-visualização para descarregar ou imprimir. Os documentos são apenas listados; os ficheiros não são incorporados.
- **Onde consultar**: o histórico do inquilino tem o separador **Litígios** (grelha de inquilinos); na grelha de frações, o botão **Em litígio** abre `/litigios?fracaoId=...`. A lista mostra o filtro ativo e **Mostrar todos** limpa-o.
- **Fora do âmbito**: a Fase A não calcula valores em dívida, não gera cartas nem notificações automáticas e não substitui apoio jurídico.

**Fluxo completo (do início ao fecho):**

1. **Abrir** em **Novo litígio** (imóvel → fração alugada → categoria, motivo e data de início).
2. **Registar acontecimentos** em **Acontecimentos** (Nota, Comunicação, Tribunal, Pagamento ou Outro); erros corrigem-se com **Anular** e motivo (nunca se apaga o registo).
3. **Criar ações** em **Ações** (tarefas/prazos), opcionalmente associando cada uma a um acontecimento; concluir ou cancelar quando terminar.
4. **Anexar documentos** em **Anexar documento** (até 20 MB por ficheiro); os PDFs abrem no visualizador da aplicação e apagar remove registo e ficheiro.
5. **Atualizar o estado** entre **Aberto**, **Em negociação**, **Em tratamento** e **Em fase judicial**.
6. **Resolver litígio**: escolher **Resolvido** (resultado **Situação mantém-se (alugada)** ou **Fração ficou livre**) ou **Sem resolução**, indicar data de fecho e notas; **Fração ficou livre** termina o contrato no mesmo passo.
7. **Exportar PDF** quando necessário; depois do fecho o dossier fica apenas de leitura.

---

## 10. Relatórios e exportação contabilística

Estes ecrãs servem para acompanhar a carteira, fechar o mês com o contabilista sem reintroduzir dados e registar a evolução do valor das frações. O guia completo (objetivo, passos, ficheiros e limites) está em `docs/RELATORIOS.md`.

- **Exportação para contabilidade** (`/relatorios/exportacao-contabilidade`) — **quando usar:** entrega mensal ao contabilista ou importação no software contabilístico. **Como usar:** escolha/crie um perfil e preencha os campos obrigatórios; no **mapeamento contabilístico** associe rendas, tipos de recebimento e categorias/tipos de despesa a uma conta destino e **guarde o perfil**. Defina o período e inclua rendas e/ou despesas; **Pré-visualize** (origens sem mapeamento e diferenças entre totais do ficheiro e da aplicação bloqueiam a exportação; alterar o perfil ou o período obriga a nova pré-visualização; reexportar o mesmo perfil/período pede confirmação) e só depois **Exporte CSV/XLSX**. O histórico regista cada lote. Só entram movimentos com valor diferente de zero; as despesas são globais (sem centro de custo por fração) e a aplicação não substitui a contabilidade nem a faturação certificada.
- **Rent roll** (`/relatorios/rent-roll`) — **quando usar:** rever contratos ativos, renovações, passagem de pasta ou conferir com o contabilista. **Como usar:** consultar a grelha (fração, localização, inquilino, NIF, contacto, renda, caução, datas, estado do pagamento, último aumento) e exportar CSV, Excel ou PDF.
- **Mapa anual** (`/relatorios/mapa-anual`) — **quando usar:** fecho de ano e conferência de rendimentos/despesas por mês. **Como usar:** escolher o ano; ver rendimentos por fração, despesas por categoria e totais por mês; exportar CSV (tudo num ficheiro) ou Excel/PDF por grelha.
- **Avaliações** (`/relatorios/avaliacoes`) — **quando usar:** acompanhar a valorização e atualizar o valor atual usado em IMI/VPT e seguros. **Como usar:** filtrar por fração (todas são mostradas com o estado), **Nova avaliação** só para frações ativas e não alienadas, editar/apagar na coluna **Ações**, exportar CSV/Excel/PDF. Uma avaliação mais recente atualiza o valor atual da fração; corrigir/apagar a que definia o valor passa a aplicar a anterior, se existir.
- **Início — Resumo da carteira** — **quando usar:** leitura rápida no ano selecionado. Mostra ocupação, antiguidade da dívida, maiores dívidas, próximos vencimentos (10 dias), contratos a terminar (90 dias) e fluxo mensal recebido vs despesas.

---

## 11. Proprietário: remetente das cartas e outorgante do contrato

O **Proprietário** (`/ProprietarioPage`; `/Proprietario` redireciona) é o **senhorio único** — o utilizador real da aplicação. É a pessoa proprietária dos imóveis, o remetente de todas as cartas e o primeiro outorgante dos contratos. **Numa instalação nova, é o primeiro passo:** enquanto faltarem o nome, a morada ou o código postal, o botão **Novo** em **Arrendamentos** fica bloqueado.

- **O que preencher:** **Nome**, **Morada** (até 60 caracteres), **Código postal** (texto livre; pode incluir a localidade, ex.: `2870-348 Montijo`; o formato não é validado), **Naturalidade**, **Data de nascimento** (anterior a hoje), **Estado civil**, **Nº de identificação**, **Validade** do documento e **NIF** (9 dígitos válidos) são obrigatórios. **Contacto** (até 20), **e-mail** (até 128) e **IBAN** são opcionais; se preencher o IBAN, este é validado (formato e dígito de controlo).
- **Onde entra nos documentos:** o bloco do remetente das cartas usa `NomeSenhorio`, `MoradaSenhorio` e `CodigoPostalSenhorio`; o contrato usa os dados do proprietário como primeiro outorgante. O código postal é impresso exatamente como foi introduzido (incluindo a localidade, se a escrever) — o risco do formato é assumido pelo utilizador. Se alterar a morada ou o código postal, as cartas seguintes já saem com os dados novos (as cartas já emitidas não são alteradas).
- **Gravar:** **Guardar** valida os campos; se estiverem corretos, mostra um resumo dos dados a criar/alterar e só grava depois de confirmar (**Sim**). Se algo estiver em falta ou inválido, abre uma janela de validação — o diálogo não fecha e os dados não são gravados. Depois de gravar com sucesso, regressa às **Definições** (`/admin/appsettings`).
- **Um só registo:** existe apenas um Proprietário. Não crie um segundo nem apague duplicados na base de dados sem confirmar primeiro.
