# Manual de Utilização — Property Manager

> Guia prático da aplicação **Property Manager**: imóveis, frações, inquilinos, contratos de arrendamento, rendas, pagamentos, despesas, documentos, mensagens, agenda e administração.
>
> Destina-se ao único utilizador da aplicação. Não são necessários conhecimentos de programação.
>
> 💡 Este manual está disponível **dentro da aplicação**: clique no botão `?` na **barra superior** para o abrir num diálogo, sem perder a página onde está.
>
> 💡 O botão com o **ícone de livro**, ao lado do `?`, abre o **Guia de operações do dia a dia** — um complemento mais curto, focado em rendas não pagas/parciais e no funcionamento dos alertas.

---

## Índice

- [Âmbito e limites (Portugal)](#âmbito-e-limites-portugal)
- [1. Primeiros passos](#1-primeiros-passos)
- [2. Visão geral e navegação](#2-visão-geral-e-navegação)
- [3. Dashboard](#3-dashboard)
- [4. Imóveis](#4-imóveis)
- [5. Frações](#5-frações)
- [6. Inquilinos](#6-inquilinos)
- [7. Arrendamentos](#7-arrendamentos)
  - [7.6 Litígios (dossier)](#76-litígios-dossier)
- [8. Rendas e pagamentos](#8-rendas-e-pagamentos)
- [9. Despesas](#9-despesas)
- [10. Contactos, proprietário e documentos](#10-contactos-proprietário-e-documentos)
- [11. Mensagens, notificações e agenda](#11-mensagens-notificações-e-agenda)
- [12. Modelos de cartas](#12-modelos-de-cartas)
- [13. Calculadoras e mapas](#13-calculadoras-e-mapas)
- [14. Administração](#14-administração)
- [15. Resolução de problemas](#15-resolução-de-problemas)
- [16. Perguntas frequentes](#16-perguntas-frequentes)
- [Apêndice A — Rotas principais](#apêndice-a--rotas-principais)

---

## Âmbito e limites (Portugal)

> **A aplicação é para Portugal.** A interface e os modelos estão em quatro idiomas, mas as regras fiscais, registrais e os coeficientes são portugueses. Traduzir a interface ou um modelo não altera a jurisdição.

- **Não substitui aconselhamento profissional.** Confirme valores, prazos e obrigações com contabilista, advogado, Autoridade Tributária, câmara municipal ou Conservatória do Registo Predial.
- **Moeda.** Os valores são sempre em euros, independentemente do idioma: o símbolo é `€` e os separadores/ordem acompanham a cultura ativa.
- **IMI e VPT são estimativas.** O VPT oficial está na Caderneta Predial; o IMI depende do coeficiente municipal e pode ter isenções/reduções que a aplicação não aplica. O coeficiente é atualizado manualmente.
- **IRS e rendimentos.** A taxa é configurável e não distingue residente/não residente; não substitui declarações. Os limites mínimos de IRS anual/vencimento usados pela aplicação são configuráveis pela instalação, devem ser revistos anualmente e não são valores legais permanentes.
- **Coeficientes de renda e cartas.** O coeficiente anual é introduzido manualmente; prazos de cartas e regras de renovação/revogação são configuráveis, mas não validam juridicamente o ato.
- **Dados portugueses.** O NIF português é validado; um NIF estrangeiro pode ser rejeitado. Caderneta Predial/Matriz, certificado energético, inspeção de gás, licença e seguro são registos informativos — confirme a validade legal.
- **A aplicação não faz tudo.** Não emite faturas certificadas/recibos eletrónicos/e-fatura/SAF-T, não comunica contratos à Autoridade Tributária, não submete IMI/IRS e não conduz cobrança coerciva ou despejo. Os recebimentos são registos internos.
- **Dados pessoais.** A aplicação guarda NIF, identificação, rendimentos e documentos; os backups contêm dados pessoais. Restrinja o acesso, defina retenção e lembre-se de que arquivar não apaga.

> Estas limitações aplicam-se em especial às secções 5 (frações), 6 (inquilinos), 7 (arrendamentos), 12 (modelos de cartas), 13 (calculadoras) e 14.2 (backups).

---

## 1. Primeiros passos

### 1.1 Entrar na aplicação

1. Abra o endereço da aplicação no browser.
2. Introduza o **email** e a **palavra passe** da sua conta.
3. Clique em **Entrar**.
4. Se ainda não tem conta, use a ligação de **registo** no ecrã de autenticação (em algumas instalações a conta é criada pelo administrador).

### 1.2 Escolher o idioma

1. Na barra superior, utilize o **seletor de idioma**.
2. Escolha entre **Português**, **Inglês**, **Espanhol** e **Francês**.
3. A escolha é guardada nas definições da aplicação e recarrega a interface.

> 💡 O conteúdo que introduziu (nomes, moradas, descrições) **não é traduzido** — apenas a interface. Pode ter a interface em inglês e os dados em português.
>
> 📄 **Idioma da interface ≠ idioma dos documentos.** Os contratos e cartas emitidos são sempre em **português**, que é a versão que prevalece. O idioma da interface só muda os menus e os textos do ecrã. Em **Cartas Modelo** pode consultar cada modelo em PT/EN/ES/FR; as versões traduzidas aparecem marcadas como **tradução de cortesia** (marca de água e rodapé) e não substituem a versão portuguesa.

### 1.3 Configurar o Proprietário (senhorio)

O **Proprietário** é o senhorio único — o utilizador real da aplicação. É a pessoa proprietária dos imóveis, o **remetente** de todas as cartas e o **primeiro outorgante** dos contratos. Numa instalação nova, comece por aqui: enquanto faltarem o nome, a morada ou o código postal, a criação de arrendamentos fica bloqueada.

1. No menu lateral, abra **Proprietário** (`/ProprietarioPage`).
2. Preencha os dados pessoais: **Nome**, **Morada**, **Código postal** (texto livre, ex.: `2870-348 Montijo`), **Naturalidade**, **Data de nascimento**, **Estado civil**, **Nº de identificação**, **Validade**, **NIF** e, se aplicável, **IBAN**, **Contacto** e **e-mail**.
3. Clique em **Guardar**. Se os campos estiverem válidos, é pedida a confirmação dos dados (criação/alteração); **Sim** grava, **Não** volta ao formulário.
4. Se algum campo estiver em falta ou inválido, aparece uma janela de validação com os erros; corrija os campos indicados e volte a guardar.
5. Quando a gravação termina bem, regressa às **Definições** (`/admin/appsettings`).

> 💡 Existe apenas **um** registo de Proprietário. Não crie um segundo: estes dados são o remetente de todas as cartas (`NomeSenhorio`, `MoradaSenhorio`, `CodigoPostalSenhorio`) e o outorgante do contrato.

### 1.4 Criar o primeiro imóvel

1. No menu lateral, abra **Imóveis** (`/imoveis`).
2. Clique em **Novo** (botão verde com `+`).
3. Preencha os dados de identificação e a **morada** do imóvel.
4. Clique em **Guardar**.

### 1.5 Criar a primeira fração

1. Abra **Imóveis** e selecione o imóvel pretendido.
2. Adicione uma **fração** (unidade) — por exemplo um apartamento ou uma loja.
3. Preencha a identificação da fração, a **renda**, o **tipo** e a **situação**.
4. Pode carregar **imagens** da fração na área de gestão de imagens (`/fracoes/imagesmanager`).

### 1.6 Criar o primeiro inquilino

1. No menu lateral, abra **Inquilinos** (`/inquilinos`).
2. Clique em **Novo** e preencha os dados pessoais e de contacto.
3. Se aplicável, associe um **fiador**.
4. Guarde.

### 1.7 Criar o primeiro arrendamento

1. Abra **Arrendamentos** (`/arrendamentos`).
2. Clique em **Novo**.
3. Associe a **fração** e o **inquilino**, indique a data de início, o prazo e o valor da renda.
4. Guarde. A partir daqui poderá gerar o contrato e as cartas relacionadas.

### 1.8 Tabela «quero fazer X → vou a Y»

| Quero… | Vou a… | Rota |
|---|---|---|
| Ver o resumo geral | Início | `/` |
| Configurar os dados do senhorio | Proprietário | `/ProprietarioPage` |
| Gerir imóveis | Imóveis | `/imoveis` |
| Gerir frações e imagens | Imóveis → fração | `/fracoes/viewunits` |
| Gerir inquilinos | Inquilinos | `/inquilinos` |
| Gerir contratos | Arrendamentos | `/arrendamentos` |
| Processar rendas mensais | Pagamentos → Processar rendas | `/monthlyrentprocessing` |
| Lançar recebimentos | Pagamentos → Manutenção | `/recebimentos/manutencao` |
| Gerir despesas | Despesas → Manutenção | `/despesas/manutencao` |
| Editar cartas | Administration → Modelos de cartas | `/LetterTemplates` |
| Ver notificações | Sino na barra superior | `/notifications` |
| Abrir a agenda | Agenda | `/scheduler` |
| Definições e backups | Manutenção | `/admin/appsettings` |

---

## 2. Visão geral e navegação

### 2.1 Barra superior

Contém:

- O botão de **abrir/fechar menu lateral**.
- O nome da aplicação.
- O botão de **ajuda** (`?`) — abre este manual sem sair da página.
- O botão com **ícone de livro** — abre o **Guia de operações** (rendas não pagas, pagamentos
  parciais e alertas).
- O **sino de notificações**.
- O **seletor de idioma**.
- O **nome de utilizador** (ligação para gerir a conta).
- O botão de **tema claro/escuro**.
- A opção de **terminar sessão**.

### 2.2 Menu lateral

O menu está organizado em grupos:

- **Geral** — Início, Imóveis, Inquilinos, Arrendamentos, Despesas, Pagamentos, Calculadoras, Contactos, Documentos, Mensagens e Agenda.
- **Administração/manutenção** — Logs, Definições, Backup da base de dados e Backup de ficheiros.

Os grupos com filhos expandem/recolhem ao clicar. O item ativo fica realçado.

### 2.3 Grelhas

Quase todas as listagens usam uma grelha com barra de ferramentas. As operações mais comuns são:

| Ação | Como |
|---|---|
| Pesquisar | Caixa de pesquisa na barra da grelha |
| Ordenar | Clicar no cabeçalho da coluna |
| Exportar | `PdfExport` ou `ExcelExport` na barra de ferramentas |
| Expandir/recolher linhas | Botões de expandir/recolher na barra |
| Criar | Botão **Novo** |
| Editar / apagar | Botões na linha ou menu de contexto |

> 💡 Em algumas grelhas, o botão direito do rato abre um **menu de contexto** com ações rápidas (cartas de atraso, atualização de renda, etc.).

---

## 3. Dashboard

A página inicial (`/`) apresenta os indicadores gerais da aplicação: resumo de imóveis, inquilinos, arrendamentos, rendas e despesas, bem como alertas e atividade recente.

- Use os cartões para saltar para a área correspondente.
- Se um número estiver desatualizado, recarregue a página (F5).
- Os **alertas** do dashboard são os mesmos do sino de notificações — não são avisos diferentes por página.

---

## 4. Imóveis

Página: **Imóveis** (`/imoveis`). Existe também uma vista alternativa em `/properties`.

### 4.1 O que é um imóvel

O **imóvel** é o nível superior: um prédio, uma moradia ou um conjunto. Dentro dele ficam as **frações** (unidades).

### 4.2 Criar e editar

1. Clique em **Novo**.
2. Preencha a identificação e a morada.
3. Guarde.
4. Para alterar, use o botão de edição na linha da grelha.

### 4.3 Exportar e pesquisar

A grelha permite pesquisar, ordenar e exportar a listagem a PDF. Ao selecionar um imóvel, **Exportar PDF** gera o **Resumo do Imóvel**: o cabeçalho com fotografia e dados do imóvel, seguido de uma ficha por fração atual (não alienada) com tipo, tipologia, andar/lado, renda, áreas, casas de banho, comodidades assinaladas, certificação energética, conservação, artigo matricial, licença de habitação e observações. As frações alienadas não são incluídas.

---

## 5. Frações

Páginas: **Frações** (`/fracoes/viewunits`) e **Gestor de imagens** (`/fracoes/imagesmanager`).

### 5.1 O que é uma fração

Uma **fração** é uma unidade dentro do imóvel — por exemplo um apartamento, uma loja ou uma garagem. É à fração que se associa o **arrendamento** e a **renda**.

### 5.2 Dados principais

- Identificação e descrição.
- **Tipo de fração** e **situação** (por exemplo, disponível ou arrendada).
- **Renda** e **valor de IMI**.
- **Seguro** associado.
- **Ativa / inativa**.

> 💡 Ao desmarcar **Ativa**, a **situação** passa automaticamente a **Reservada**: uma fração inativa não pode continuar «Alugada». Ao reativar a fração, a situação passa a **Livre**.

### 5.3 Imagens

1. Abra o gestor de imagens (`/fracoes/imagesmanager`).
2. Selecione a fração.
3. Carregue uma ou mais imagens.
4. Confirme o carregamento; as imagens ficam disponíveis na vista da fração.

> 💡 Se o carregamento falhar com `Access to the path ... is denied`, a pasta de uploads do servidor não tem permissões de escrita — peça ao administrador para aplicar as permissões corretas no IIS.

---

## 6. Inquilinos

Página: **Inquilinos** (`/inquilinos`).

### 6.1 Criar um inquilino

1. Clique em **Novo**.
2. Preencha o **nome**, os **contactos** e os dados de identificação.
3. Se existir, associe um **fiador**.
4. Guarde.

### 6.2 A ficha do inquilino

A ficha reúne:

- Dados pessoais e de contacto.
- **Documentos** carregados (`DocumentosInquilino`).
- **Saldo corrente** (`SaldoCorrenteInquilino`) — o que está em dívida ou a crédito.
- Contratos associados.

### 6.3 Atualizar o valor da renda

Existem duas formas:

- **Manual**: em **Arrendamentos**, selecione o contrato e escolha **Atualizar valor da renda** na barra de ferramentas (abre `/updaterentvalue/{id}` para o inquilino do contrato). No diálogo pode escolher o **ano do coeficiente**; o novo valor é `renda × coeficiente`, arredondado ao cêntimo.
- **Por carta**: melalui **Arrendamentos → Atualização de rendas** (`/updaterentsletter`).

> ℹ️ A carta de atualização de rendas gerada a partir de **Arrendamentos** usa o aumento manual mais recente do inquilino e o coeficiente do respetivo **ano de referência**. A janela válida vai de `Data_Fim - PrazoEnvioCartaAumento` até `Data_Fim` (inclusive); fora dela aparece um aviso não bloqueante. Prazo `0` desativa o aviso.

### 6.4 Cartas rápidas

O menu de contexto do inquilino permite gerar diretamente:

- **Carta de atraso de pagamento**.
- **Carta de revogação / oposição ao contrato**.
- **Carta de atualização de rendas**.

> ⚠️ Antes de gerar uma carta, confirme que os dados do contrato e do inquilino estão corretos — a carta usa os valores guardados.

> ℹ️ O contrato gerado usa o **IBAN** do proprietário, a **caução** definida em Definições (renda × meses) e a **validade do certificado energético** (data de emissão da fração + anos configurados).

> ℹ️ Os documentos emitidos são sempre em **português** e usam o modelo `_Portugues`; os valores são sempre em **euros**. O idioma predefinido em **Admin → Definições** só afeta a interface. Para ler um modelo noutro idioma, use **Cartas Modelo → Idioma do documento**: as versões EN/ES/FR são traduções de cortesia, assinaladas com marca de água e rodapé, e a versão portuguesa prevalece. Não é necessário mudar o idioma da aplicação para emitir documentos em português.

### 6.5 Arquivar inquilino ou fiador

- O botão da grelha com o ícone de caixa mudou de **Eliminar** para **Arquivar**. A operação marca `Ativo=0` e anexa uma nota com a data da decisão; não apaga registos.
- Contratos, recibos, documentos, histórico e notificações continuam consultáveis, incluindo os contratos antigos.
- Não é possível arquivar um inquilino ou fiador com contrato ativo: termine primeiro o contrato. O registo mantém-se na grelha com o campo **Ativo** desmarcado.
- A lista de **Inquilinos** mostra apenas os **Ativos** por omissão; use **Todos** para ver os arquivados e **Reativar** (ícone de seta) para os devolver ao estado ativo. Arquivar um registo já arquivado mostra apenas um aviso e não altera dados.

### 6.6 Retirar uma fração do património

Em **Imóveis**, use **Retirar do património** na fração. A fração passa a histórico, apenas de leitura; nada é apagado. Contratos, inquilinos, pagamentos, despesas e documentos mantêm-se, e as rendas recebidas continuam nas estatísticas. Só é possível retirar sem contrato ativo, sem dívida e sem lote temporário. A retirada é definitiva e não pode ser revertida. A grelha de Imóveis mostra todos os imóveis e indica se estão **Ativos** ou em **Histórico** (património); a ocupação é indicada ao nível da fração. As frações fora do património ficam apenas de leitura.

---

## 7. Arrendamentos

Página: **Arrendamentos** (`/arrendamentos`).

### 7.1 O que é um arrendamento

O arrendamento liga um **inquilino** a uma **fração**, com data de início, prazo e valor de renda. A aplicação avisa quando um contrato está próximo do fim ou quando há rendas em atraso.

### 7.2 Criar um contrato

Há dois botões, consoante o contrato já exista ou não:

| Botão | Quando usar | O que a aplicação faz ao gravar |
|---|---|---|
| **Novo** | Contrato que começa agora e ainda não tem histórico na aplicação. | Cria o arrendamento e gera automaticamente a primeira renda e a caução. O saldo corrente do inquilino é atualizado com os pagamentos iniciais. Prazo, renovação automática, comprovativos e caução seguem **Admin → Definições**. |
| **Existente** | Contrato já assinado ou em curso cujo histórico não está registado na aplicação. | Não gera a renda nem a caução iniciais. Pede a **data do último pagamento**, calcula o valor já devido e permite marcar **Pagamentos em dia** ou indicar o valor **Em dívida**; esse valor fica registado na conta corrente do inquilino como saldo à data. |

**Novo**

1. Clique em **Novo**.
2. Selecione a **fração** e o **inquilino**.
3. Indique **data de início**, **prazo** e **valor da renda**.
4. Guarde.

**Existente**

1. Clique em **Existente**.
2. Selecione a **fração** e o **inquilino** e indique a **data de início** real do contrato.
3. Indique a **data do último pagamento** (tem de ser recente: a partir do 1.º dia do mês de há dois meses).
4. Se os pagamentos estiverem em dia, marque **Pagamentos em dia**; caso contrário, confirme o valor **Em dívida**.
5. Guarde.

> ℹ️ No fim, em ambos os casos, a aplicação pergunta se quer **Emitir contrato**. No fluxo **Existente** serve para registar o documento já assinado; o contrato fica registado mesmo que não emita.

> ⚠️ A fração não pode ter outro arrendamento ativo registado. **Existente** não substitui **Novo** para contratos novos: não cria a renda nem a caução iniciais.

> ⚠️ Para criar ou gravar um arrendamento é necessário ter registados proprietário, imóvel, fração e inquilino. Enquanto não existirem, os botões **Novo**, **Existente** e **Gravar** ficam desactivados e é apresentado um aviso.

### 7.3 Ações na grelha

A barra de ferramentas e o menu de contexto permitem:

- **Emitir contrato** — em contratos ativos, gera o contrato e regista o documento; também permite regenerar quando o contrato está marcado como emitido mas não tem documento registado.
- **Ver o contrato** (`Visualizar contrato`).

> ℹ️ A emissão exige que o contrato tenha proprietário, fração e inquilino válidos. Se o contrato tiver fiador, os dados do fiador também têm de ser válidos; se faltar algum dado obrigatório, a aplicação mostra um erro e mantém o contrato como está. Se o contrato não tiver fiador, o bloco do terceiro outorgante é omitido no documento gerado; quando existe, o NIF do fiador é preenchido.

> ℹ️ Enquanto o contrato é gerado, a aplicação bloqueia as ações e indica a fase em curso. No fim mostra sempre o resultado: contrato emitido ou erro. Em caso de erro, a mensagem inclui uma referência (Ref.) para localizar a ocorrência em **Administração → Logs**.
- **Estender o prazo do contrato**.
- **Atualizar o valor da renda** (altera a renda da fração, usada no processamento de rendas).
- **Atualizar rendas** e gerar a carta correspondente.
- Consultar o **saldo corrente do inquilino** na ficha do inquilino.

> Em **Histórico** só fica disponível **Ver o contrato**, e apenas quando o contrato foi emitido; as ações que alteram o contrato exigem um contrato ativo.

### 7.4 Terminar contrato (arquivamento)

1. Na vista **Activos** (predefinida), selecione um contrato ativo.
2. Clique em **Terminar contrato** na barra de ferramentas — o botão só está ativo com um contrato ativo selecionado.
3. Indique a **data de saída**, o **motivo** e, se quiser, **notas**; confirme.
4. O contrato passa para **Histórico**. Em **Todos**, a coluna **Estado** mostra quais os contratos ativos e históricos.

Terminar é uma operação **transacional**: marca a data de saída, liberta a fração, grava o histórico e anexa `Contrato já não está ativo; decisão tomada em <data>` às notas do contrato, do inquilino e do fiador elegível. Nada é apagado — inquilinos, fiadores e contratos continuam consultáveis. O inquilino é arquivado; o fiador só é arquivado se não estiver noutro contrato ativo.

> ⚠️ Existirem rendas em dívida **não impede** o fim do contrato, mas gera um alerta de aviso, com sugestão de regularizar a dívida.

> ℹ️ O diálogo também avisa, sem bloquear, sobre a **carta de revogação**: usa os prazos configurados para o envio e a resposta e pede confirmação quando não há registo de envio, a resposta está atrasada ou a carta foi enviada com pouca antecedência. A data do contrato nunca é alterada automaticamente.

> 💡 `Data_Fim` não é editável no formulário. A **renovação automática** apenas produz um aviso para confirmar o termo; nunca altera a data sem confirmação. Para atualizar o prazo, selecione o contrato em **Arrendamentos** e use **Estender o prazo do contrato** na barra de ferramentas. Cada ação soma o prazo do contrato à `Data_Fim` atual; com prazos vencidos há anos podem ser precisas várias ações.

### 7.5 Coeficientes de atualização

Em **Arrendamentos → Coeficientes** (`/updatecoefficients`) pode gerir os coeficientes usados no cálculo das atualizações anuais de renda.

> ℹ️ O `Ano` tem 4 dígitos e o coeficiente deve estar entre 0 e 10 (até 5 casas decimais); são aceites tanto `.` como `,` como separador decimal. Se a gravação falhar, o toast apresenta o motivo e um ID de correlação — procure esse mesmo ID nos logs da aplicação.

> ℹ️ Em **Atualizar valor da renda** pode escolher o **ano do coeficiente** (por omissão, o ano corrente). O valor proposto é `renda × coeficiente`, arredondado ao cêntimo (ex.: 400 € × 1,0256 = 410,24 €). O aviso "já atualizado" é verificado pelo ano de referência escolhido.

> 💡 Consoante a configuração da instalação, o menu *Arrendamentos* pode aparecer com submenus (Manutenção e Atualização de rendas) em vez de um único item.

### 7.6 Litígios (dossier)

Página: **Litígios** (`/litigios`).

O litígio é um **dossier por fração + inquilino** — não por contrato. Um dossier já existente não desaparece quando o contrato passa para **Histórico**: permanece em **Litígios** para consulta (e para edição, se ainda estiver aberto). **Não é possível criar um dossier novo a partir de um contrato em Histórico** — `Novo litígio` exige uma fração alugada com contrato ativo. Cada dossier tem uma referência automática `LIT-AAAA-NNN`, categoria, motivo, data de início, estado e notas.

Abrir um litígio só quando a situação não se resolve a bem — por exemplo, rendas em atraso sem acordo, incumprimento de obras ou recusa em libertar a fração no fim do contrato após a carta de revogação. Um acordo de pagamento em prestações pode ser acompanhado em **Pagamentos → Manutenção** com pagamentos parciais, sem dossier. Se o dossier for aberto e depois houver acordo, fecha-se como **Resolvido — Situação mantém-se (alugada)**. A aplicação não regista quem ganhou ou perdeu: use o **motivo** e as **notas** para o desfecho. A carta de revogação e os alertas **não abrem dossiers automaticamente**.

1. Em **Litígios**, clique em **Novo litígio**.
2. Escolha o **imóvel** (apenas imóveis ativos com frações alugadas) e depois a **fração alugada** desse imóvel; o **inquilino** é apenas informativo e é preenchido a partir do contrato ativo da fração.
3. Escolha a **categoria** (a lista pode ser gerida em **Categorias**), indique o **motivo** e a **data de início** (não pode ser futura).
4. Guarde.

Regras:

- Só pode existir **um dossier aberto por fração + inquilino**; vários motivos vivem no mesmo dossier. Dossiers de outros inquilinos, de inquilinos antigos ou já fechados podem coexistir.
- A criação de um **novo litígio** está limitada a **frações alugadas** (com contrato ativo); situações posteriores ao fim do contrato não são tratadas nesta aplicação. Dossiers já existentes continuam disponíveis para consulta/edição, mesmo depois de o contrato passar para **Histórico**.
- Enquanto existir um dossier aberto do **inquilino/contrato atual**, a fração fica bloqueada para edição e eliminação (**Em litígio**); rendas, pagamentos e recibos continuam a funcionar. Um dossier de um inquilino antigo **não** bloqueia a fração.
- Os **estados** são: **Aberto**, **Em negociação**, **Em tratamento**, **Em fase judicial** (em curso) e **Resolvido** / **Sem resolução** (fechados). Nos estados em curso pode passar livremente para outro estado em curso.
- O fecho faz-se com **Resolver litígio**: escolha o estado (**Resolvido** ou **Sem resolução**), a data de fecho (entre o início, o último acontecimento não anulado e hoje) e, se aplicável, o resultado: **Situação mantém-se (alugada)** ou **Fração ficou livre** — esta última termina o contrato pelo fluxo normal de fim de contrato. O resultado descreve o destino da fração, não quem ganhou: **Situação mantém-se (alugada)** inclui o acordo com o inquilino e **Fração ficou livre** não exige decisão judicial. Pode escrever **notas de fecho**. Um dossier fechado **não reabre** e fica apenas de leitura.
- **Acontecimentos** (no dossier): tipo **Nota**, **Comunicação**, **Tribunal**, **Pagamento** ou **Outro**, com data (nunca anterior ao início do dossier) e descrição. Podem ser editados enquanto o dossier está aberto, mas **não são apagados**: use **Anular** e indique o motivo; o acontecimento fica registado como anulado.
- **Ações**: tarefas do dossier (ex.: "enviar carta registada"), com descrição, data limite opcional e, opcionalmente, **Acontecimento associado**. Essa lista mostra os acontecimentos do próprio dossier ainda não anulados (formato `data - descrição`); se o dossier ainda não tiver acontecimentos, a lista apresenta apenas **Sem acontecimento associado** e uma indicação para criar primeiro um acontecimento em **Acontecimentos**. Escolha **Sem acontecimento associado** para remover a ligação. Se o acontecimento associado for anulado, continua visível na lista marcado como **(anulado)**. As ações ficam **Pendentes** até serem **Concluídas** ou **Canceladas**; as pendentes com data limite ultrapassada aparecem como **em atraso** e não é possível fechar o dossier enquanto houver ações pendentes.
- **Documentos**: clique em **Anexar documento**, indique uma descrição (opcional) e escolha o ficheiro até **20 MB** (PDF, Word, Excel, texto, imagens, e-mail `.msg`/`.eml` e `.zip`); o envio é imediato. Não pode repetir o nome do ficheiro no mesmo dossier. Os PDFs abrem no visualizador da aplicação; ao apagar um documento, o registo e o ficheiro são removidos.
- **Categorias**: geridas em **Categorias**; uma categoria inativa deixa de aparecer em novos dossiers mas mantém-se nos dossiers existentes e não pode ser desativada enquanto estiver em uso.
- **Cartas do arrendamento**: o detalhe do dossier mostra as cartas de atraso de renda e de revogação (envio e resposta) registadas no contrato; o aviso no topo da página recorda que fazem parte do processo.
- Em dossiers existentes, **Editar litígio** permite alterar categoria, motivo, notas, estado, fração e arrendamento (o arrendamento tem de pertencer à fração escolhida).
- Depois do fecho, dados, acontecimentos, ações e documentos ficam **apenas de leitura**.
- O **dashboard** no topo mostra o número de dossiers por estado e as ações pendentes/em atraso.
- **Exportar PDF**: no detalhe do dossier, o botão **Exportar PDF** gera o dossier completo em PDF (identificação, ações, acontecimentos, documentos e cartas do arrendamento), no idioma da interface, com pré-visualização para descarregar ou imprimir. Os documentos são listados; os ficheiros não são incorporados no PDF.
- No histórico do **inquilino** (grelha de inquilinos, separador **Litígios**) e na **fração** (botão **Em litígio** na grelha de frações) abre a lista já filtrada; use **Mostrar todos** para limpar o filtro.

**Fluxo completo (do início ao fecho):**

1. **Abrir o dossier** em **Novo litígio** (imóvel → fração alugada → categoria, motivo e data de início).
2. **Registar acontecimentos** na secção **Acontecimentos** (Nota, Comunicação, Tribunal, Pagamento ou Outro), com data e descrição; use **Anular** com motivo se precisar de corrigir um registo (nunca é apagado).
3. **Criar ações** na secção **Ações** (tarefas/prazos), opcionalmente associando cada uma a um acontecimento; marque-as como **Concluídas** ou **Canceladas** quando terminar.
4. **Anexar documentos** em **Anexar documento** (até 20 MB por ficheiro); os PDFs abrem no visualizador da aplicação e eliminar um documento remove o registo e o ficheiro.
5. **Atualizar o estado** entre **Aberto**, **Em negociação**, **Em tratamento** e **Em fase judicial** conforme o andamento.
6. **Resolver litígio** quando terminar: escolha **Resolvido** (com resultado **Situação mantém-se (alugada)** ou **Fração ficou livre**) ou **Sem resolução**, indique a data de fecho (não anterior ao início nem ao último acontecimento não anulado, nem futura) e as notas de fecho. Se escolher **Fração ficou livre**, o contrato é terminado no mesmo passo.
7. **Exportar PDF** em qualquer altura (aberto ou fechado) para obter o dossier completo; depois do fecho, o dossier fica apenas de leitura.

---

## 8. Rendas e pagamentos

Páginas: **Pagamentos → Manutenção** (`/recebimentos/manutencao`), **Processar rendas** (`/monthlyrentprocessing`) e **Dashboard de pagamentos** (`/payments/dashboard`).

### 8.1 Lançar um recebimento

1. Abra **Pagamentos → Manutenção**.
2. Clique em **Novo** (ou equivalente).
3. Selecione o **inquilino**, o **conceito**, o **valor** e a **data**.
4. Guarde.

A grelha permite pesquisar, ordenar e exportar a Excel.

### 8.2 Processamento mensal de rendas

1. Abra **Pagamentos → Processar rendas** (`/monthlyrentprocessing`).
2. Confirme o **mês/ano** e os critérios.
3. Reveja a pré-visualização das rendas a processar.
4. Confirme o processamento.

> ⚠️ O lote é criado com **todas as rendas marcadas como pagas** (`ValorRecebido` = renda,
> `ValorEmFalta` = 0). É no ecrã de confirmação que deve corrigir quem não pagou ou pagou só parte:
> indique o valor recebido (0 para “não pagou”, um valor intermédio para pagamento parcial).

> ⚠️ O processamento em lote cria vários registos de uma só vez. Reveja sempre a lista antes de confirmar.
>
> 💡 O passo a passo de “pagou tudo / pagou parte / não pagou / pagou depois” está no **Guia de
> operações** (botão com ícone de livro, ao lado do `?`).

> ⚠️ Apenas contratos **ativos** e dentro do prazo geram rendas. Contratos terminados ficam no histórico e não produzem novos movimentos.

> ℹ️ Os contratos começam no **dia 1 do mês**; o mês de início entra no processamento desse mês,
> desde que o contrato esteja ativo e a renda da fração esteja preenchida.

> ℹ️ Se não existirem arrendamentos ou frações registadas, o botão **Novo** fica desactivado e é apresentado o motivo. O ecrã deixa de ficar preso em "Preparando dados".

> ℹ️ Ao gerar rendas para o mês/ano escolhido, a aplicação distingue três situações: **sem contratos ativos**, **contratos ativos sem rendas elegíveis no período** (por exemplo, contratos com data de fim ou saída anterior ao mês) e **erro ao gerar os pagamentos**. Cada situação apresenta uma mensagem própria; em caso de erro, verifique os registos.

### 8.3 Dashboard de pagamentos

O dashboard (`/payments/dashboard`) resume os recebimentos por período e permite acompanhar o que foi pago e o que está pendente.

Se não houver recebimentos registados, o painel apresenta **Sem dados para mostrar** em vez de cartões a zero e grelhas vazias.

O painel apresenta também **Valor líquido** e **IRS retido** para o ano corrente e para o ano anterior. A taxa IRS em vigor no momento do processamento fica gravada em cada mês processado; os processamentos anteriores à migração usam `25%` como valor de backfill.

### 8.4 Acertar e pagamentos parciais

Na grelha de **Pagamentos → Manutenção**, cada recebimento tem duas ações:

- **Acertar** (✓) — liquida de uma só vez o **valor total em falta**. Só está disponível para rendas
  **em atraso** ou **pagas parcialmente**; numa renda já paga não há nada para acertar.
- **Editar** (✏️) — permite registar um **valor pago parcial**. O "Em falta" passa a mostrar o que resta e o registo fica como **pago parcialmente**. Para "paga como pode", edite o recebimento e indique o **total pago até à data** (soma das prestações); ao atingir o valor previsto, o registo fica **Pago**.

Numa **renda**, o **caixote do lixo** não apaga o histórico: abre a confirmação **“Marcar renda como
não paga”**. A linha mantém-se, com `ValorRecebido = 0` e `ValorEmFalta` igual ao previsto, e a
dívida é lançada na conta corrente do inquilino. Use esta ação quando o inquilino não pagou; use
**Acertar** quando mais tarde receber o valor que falta.

> 💡 O **Guia de operações** (botão de livro na barra superior) descreve os quatro cenários do mês de
> rendas e as limitações do processamento.

---

## 9. Despesas

Páginas: **Despesas → Manutenção** (`/despesas/manutencao`), **Tipos de despesa** (`/despesas/tipodespesas`) e **Dashboard de despesas** (`/expenses/dashboard`).

### 9.1 Registar uma despesa

1. Abra **Despesas → Manutenção**.
2. Clique em **Novo**.
3. Preencha a **descrição**, o **valor**, a **data** e o **tipo de despesa**.
4. Guarde.

### 9.2 Tipos de despesa

Em **Tipos de despesa** pode criar, editar e organizar as categorias usadas no lançamento.

### 9.3 Gráficos

O dashboard apresenta gráficos de despesas por tipo e ao longo do tempo (linha e setor). Passe o rato sobre um ponto para ver o valor exato.

> ℹ️ O cálculo do IRS usa a **Taxa de IRS (%)** definida em Definições (por omissão `25%`). Bases antigas com a taxa gravada como fração (`0,25`) são automaticamente convertidas para `25`.

---

## 10. Contactos, proprietário e documentos

### 10.1 Contactos

Página: `/contactos`. Guarda contactos úteis (administradores, condomínios, fornecedores, etc.).

### 10.2 Proprietário

Página: **Proprietário** (`/ProprietarioPage`; a rota antiga `/Proprietario` redireciona para lá). Reúne os dados do **senhorio único** — o utilizador real da aplicação e proprietário dos imóveis.

- **Remetente e outorgante:** é com estes dados que a aplicação preenche o bloco do remetente de todas as cartas (`NomeSenhorio`, `MoradaSenhorio`, `CodigoPostalSenhorio`) e o primeiro outorgante dos contratos. Configure-os antes de criar imóveis, frações e inquilinos; sem **nome**, **morada** e **código postal** não é possível criar arrendamentos.
- **Campos obrigatórios:** **Nome** (5 a 60 caracteres), **Morada** (até 60), **Código postal** (texto livre; pode incluir a localidade, ex.: `2870-348 Montijo`; o formato não é validado), **Naturalidade** (até 50), **Data de nascimento** (anterior a hoje), **Estado civil**, **Nº de identificação** (até 75), **Validade** do documento e **NIF** (9 dígitos válidos). **Contacto** (até 20), **e-mail** (até 128) e **IBAN** são opcionais; se preencher o IBAN, este é validado (formato e dígito de controlo). O código postal é usado nas cartas e contratos exatamente como for escrito (incluindo a localidade); o risco do formato é assumido pelo utilizador.
- **Gravar:** o botão **Guardar** valida os campos e mostra os erros numa janela própria; se algum estiver em falta ou inválido, os dados não são gravados. Se estiverem válidos, é pedida a confirmação do resumo dos dados a criar/alterar; só grava depois de **Sim** e, em caso de sucesso, regressa às **Definições** (`/admin/appsettings`).
- **Um só registo:** a aplicação assume o primeiro registo de `Proprietarios`; nunca crie um segundo. Se existirem duplicados na base de dados, não os apague sem confirmar primeiro.

### 10.3 Documentos

Página: **Documentos** (`/documentos`). É a **biblioteca de referência do senhorio**: um sítio único para guardar e consultar portarias, regras de atualização de rendas, alterações de IRS/IMI, modelos de cartas e cadernetas prediais — a versão antiga, a evolução e a corrente — sem procurar em cada ficha de imóvel ou inquilino. Para documentos específicos de um inquilino, use a ficha do inquilino.

- **Criar:** **Novo** → escolha a **Categoria** (Imóveis, Frações, Inquilinos, Contratos, Pagamentos, Outros) e o **Tipo** correspondente (por exemplo, *Regras e regulamentações*, *Cadernetas prediais*, minutas e cartas) → preencha **Título** e **Sinopse** → carregue um PDF ou cole o URL da página na caixa **URL**. A categoria resulta do tipo escolhido.
- **Consultar:** ao clicar no ícone de PDF, um **link externo** (`http://` ou `https://`) abre a página num separador novo; um **PDF carregado** abre no visualizador da aplicação. Assim, o link copiado da net ou o ficheiro guardado ficam sempre à mão.
- **Organizar:** a grelha permite filtrar, agrupar, ordenar e pesquisar; a exportação gera um PDF com a lista.
- **Evolução:** para acompanhar alterações (por exemplo, uma portaria de 2024 e outra de 2027), crie uma entrada por versão e identifique-a no título/sinopse e pela data. A aplicação não tem um campo "vigente": as versões antigas e a corrente coexistem na lista.

Exemplo: encontrou uma página sobre a nova lei do arrendamento para 2027 — copie o URL, crie uma entrada em **Outros → Regras e regulamentações**, cole o link e escreva na sinopse por que motivo é relevante. A partir daí, o ícone de PDF abre a página sem procurar nada.

### 10.4 Relatórios e exportação contabilística

O menu **Relatórios** reúne quatro ecrãs e o **Resumo da carteira** no Início. Servem para acompanhar a carteira, fechar o mês com o contabilista sem reintroduzir dados e guardar a evolução do valor das frações; não criam lançamentos nem substituem a contabilidade. O guia detalhado está em `docs/RELATORIOS.md`.

- **Exportação para contabilidade** (`/relatorios/exportacao-contabilidade`)
  - **Objetivo e situações:** entregar mensalmente ao contabilista rendas/recebimentos e despesas já mapeados para contas destino; conferir totais antes de exportar; guardar histórico de lotes. As despesas são globais (sem centro de custo por fração) e a aplicação não emite faturação certificada, e-fatura/SAF-T nem substitui a contabilidade.
  - **Como usar:** escolha ou crie um perfil e preencha os campos obrigatórios (nome, formato CSV/XLSX, separador, decimal, codificação, formato de data); no **mapeamento contabilístico** associe rendas, tipos de recebimento e categorias/tipos de despesa a uma conta destino (o tipo de despesa tem prioridade sobre a categoria) e **guarde o perfil**. Defina o período e inclua rendas e/ou despesas; **Pré-visualizar** valida origens sem mapeamento, mostra totais do ficheiro vs aplicação, o fechamento e as primeiras linhas; só então **Exportar CSV/XLSX**. Alterar o perfil ou o período limpa a pré-visualização e obriga a nova pré-visualização; reexportar o mesmo perfil/período pede confirmação. O histórico regista cada lote.
  - **Ficheiros:** CSV de detalhe com separador/decimal/codificação/formato de data do perfil (BOM por omissão; escolha `utf-8` para exportar sem BOM); XLSX com folhas **Movimentos** e **Resumo**. Só entram movimentos com valor diferente de zero; textos começados por `=`, `+`, `-` ou `@` são neutralizados no CSV.
- **Rent roll** (`/relatorios/rent-roll`): **Objetivo:** listar os contratos ativos para revisão de condições, renovações, passagem de pasta ou conferência com o contabilista. **Como usar:** consulte a grelha (fração, localização, inquilino, NIF, contacto, renda, caução, datas, estado do pagamento, último aumento) e exporte CSV, Excel ou PDF; o topo mostra o nº de contratos e a renda mensal total.
- **Mapa anual** (`/relatorios/mapa-anual`): **Objetivo:** visão anual mês a mês para fecho de ano e conferência com o contabilista. **Como usar:** escolha o ano; consulte rendimentos por fração, despesas por categoria e totais por mês; exporte CSV (tudo num ficheiro) ou Excel/PDF por grelha. Inclui todas as frações com recebimentos no ano (também inativas/alienadas) e despesas globais; não é resultado por fração.
- **Avaliações** (`/relatorios/avaliacoes`): **Objetivo:** histórico de valores por fração para acompanhar a valorização e atualizar o valor atual usado em IMI/VPT e seguros. **Como usar:** filtre por fração (todas são mostradas com `(Inativa)`/`(Fora do património)`), use **Nova avaliação** (só frações ativas e não alienadas) ou editar/apagar na coluna **Ações**; exporte CSV, Excel ou PDF. Data e valor (> 0) são obrigatórios; avaliador e notas são opcionais. Uma avaliação mais recente atualiza o valor atual da fração; corrigir/apagar a que definia o valor passa a aplicar a anterior, se existir.

No **Início**, o bloco **Resumo da carteira** dá uma leitura rápida da carteira no ano selecionado: ocupação (frações ativas e não alienadas com contrato ativo), antiguidade da dívida (0–30, 31–60, 61–90 e mais de 90 dias), maiores dívidas por inquilino, próximos vencimentos (10 dias), contratos a terminar (90 dias) e fluxo mensal recebido vs despesas.

---

## 11. Mensagens, notificações e agenda

### 11.1 Notificações

O **sino** na barra superior abre o centro de notificações. Também pode abrir a página completa em `/notifications`.

- As notificações incluem avisos operacionais (consultas, rendas, cartas, contratos).
- Cada aviso pode trazer uma **sugestão de ação** — por exemplo, abrir a ficha do inquilino, registar um pagamento ou gerar a carta correspondente. A sugestão é uma indicação do próximo passo, não uma explicação completa.
- Os alertas incluem: rendas em atraso, falta de carta de aviso, rendas a vencer em breve, atualização de renda a vencer (anuidade do contrato), carta de revogação sem resposta, contrato emitido sem documento gerado e contrato terminado com rendas em dívida. As mensagens dos alertas são apresentadas no idioma da interface.
- As mensagens por ler aparecem assinaladas.
- Cada aviso funciona como uma tarefa: use o botão **Concluir** para o marcar como concluído e **Reabrir** para o devolver a pendente. Abrir o aviso apenas navega para a página sugerida — não o conclui.
- **Concluir não resolve o problema**: apenas arquiva o alerta. Corrigir a dívida ou emitir a carta **não fecha o alerta sozinho**; depois de resolver, clique **Concluir**. Se concluiu por engano, use **Reabrir**.
- A aplicação é de **utilizador único** (o senhorio): existe uma só caixa de notificações.
- O alerta **carta de revogação sem resposta** fecha-se ao registar a resposta do inquilino: na edição do contrato, o botão **Registar resposta do inquilino** grava a data da resposta.
- A aba **Todas** mostra pendentes e concluídos; a aba **Por tratar** mostra apenas os pendentes. O contador do sino conta os pendentes.
- O rodapé do painel tem **Marcar todas como concluídas** (pede confirmação); o ícone no cabeçalho abre a lista completa em `/notifications`, que tem um botão para fechar.
- Os alertas pendentes são gerados automaticamente ao arranque da API, incluindo numa base nova; abrir o sino não os duplica.

> 💡 A tabela “alerta → quando aparece → o que fazer → como fecha” está no **Guia de operações**
> (botão de livro na barra superior).

### 11.2 Mensagens

Página: **Mensagens** (`/messages-modern`; a versão antiga está em `/messages`). Permite enviar e consultar mensagens.

### 11.3 Agenda

Página: **Agenda** (`/scheduler`). Permite registar compromissos e consultas, com vista de calendário e pesquisa de eventos (`/scheduler/search-events`).

Além dos compromissos que criar, a agenda recebe automaticamente **lembretes `[PMFL]`** (eventos com hora, a partir das 09:00), calculados a partir dos prazos definidos em **Admin → Definições → Geral → Prazos e valores**:

- envio da carta de atualização de renda (anuidade do contrato menos o prazo de envio);
- data efetiva da atualização de renda;
- revisão do termo do contrato (data-fim menos o prazo de envio da comunicação);
- prazos de resposta de cartas efetivamente enviadas (revogação e atraso), com um novo aviso quando a resposta não chega;
- renda a vencer nos próximos 10 dias.

Os lembretes são criados no arranque da API e ao abrir o sino/notificações, não são duplicados e não são apagados automaticamente (pode eliminá-los na agenda, como qualquer evento).

---

## 12. Modelos de cartas

Página: **Modelos de cartas** (`/LetterTemplates`).

### 12.1 O que são modelos

São ficheiros `.dotx` usados para gerar automaticamente cartas e contratos (avisos de atraso, atualização de rendas, revogação, contrato de arrendamento, etc.).

### 12.2 Editar um modelo

1. Abra **Modelos de cartas**.
2. Selecione o modelo na lista.
3. Edite o documento no editor de texto.
4. Para ver o resultado com valores de exemplo, use **Pré-visualizar**.
5. **Guarde** apenas quando estiver satisfeito.

### 12.3 Campos de mesclagem

Os modelos contêm **campos de mesclagem** (por exemplo `«NomeInquilino»`) que são preenchidos com os dados do contrato/inquilino no momento de gerar a carta. O bloco do remetente usa `«NomeSenhorio»`, `«MoradaSenhorio»` e `«CodigoPostalSenhorio»`, preenchidos a partir da ficha do **Proprietário**. Não apague estes campos sem necessidade.

> ⚠️ A eliminação de um modelo é permanente. Confirme sempre antes de apagar.

---

## 13. Calculadoras e mapas

### 13.1 Calculadoras

No menu **Calculadoras** estão disponíveis:

- **IMI** (`/CalculadoraIMI`) — cálculo do Imposto Municipal sobre Imóveis.
- **VPT** (`/CalculadoraVPT`) — cálculo do Valor Patrimonial Tributário (VPT).
  O VPT é o valor fiscal usado como base do IMI. Costuma ser inferior ao valor de mercado e a calculadora produz apenas uma estimativa; o valor oficial consta na Caderneta Predial.
  A fórmula é `Vt = Vc × A × Ca × Cl × Cq × Cv`; os campos `A` e `Cv` são preenchidos automaticamente a partir da fração e do imóvel.
- **Gestão de coeficientes IMI** (`/ManutencaoCoeficientesIMI`).

> ℹ️ As calculadoras IMI e VPT precisam de imóveis e frações registados. Sem dados, as combos ficam desactivadas, é apresentado um aviso e o botão **Calcular** fica desactivado. No IMI, confirme o VPT e o coeficiente; no VPT, confirme os dados da fração e os coeficientes.

### 13.2 Mapas

As páginas `/maps` e `/gmap` mostram a localização dos imóveis num mapa.

---

## 14. Administração

### 14.1 Definições

Página: **Definições** (`/admin/appsettings`). Permite configurar parâmetros gerais da aplicação, como o idioma predefinido e a atualização automática de rendas.

Inclui também **Taxa de IRS (%)** (percentagem; por omissão `25`), usada no valor líquido dos processamentos de rendas e nos dashboards. Alterar o idioma predefinido aqui altera igualmente o idioma dos modelos e dos valores das cartas/contratos gerados.

O **Perfil de mercado** (PT/ES/FR/EN) define o mercado da aplicação: fora de `PT`, as calculadoras **IMI/VPT** — específicas de Portugal — ficam ocultas no menu.

### 14.2 Backups

- **Base de dados** (`/BackupDatabase`) — cria uma cópia da base de dados.
- **Ficheiros/Uploads** (`/backupuploads/1`) — cria cópias das pastas de ficheiros carregados.

> 💡 Faça backups regularmente e guarde as cópias num local diferente do servidor.

### 14.3 Logs

- **Logs da aplicação** (`/admin/viewapplogs`) — erros, avisos e eventos da aplicação.
- **Informação de logins** (`/admin/logininfo`) — registos de entradas na aplicação.

### 14.4 Tabelas e painéis

- **Painel administrativo** (`/admin/adminpanel`) e **configuração de tabelas** (`/admin/configapptables`).
- **Dashboard de resumo** (`/summarydashboard`).

---

## 15. Resolução de problemas

| Sintoma | Causa provável | O que fazer |
|---|---|---|
| «Acesso negado ao caminho…» ao carregar ficheiros | A pasta de uploads no servidor não tem permissão de escrita | Peça ao administrador para aplicar as permissões no IIS |
| Ao guardar o Proprietário aparece uma janela de validação | Faltam campos obrigatórios (nome, morada, código postal, naturalidade, NIF, identificação, validade, estado civil) ou há valores inválidos (NIF, IBAN, e-mail) | Corrija os campos indicados na janela e volte a guardar |
| A grelha não carrega | API indisponível ou ligação à base de dados falhada | Verifique os logs (`/admin/viewapplogs`) e tente novamente |
| O manual não abre | Ficheiro `docs/Help*.md` ausente no servidor | Confirme que a pasta `docs` foi publicada com a aplicação |
| Dados «desapareceram» | Filtro ativo na grelha ou utilizador diferente | Limpe os filtros e confirme a conta com que entrou |
| Botões sem resposta | Página carregada antes da ligação Blazor ficar pronta | Aguarde um segundo e tente de novo; recarregue se persistir |

---

## 16. Perguntas frequentes

**Preciso de saber programar para usar a aplicação?**
Não. Todo o funcionamento é feito através de formulários e grelhas.

**Posso usar a aplicação noutro idioma?**
Sim. Português, Inglês, Espanhol e Francês. A escolha faz-se no seletor de idioma da barra superior.

**Os meus dados são apagados ao mudar de idioma?**
Não. Apenas a interface muda.

**O que acontece se eu apagar um inquilino com contratos?**
Os inquilinos não são apagados: são **arquivados**. O botão de arquivo marca `Ativo=0` e mantém o
histórico. Não é possível arquivar um inquilino com contrato ativo; termine primeiro o contrato.

**Como sei se uma renda foi paga?**
Abra **Pagamentos → Manutenção** e consulte as colunas **Valor recebido**, **Valor em falta** e
**Estado** (filtre pelo inquilino se necessário). O **dashboard de pagamentos** dá a visão agregada.
A página antiga de saldo corrente não é fiável nesta versão.

**O que faço se o inquilino não pagou ou pagou só parte?**
Indique o valor recebido na confirmação do lote (0 para não pagou) ou edite a linha em
**Pagamentos → Manutenção**. O passo a passo está no **Guia de operações** (botão de livro).

**O manual é atualizado sem reiniciar a aplicação?**
Sim. O ficheiro é lido do disco cada vez que abre o diálogo.

---

## Apêndice A — Rotas principais

| Área | Rota |
|---|---|
| Início | `/` |
| Imóveis | `/imoveis`, `/properties` |
| Frações | `/fracoes/viewunits`, `/fracoes/imagesmanager` |
| Inquilinos | `/inquilinos`, `/Inquilinos/Detalhe` |
| Arrendamentos | `/arrendamentos`, `/updaterentsletter`, `/updatecoefficients` |
| Litígios | `/litigios` |
| Rendas | `/monthlyrentprocessing` |
| Pagamentos | `/recebimentos/manutencao`, `/payments/dashboard` |
| Despesas | `/despesas/manutencao`, `/despesas/tipodespesas`, `/expenses/dashboard` |
| Contactos | `/contactos` |
| Proprietário | `/ProprietarioPage` (a rota antiga `/Proprietario` redireciona) |
| Documentos | `/documentos` |
| Mensagens | `/messages-modern`, `/messages` |
| Notificações | `/notifications` |
| Agenda | `/scheduler` |
| Modelos de cartas | `/LetterTemplates` |
| Calculadoras | `/CalculadoraIMI`, `/CalculadoraVPT`, `/ManutencaoCoeficientesIMI` |
| Mapas | `/maps`, `/gmap` |
| Definições | `/admin/appsettings` |
| Backups | `/BackupDatabase`, `/backupuploads/1` |
| Logs | `/admin/viewapplogs`, `/admin/logininfo` |
