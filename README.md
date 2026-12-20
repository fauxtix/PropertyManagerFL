# PropertyManagerFL

<img width="1024" alt="Mapa de módulos da aplicação — PropertyManagerFL" src="PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_1.png" />

---

[English](https://github.com/fauxtix/PropertyManagerFL/blob/master/README-EN.md)

Aplicação concebida para ajudar os senhorios na gestão das suas propriedades e alugueres. Com uma interface de fácil utilização e uma série de funcionalidades úteis, o PropertyManagerFL (PMFL) funciona como uma plataforma centralizada para os senhorios, para agilizar as suas tarefas de gestão de propriedades.

## Resumo (comece aqui)

- **O que é:** aplicação localhost de utilizador único, com **API ASP.NET Core** e **UI Blazor Server** que têm de correr **em simultâneo**. Gere imóveis, inquilinos, contratos, rendas, despesas, cartas, mensagens, um **centro de notificações** (sino + caixa de entrada, SignalR com polling de 60 s), uma **biblioteca de documentação** (PDFs e links de referência) e **relatórios/exportação para contabilidade** (rent roll, mapa anual, avaliações e resumo da carteira). Cada aviso pode trazer uma **sugestão de ação** (abrir a ficha do inquilino, registar um pagamento, gerar uma carta, etc.).
- **Tecnologias:** C#, .NET 10 LTS, Blazor, **Syncfusion 35.2.12**, Dapper, AutoMapper, FluentValidation, Serilog, SQL Server.
- **Pré-requisitos:** SDK .NET 10 (`global.json`), **SQL Server Express ou Developer** (gratuitos) com a base de dados criada, SSMS/`sqlcmd`, certificado HTTPS de desenvolvimento e **as suas próprias licenças Syncfusion**. O Express pode ir para produção (10 GB por BD, 1 GB de RAM, 4 cores); o Developer é só para desenvolvimento/teste. Em Development não é preciso SMTP; em Production são necessárias credenciais SMTP reais.
- **Base de dados:** criação manual — não há EF migrations ativas. Instalação fresca com o snapshot `SqlData_Script/PropertyManagerDB.sql` (cria `PropertyManagerDB` se não existir e falha se a BD não estiver vazia). BDs Dev/test existentes: aplicar apenas as migrações idempotentes de `PropertyManagerFL.Infrastructure/Database/` (ver [DATABASE.md](docs/DATABASE.md)). Contém só dados de configuração/referência; **dados de teste são da responsabilidade do utilizador**.
- **Chaves:** a UI e a API registam cada uma a sua licença Syncfusion. Em Development usam `dotnet user-secrets set --project ...`; em Production usam GitHub Secrets. **Escolher uma chave para a versão 35.2.x e com todas as edições** — detalhes em [SYNCFUSION-LICENSES.md](docs/SYNCFUSION-LICENSES.md).
- **Arranque local (Development, Kestrel):** API em `https://localhost:5001`, UI em `https://localhost:7181` — portas originais do projeto, distintas do IIS (Produção: 4300/4310), para poderem correr ao mesmo tempo. Ver [LOCAL-SETUP.md](docs/LOCAL-SETUP.md) para os comandos completos.
- **Quem faz clone:** os GitHub Secrets **não vêm com o clone**. Cada pessoa cria a sua BD manualmente e precisa das suas credenciais e licenças. O CD publica a aplicação, mas **não cria nem atualiza bases de dados**. Nunca reutilizar chaves do mantenedor nem as committed.
- **Produção:** deploy manual via GitHub Actions para IIS, com segredos injetados no `web.config` — **excepto a connection string**, que vem do `appsettings.Production.json` e aponta para `PropertyManagerDB_Production` — ver [PRODUCTION.md](docs/PRODUCTION.md).
- **Testes:** `dotnet test PropertyManagerFL.Tests/PropertyManagerFL.Tests.csproj`.
- **Instalar noutro PC para testar:** seguir o guia único [INSTALL-NEW-PC.md](docs/INSTALL-NEW-PC.md) — pré-requisitos, BD, segredos, primeiro utilizador (registo e confirmação; em Development não é preciso SMTP), arranque, smoke e IIS/CD opcional.
- **Versão mais recente:** o repositório remoto [github.com/fauxtix/PropertyManagerFL](https://github.com/fauxtix/PropertyManagerFL) é a fonte canónica. Consulte lá o README e o histórico de commits antes de reportar problemas — o remoto pode já ter a correção que falta na sua cópia local.

### Guias

| Guia | O que explica |
|---|---|
| [INSTALL-NEW-PC.md](docs/INSTALL-NEW-PC.md) · [EN](docs/INSTALL-NEW-PC.en.md) | **Comece aqui num PC limpo**: checklist linear para Development e, opcionalmente, IIS/CD |
| [DATABASE.md](docs/DATABASE.md) | Instalar SQL Server, criar `PropertyManagerDB`, ordem dos scripts, verificação |
| [LOCAL-SETUP.md](docs/LOCAL-SETUP.md) | Portas, user-secrets por projeto, arranque, temas/idiomas, resolução de problemas |
| [SYNCFUSION-LICENSES.md](docs/SYNCFUSION-LICENSES.md) | **Qual chave escolher (versão/edição)**, onde configurá-la e como resolver avisos de licença |
| [PRODUCTION.md](docs/PRODUCTION.md) | GitHub Secrets, runner IIS, pools, deploy, rotação de chaves |
| [screenshots.md](docs/screenshots.md) · [EN](docs/screenshots.en.md) | Galeria de capturas de ecrã da aplicação, organizada por área funcional |
| [PropertyManagerFL.UI/docs/Help.md](PropertyManagerFL.UI/docs/Help.md) · [EN](PropertyManagerFL.UI/docs/Help.en.md) · [ES](PropertyManagerFL.UI/docs/Help.es.md) · [FR](PropertyManagerFL.UI/docs/Help.fr.md) | **Manual completo** |
| [PropertyManagerFL.UI/docs/GuiaOperacoes.md](PropertyManagerFL.UI/docs/GuiaOperacoes.md) | **Guia de operações (PT)**: rendas não pagas/parciais, alertas e tabelas de decisão |
| [RELATORIOS.md](docs/RELATORIOS.md) | **Relatórios e exportação contabilística**: objetivo, como usar, validações, ficheiros gerados e limites (rent roll, mapa anual, avaliações, resumo da carteira) |

## Capturas de ecrã

Galeria comentada da interface, organizada por área: operação diária, rendas e IRS, documentos, configuração, administração e diagramas de arquitetura.
Os ecrãs de interface (3–29) são mockups ilustrativos (base gerada por IA) com o menu atualizado e não correspondem às imagens reais da app; os ecrãs novos 36–41 e os diagramas de módulos e de arquitetura (1–2 e 30–35) são gerados a partir de HTML/SVG.

[**Ver todas as capturas (PT)**](docs/screenshots.md) · [English](docs/screenshots.en.md)

<a href="docs/screenshots.md"><img src="PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_3.png" width="260" alt="Início"></a>
<a href="docs/screenshots.md"><img src="PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_13.png" width="260" alt="Notificações"></a>
<a href="docs/screenshots.md"><img src="PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_35.png" width="260" alt="Dashboard executivo"></a>

## Âmbito, fontes oficiais e limites (Portugal)

- **Mercado-alvo:** a aplicação foi pensada para o arrendamento em Portugal. A interface e os modelos existem em quatro idiomas, mas as regras fiscais, registrais e os coeficientes são portugueses; traduzir a interface ou um modelo não altera a jurisdição.
- **Não substitui aconselhamento profissional:** é uma ferramenta de gestão. Confirme sempre valores, prazos e obrigações com um contabilista, advogado, a Autoridade Tributária, a câmara municipal ou a Conservatória do Registo Predial.
- **Moeda:** os valores são sempre em euros (`€`), independentemente do idioma; os separadores/ordem acompanham a cultura ativa.
- **Idioma dos documentos:** os contratos e cartas emitidos são sempre em **português** — é a versão que prevalece. O idioma da interface só muda os menus. Em **Cartas Modelo** pode consultar as versões EN/ES/FR como **traduções de cortesia**, marcadas com marca de água e rodapé; não substituem a versão portuguesa.
- **IMI e VPT são estimativas.** O VPT oficial consta na Caderneta Predial; o IMI depende do coeficiente municipal e de regras que a aplicação não aplica automaticamente (isenções, reduções ou regimes especiais). O coeficiente é mantido em **Admin → Definições → Coeficientes de IMI** e deve ser revisto quando for atualizado.
- **IRS e rendimentos:** a aplicação calcula a retenção e o valor líquido com a taxa configurada; não distingue residente/não residente nem substitui declarações. Os limites mínimos de IRS anual/vencimento usados nas validações são configuráveis em `AppSettings:TenantValidation` (`MinAnnualIRS`/`MinMonthlyIncome`); são regras internas sujeitas a revisão anual, não valores legais permanentes.
- **Rendas e coeficientes:** o coeficiente anual de atualização é introduzido manualmente; a aplicação não o obtém do Diário da República. Prazos de cartas e regras de renovação/revogação são configuráveis e não constituem validação jurídica.
- **Dados portugueses:** o NIF português (9 dígitos) é validado; um NIF estrangeiro pode ser rejeitado. Caderneta Predial/Matriz, distrito/concelho/freguesia, certificado energético, inspeção de gás, licença e seguro são registos informativos: confirme a validade legal dos documentos.
- **O que a aplicação não faz:** não emite faturas certificadas, recibos eletrónicos, e-fatura ou SAF-T; não comunica contratos à Autoridade Tributária; não submete IMI/IRS; não cobra dívidas nem conduz processos de despejo; o módulo **Litígios** é apenas um dossier de gestão/registo do contencioso (documentos, acontecimentos e ações) e não pratica atos judiciais nem substitui apoio jurídico. Os recebimentos são registos internos.
- **Caução e seguro:** a caução é sobretudo um requisito/checkbox, não um livro de depósito com devoluções ou retenções; o seguro é um registo informativo.
- **Dados pessoais:** a aplicação guarda NIF, identificação, rendimentos, IRS anual e documentos. Os backups contêm dados pessoais: restrinja o acesso e defina uma política de retenção. Arquivar não apaga registos.

## Principais características

- **Informação centralizada sobre propriedades e inquilinos**: O PMFL permite que os proprietários armazenem todos os detalhes da propriedade e do inquilino num único local conveniente. Desde especificações de propriedades a registos de inquilinos e informações de contacto, tudo é facilmente acessível sempre que precisar.

- **Documentação e biblioteca de referência** (`/documentos`): a página **Documentação** permite registar documentos gerais — carregar um PDF ou colar um URL — classificados por categoria e tipo (Imóveis, Frações, Inquilinos, Contratos, Pagamentos, Outros; Regras e regulamentações, Cadernetas prediais, minutas, cartas, etc.). O ícone de PDF abre links externos num separador ou mostra o ficheiro local no visualizador; a grelha permite filtrar, agrupar, ordenar e exportar a lista a PDF. É o sítio para ter à mão portarias, alterações de IRS/IMI, modelos de cartas e cadernetas, sem procurar em cada ficha. Ver [secção 10.3 do manual](PropertyManagerFL.UI/docs/Help.md#103-documentos).

- **Criação de contratos de arrendamento**: O PMFL simplifica o processo de criação de contratos de arrendamento (novos e existentes). O contrato usa o **IBAN** do senhorio, a **caução** (renda × meses configurados) e a **validade do certificado energético** (emissão + anos configurados). O fiador é opcional: sem fiador, o documento gerado omite o bloco do terceiro outorgante; com fiador, o NIF é preenchido.

- **Controlo de pagamentos de rendas**: O PMFL fornece um sistema abrangente de acompanhamento de pagamentos de rendas, ajudando os senhorios a manterem-se actualizados sobre as transacções e a tratarem prontamente de quaisquer pagamentos em atraso.

- **Valor líquido e IRS retido**: a taxa de IRS é configurável em **Definições** (percentagem; por omissão 25%). Cada processamento mensal guarda a taxa em vigor e o valor líquido; os dashboards de pagamentos e despesas apresentam **Valor líquido** e **IRS retido** por período.

- **Perfil de mercado** (PT/ES/FR/EN): fora de Portugal, as calculadoras **IMI/VPT** — específicas do mercado português — ficam ocultas no menu; configurável em **Definições**.

- **Centro de notificações**: sino e caixa de entrada com alertas operacionais e uma **sugestão de ação** em cada aviso. Cada alerta é uma tarefa: pode ser **concluído** ou **reaberto**; abrir o aviso apenas segue o link sugerido. Os alertas incluem rendas em atraso, falta de carta de aviso, rendas a vencer em breve, carta de revogação sem resposta, contrato emitido sem documento gerado e contrato terminado com rendas em dívida; as mensagens são apresentadas no idioma da interface. As atualizações chegam por SignalR, com polling de 60 segundos como alternativa. Ao arrancar, a API gera automaticamente os alertas pendentes, mesmo numa base nova. A resposta do inquilino à carta de revogação pode ser registada na edição do contrato (botão **Registar resposta do inquilino**), o que fecha o alerta correspondente.

- **Litígios (dossier de contencioso)**: página **Litígios** (`/litigios`) para gerir um **dossier por fração + inquilino** (não por contrato), com referência automática `LIT-AAAA-NNN`, categoria, motivo, notas e estados (**Aberto**, **Em negociação**, **Em tratamento**, **Em fase judicial**, **Resolvido** / **Sem resolução**). Inclui **acontecimentos** tipificados (Nota, Comunicação, Tribunal, Pagamento, Outro; nunca apagados — anulados com motivo), **ações** com data limite e ligação opcional a um acontecimento do dossier, **documentos anexos** (até 20 MB) e **exportação do dossier completo em PDF** no idioma da interface. Enquanto existir um dossier aberto do inquilino/contrato atual, a fração fica **Em litígio** (bloqueada para edição/eliminação; rendas, pagamentos e recibos continuam). O fecho é irreversível e, com o resultado **Fração ficou livre**, termina o contrato pelo fluxo normal de fim de contrato. Detalhes no manual in-app (secção **7.6 Litígios**) e no **Guia de operações** (secção 9).

- **Relatórios e exportação contabilística** (menu **Relatórios**): **Exportação para contabilidade** (`/relatorios/exportacao-contabilidade`) com perfis CSV/XLSX, mapeamento de rendas/recebimentos/despesas para contas destino, pré-visualização que valida origens sem mapeamento e o fecho entre totais do ficheiro e da aplicação, exportação e histórico de lotes; **Rent roll** (`/relatorios/rent-roll`), **Mapa anual** (`/relatorios/mapa-anual`) e **Avaliações** (`/relatorios/avaliacoes`, histórico por fração que atualiza o valor atual). No **Início**, o bloco **Resumo da carteira** mostra ocupação, antiguidade da dívida, maiores dívidas por inquilino, próximos vencimentos, contratos a terminar e fluxo mensal recebido vs despesas. Ver [RELATORIOS.md](docs/RELATORIOS.md) e a secção **10.4** do manual.

- **Acompanhamento das despesas do imóvel alugado**: como proprietário, ficará perdido (mesmo com um contabilista) se não acompanhar corretamente as despesas do imóvel alugado.
  Manter registos detalhados das despesas não só o ajudará a sentir-se mais organizado, como também facilitará o preenchimento dos seus impostos, permitindo-lhe ver mais oportunidades de deduções e compreender o retorno de cada um dos seus investimentos em arrendamento.

- **Gestão de cartas de inquilinos**:

  >Convite à renovação - Dá ao inquilino algum tempo para decidir se quer renovar o contrato de arrendamento ou sair.

  >Carta de rescisão - assinala o fim do contrato de arrendamento. Pode dever-se ao facto de o inquilino tencionar mudar-se ou à recusa do senhorio em renovar o contrato de arrendamento

  >Aumento da renda - um convite à renovação para que o inquilino possa decidir se quer ficar

  >Alteração das informações de pagamento - para evitar confusões e continuar a receber os pagamentos da renda a tempo, os senhorios devem informar os inquilinos das alterações de pagamento

  >Aviso de renda em atraso - para colocar avisos de renda por escrito. Um senhorio pode necessitar de provas de que um inquilino se atrasou cronicamente no pagamento como base para rescindir o contrato de arrendamento

  >Carta de pagamento ou desistência - aviso sobre rendas não pagas. Exige o pagamento da renda atual e das rendas em atraso até uma determinada data ou será iniciado um processo de despejo

  >Aumentos de renda - a aplicação prepara a atualização (coeficiente anual e carta), mas o aumento é confirmado pelo utilizador; a renda não é alterada automaticamente.
    Cada uma destas situações pressupõe uma carta a alertar para a alteração

- A carta de atualização de rendas usa o aumento manual registado para o inquilino no ano corrente e o coeficiente do ano. Só deve ser enviada entre `Data_Fim - PrazoEnvioCartaAumento` e a própria `Data_Fim` (inclusive); fora dessa janela a aplicação mostra um aviso **não bloqueante**. Com prazo `0` a verificação fica desativada.

  >Comunicação com os condóminos - mensagens enviadas ou recebidas de/para os condóminos, através da utilização de correio eletrónico

### Fim de contrato, histórico e arquivamento

- A grelha de **Arrendamentos** abre em **Activos**; também pode consultar **Histórico** e **Todos** (neste modo, a coluna *Estado* identifica cada contrato). **Terminar contrato** só fica disponível com um contrato ativo selecionado. Em **Histórico** só aparece **Visualizar contrato** quando o contrato foi emitido; as restantes ações exigem um contrato ativo.
- Terminar um contrato é uma operação **transacional**: marca `Ativo=0` e `Data_Saida`, liberta a fração, grava `HistoricoArrendamentos`, mantém todos os registos consultáveis e anexa `Contrato já não está ativo; decisão tomada em <data>` às notas do contrato, do inquilino e do fiador elegível. Não se apagam inquilinos, fiadores nem contratos no fluxo normal.
- O inquilino é arquivado (`Ativo=0`); o fiador só é arquivado se não estiver associado a outro contrato ativo. A dívida não bloqueia o fim do contrato: gera um alerta `LeaseEndedWithDebt`, com sugestão de regularização.
- O diálogo de fim de contrato apresenta um aviso informativo sobre a carta de revogação e os prazos configurados (`PrazoEnvioCartaRevogacao` / `PrazoRespostaCartaRevogacao`). O aviso não bloqueia a operação nem altera a data do contrato.
- O botão de eliminação de inquilinos/fiadores passou a **Arquivar**: marca `Ativo=0`, anexa uma nota e mantém contratos, recibos, documentos, histórico e notificações. Não é possível arquivar quem tenha contrato ativo.
- A geração mensal de rendas só cria movimentos para contratos ativos e dentro do prazo; contratos terminados ficam apenas no histórico.
- `Data_Fim` não é editável no formulário do contrato. A renovação automática apenas gera aviso/confirmação: nunca altera a data silenciosamente. Para atualizar o termo, use **Estender o prazo do contrato**.
- Em bases Dev/test já existentes, execute a migração idempotente `PropertyManagerFL.Infrastructure/Database/EndLeaseAndArchiving.sql` antes de usar esta funcionalidade; instalações frescas já a incluem no snapshot (ver [DATABASE.md](docs/DATABASE.md)). Nunca a execute em Produção sem autorização e backup.

## Idiomas, temas e documentos

A aplicação suporta os idiomas português, inglês, francês e espanhol (`en-US` é a culture por omissão da UI; o idioma efetivo vem de `ApplicationSettings.DefaultLanguage`, gravado em **Admin → Definições**). Existe um interruptor de tema claro/escuro: o **dark** é o tema por omissão e a escolha fica guardada no browser.

Os modelos de cartas/contratos existem nos quatro idiomas, com os sufixos `_Portugues`, `_Ingles`, `_Frances` e `_Espanhol` (5 famílias × 4 idiomas = 20 ficheiros `.dotx`). A geração escolhe o modelo e formata os valores (moeda, separador decimal, mês e data) com o **mesmo** idioma de `DefaultLanguage`. Para alterar o texto, editar o ficheiro sufixado do idioma correspondente e preservar os *placeholders* dos campos variáveis.

Algumas das tabelas utilizadas na aplicação (principalmente as de **lookup**) necessitarão da intervenção do utilizador, uma vez que o Português foi utilizado como língua nativa para o seu preenchimento/configuração.

O mesmo se aplica à redação das várias cartas enviadas aos inquilinos, uma vez que cada país pode ter diferentes modelos/regras a aplicar, que terão de ser adaptados em conformidade. É um processo simples de efetuar:

1. Utilize o Winword para abrir cada documento modelo utilizado na aplicação (templates / dotx), armazenado na [pasta dos documentos](https://github.com/fauxtix/PropertyManagerFL/tree/master/PropertyManagerFL.Api/Reports/Docs);
2. Copie o seu texto e utilize um tradutor (Google, DeepL, ...) para o adaptar às suas necessidades;
3. Copie o texto traduzido e substitua o texto da carta (salvaguardando os placeholders dos campos variáveis);
4. Termine o processo guardando os documentos actualizados (substituindo os existentes).

Mais detalhes em [LOCAL-SETUP.md](docs/LOCAL-SETUP.md).

## Base de dados

A instalação fresca faz-se com o script completo `SqlData_Script/PropertyManagerDB.sql` (cria a BD se não existir, instala esquema completo + dados de referência; não traz imóveis/inquilinos/dados de exemplo). As migrações EF estão desativadas. Em `PropertyManagerFL.Infrastructure/Database/` ficam apenas as migrações idempotentes para BDs Dev/test já existentes (`EndLeaseAndArchiving.sql`, `TaxaIRSAndNetValues.sql`, `MarketFields.sql`, `RentUpdateReferenceYear.sql`, `FractionAlienation.sql`, `LitigationModule.sql`, `LitigationDossierFixes.sql`, `AccountingExportAndReports.sql`, `FixOwnerUpdateProcedure.sql`, `DevelopmentInitializeLoggingFix.sql`) e os scripts opcionais de login/IIS. **Nunca usar estes scripts para criar ou atualizar a base de dados de Produção** — o CD só publica a aplicação; a BD é gerida por quem administra o SQL Server. Detalhes em [DATABASE.md](docs/DATABASE.md).

## Testes e deploy

- Testes: `dotnet test PropertyManagerFL.Tests/PropertyManagerFL.Tests.csproj`.
- CI: `.github/workflows/ci.yml` (restore/build/test em .NET 10, sem BD).
- CD: `.github/workflows/cd.yml`, manual (`workflow_dispatch`) a partir de `master`, num runner self-hosted com o label `iis-propertymanager`. Ver [PRODUCTION.md](docs/PRODUCTION.md).

## 🌟 Contribuição

As contribuições para este projeto são bem-vindas! Se encontrar algum problema ou tiver sugestões de melhoria, por favor abra um problema no repositório GitHub: https://github.com/fauxtix/PropertyManagerFL/Issues

Bifurcar (fork) o projeto (https://github.com/fauxtix/PropertyManagerFL/fork)

Crie um branch para a sua modificação (git checkout -b fauxtix/PropertyManagerFL)

Commit (git commit -am 'added a new feature - some files changed')

Push (git push origin fauxtix/PropertyManagerFL)

Criar um novo Pull Request

Mais informações: https://www.digitalocean.com/community/tutorials/how-to-create-a-pull-request-on-github

Quando contribuir com código, por favor siga o estilo de código existente e submeta um pull request com as suas alterações. Antes de arrancar a aplicação, siga os [guias de configuração](#guias) e nunca commite chaves, connection strings ou dados de inquilinos.

### Para quem desenvolve (bónus)

Além do manual do utilizador, o repositório tem documentação técnica para quem lê ou altera o código:

- [CONTRIBUTING.md](CONTRIBUTING.md) — fork, branch, PR e configuração local.
- [AGENTS.md](AGENTS.md) — contrato global: build, portas, segurança e configuração crítica.
- [docs/agents/README.md](docs/agents/README.md) — índice dos playbooks por área; para começar, [project-map.md](docs/agents/project-map.md) (arquitetura, rotas e modelo de dados).

Esses playbooks e as checklists em `.opencode/skills/` apoiam o **desenvolvimento assistido por agentes de IA**. Não descrevem funcionalidades da aplicação: a app não integra nenhum serviço de IA em runtime.

## Licença

O código fonte do site está licenciado sob a licença MIT, que pode ser encontrada no ficheiro [[MIT-LICENSE.txt](https://github.com/fauxtix/PropertyManagerFL/blob/master/MIT-LICENSE.txt)].

## 📞 Contacto

Se tiver alguma dúvida ou precisar de mais assistência, pode contactar o responsável pelo projeto:

- 👨‍💻 Responsável pela manutenção: Fausto Luís
- ✉ Email: fauxtix.luix@hotmail.com
