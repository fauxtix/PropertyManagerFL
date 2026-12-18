# Capturas de ecrã

> **Idioma:** galeria em português; versão inglesa completa em [screenshots.en.md](screenshots.en.md).

> **TL;DR (EN):** A visual tour of PropertyManagerFL, grouped by area: overview, daily operation, rents/IRS and calculations, documents and communication, settings and administration, sign-in, and the architecture/flow diagrams. The screenshots show the Portuguese UI with demo data; the English set lives in `PropertyManagerFL.UI/wwwroot/images/App/en` and is used by [screenshots.en.md](screenshots.en.md).

Capturas da interface com **dados de demonstração** (nomes, moradas, valores e documentos fictícios). Os ecrãs 3–29 são mockups ilustrativos com base gerada por IA e menu lateral atualizado (Litígios, Relatórios); os ecrãs 36–41 e os diagramas de módulos e de arquitetura (1–2 e 30–35) são gerados a partir de HTML/SVG. A UI existe em quatro idiomas (PT/EN/ES/FR); esta galeria mostra PT e [EN](screenshots.en.md) — os ecrãs são os mesmos nas restantes línguas.

As imagens mantêm a numeração dos ficheiros em `PropertyManagerFL.UI/wwwroot/images/App/` (`PropertyManagerFL_1.png` … `_41.png`), pelo que a ordem dos grupos abaixo não é estritamente numérica.

**Ver também:** [README](../README.md) · [Ajuda](../PropertyManagerFL.UI/docs/Help.md) · [Guia de operações](../PropertyManagerFL.UI/docs/GuiaOperacoes.md) · [Instalação num PC novo](INSTALL-NEW-PC.md)

## Índice

1. [Visão geral](#1-visão-geral)
2. [Dia a dia](#2-dia-a-dia)
3. [Rendas, IRS e cálculos](#3-rendas-irs-e-cálculos)
4. [Documentos e comunicação](#4-documentos-e-comunicação)
5. [Configuração e administração](#5-configuração-e-administração)
6. [Acesso](#6-acesso)
7. [Arquitetura e fluxos](#7-arquitetura-e-fluxos)
8. [Relatórios, contabilidade e litígios](#8-relatórios-contabilidade-e-litígios)

---

## 1. Visão geral

**1.** Mapa de módulos da aplicação — imóveis e frações, inquilinos e fiadores, arrendamentos e litígios, rendas e IRS, despesas, relatórios e contabilidade, cartas e documentos, comunicação e agenda, calculadoras e mapas, e administração e backups — sobre Blazor Server, API ASP.NET Core, SQL Server e publicação IIS + GitHub Actions.

![Visão geral dos módulos e da stack](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_1.png)

**2.** A mesma visão de módulos numa variante de apresentação, com destaque para a ligação entre UI, API e base de dados.

![Mapa de módulos — variante de apresentação](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_2.png)

## 2. Dia a dia

**3.** **Início** — painel do ano corrente com pagamentos em dívida, painel de despesas e rendas aumentadas, e comparação com o ano anterior.

![Início — painel do ano corrente](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_3.png)

**4.** **Imóveis** — carteira de imóveis e frações com morada, valor e estado.

![Imóveis e frações](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_4.png)

**28.** **Mapa** — localização dos imóveis e sincronização de limites.

![Mapa dos imóveis](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_28.png)

**5.** **Inquilinos** — registos, contactos, documentação em falta e valores associados.

![Inquilinos e fiadores](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_5.png)

**6.** **Arrendamentos** — contratos com datas de início e fim, estado e histórico.

![Arrendamentos](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_6.png)

**7.** **Despesas** — lançamentos por categoria (manutenção, seguro, condomínio, outros) e por imóvel.

![Despesas por imóvel](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_7.png)

**8.** **Pagamentos** — rendas do período com data, valor e situação.

![Pagamentos de rendas](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_8.png)

**27.** **Confirmar pagamentos** — liquidação de rendas com valor previsto, valor pago e valor em falta.

![Confirmar pagamentos](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_27.png)

## 3. Rendas, IRS e cálculos

**16.** **Processamento mensal de rendas** — histórico de processamentos com valor, taxa de IRS, valor retido e valor líquido.

![Processamento mensal de rendas](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_16.png)

**9.** **Calculadora IMI** — estimativa do IMI a partir do VPT e do coeficiente municipal.

![Calculadora IMI](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_9.png)

**19.** **Calculadora VPT** — estimativa do valor patrimonial tributário.

![Calculadora VPT](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_19.png)

**18.** **Coeficientes de atualização** — coeficientes anuais, legislação aplicável e data de aplicação.

![Coeficientes de atualização de rendas](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_18.png)

**17.** **Cartas de atualização de rendas** — gestão das cartas de atualização (emissão e histórico).

![Cartas de atualização de rendas](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_17.png)

## 4. Documentos e comunicação

**10.** **Documentação** — documentos do imóvel e do contrato (caderneta predial, contrato, certificado energético, apólice, cartas), com validade e associação.

![Documentação](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_10.png)

**25.** **Modelos de cartas** — editor dos modelos com campos de substituição e pré-visualização da carta.

![Modelos de cartas](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_25.png)

**11.** **Mensagens** — registo de comunicações com inquilinos e condomínio, incluindo comprovativos e alterações de IBAN.

![Mensagens](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_11.png)

**12.** **Agenda** — compromissos do mês (visitas, reuniões e prazos).

![Agenda](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_12.png)

**13.** **Notificações** — centro de alertas com sugestão de ação; cada aviso pode ser concluído ou reaberto.

![Centro de notificações](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_13.png)

**14.** **Contactos** — contactos principais (inquilinos, imobiliária, condomínio), quotas e reuniões.

![Contactos](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_14.png)

## 5. Configuração e administração

**20.** **Definições** — configuração da aplicação: proprietário, modelos, coeficientes de atualização e de IMI, tabelas de apoio e integração de e-mail.

![Definições](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_20.png)

**24.** **Senhorio** — dados fiscais e bancários do senhorio usados nos contratos e nas cartas.

![Dados do senhorio](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_24.png)

**15.** **Tipos de despesa** — catálogo de categorias usado no lançamento de despesas.

![Tipos de despesa](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_15.png)

**29.** **Tabelas de apoio** — listas de referência (distritos, tipos de imóvel, tipologias e outras).

![Tabelas de apoio](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_29.png)

**23.** **Logs** — visualizador de registos (informação e avisos) para diagnóstico.

![Visualizador de logs](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_23.png)

**21.** **Backup da base de dados** — backup completo com confirmação da operação.

![Backup da base de dados](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_21.png)

**22.** **Backup de ficheiros** — documentos e imagens, com indicação do progresso.

![Backup de ficheiros](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_22.png)

## 6. Acesso

**26.** **Iniciar sessão** — autenticação da UI, com opção de registo de um novo utilizador.

![Iniciar sessão](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_26.png)

## 7. Arquitetura e fluxos

**30.** **Mapa de funcionalidades** — como os módulos se ligam num só sistema.

![Mapa de funcionalidades](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_30.png)

**31.** **Ciclo de vida do arrendamento** — do imóvel arrendável ao arquivo, com estados e ações em cada etapa, incluindo o bloqueio da fração por litígio.

![Ciclo de vida do arrendamento](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_31.png)

**32.** **Ciclo financeiro mensal** — da configuração à exportação contabilística, mês após mês.

![Ciclo financeiro mensal](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_32.png)

**33.** **Centro de notificações e automações** — cada alerta é uma tarefa com sugestão de ação; o SignalR empurra novos alertas.

![Centro de notificações e automações](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_33.png)

**34.** **Como tudo interage** — fluxo de dados e retorno de ações entre os módulos.

![Como tudo interage](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_34.png)

**35.** **Dashboard executivo** — rendas recebidas, dívida, IRS retido, valor líquido e resumo da carteira num só ecrã.

![Dashboard executivo](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_35.png)

## 8. Relatórios, contabilidade e litígios

**36.** **Litígios** — dossiês por fração + inquilino com referência automática, estados, acontecimentos, ações, documentos anexos e exportação do dossier em PDF.

![Litígios](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_36.png)

**37.** **Exportação para contabilidade** — perfil CSV/XLSX, período, pré-visualização com fecho validado, mapeamento de contas e exportação com histórico de lotes.

![Exportação para contabilidade](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_37.png)

**38.** **Rent roll** — contratos ativos com fração, inquilino, renda, caução, datas, estado de pagamento e último aumento; exportação CSV, Excel ou PDF.

![Rent roll](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_38.png)

**39.** **Mapa anual** — rendimentos por fração e despesas por categoria, mês a mês, com totais do ano e exportação CSV, Excel ou PDF.

![Mapa anual](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_39.png)

**40.** **Avaliações** — histórico de valores por fração; a avaliação mais recente atualiza o valor atual usado em IMI/VPT e seguros.

![Avaliações](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_40.png)

**41.** **Início — Resumo da carteira** — ocupação, antiguidade da dívida, maiores devedores, próximos vencimentos, contratos a terminar e fluxo mensal recebido vs despesas.

![Início — Resumo da carteira](../PropertyManagerFL.UI/wwwroot/images/App/PropertyManagerFL_41.png)
