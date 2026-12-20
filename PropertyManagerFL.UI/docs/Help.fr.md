# Manuel utilisateur — Property Manager

> Guide pratique de l’application **Property Manager** : immeubles, unités, locataires, baux, loyers, paiements, dépenses, documents, messages, agenda et administration.
>
> Destiné au seul utilisateur de l’application. Aucune connaissance en programmation n’est nécessaire.
>
> 💡 Ce manuel est disponible **dans l’application** : cliquez sur le bouton `?` dans la **barre supérieure** pour l’ouvrir dans une boîte de dialogue, sans quitter la page en cours.
>
> 💡 Le bouton avec l’**icône de livre**, à côté de `?`, ouvre le **Guide des opérations** — un complément plus court, centré sur les loyers impayés ou partiels et le fonctionnement des alertes.

---

## Sommaire

- [Portée et limites (Portugal)](#portée-et-limites-portugal)
- [1. Premiers pas](#1-premiers-pas)
- [2. Vue d’ensemble et navigation](#2-vue-densemble-et-navigation)
- [3. Tableau de bord](#3-tableau-de-bord)
- [4. Immeubles](#4-immeubles)
- [5. Unités](#5-unités)
- [6. Locataires](#6-locataires)
- [7. Baux](#7-baux)
  - [7.6 Litiges (dossier)](#76-litiges-dossier)
- [8. Loyers et paiements](#8-loyers-et-paiements)
- [9. Dépenses](#9-dépenses)
- [10. Contacts, propriétaire et documents](#10-contacts-propriétaire-et-documents)
- [11. Messages, notifications et agenda](#11-messages-notifications-et-agenda)
- [12. Modèles de lettres](#12-modèles-de-lettres)
- [13. Calculateurs et cartes](#13-calculateurs-et-cartes)
- [14. Administration](#14-administration)
- [15. Dépannage](#15-dépannage)
- [16. Questions fréquentes](#16-questions-fréquentes)
- [Annexe A — Routes principales](#annexe-a--routes-principales)

---

## Portée et limites (Portugal)

> **Cette application est destinée au Portugal.** L’interface et les modèles existent en quatre langues, mais les règles fiscales, registrales et les coefficients sont portugais. Traduire l’interface ou un modèle ne change pas la juridiction.

- **Ce n’est pas un conseil professionnel.** Confirmez les valeurs, délais et obligations avec un comptable, un avocat, l’administration fiscale portugaise, la mairie ou le registre foncier.
- **Monnaie.** Les montants sont toujours en euros, quelle que soit la langue : le symbole est `€` et les séparateurs/ordre suivent la culture active.
- **L’IMI et le VPT sont des estimations.** Le VPT officiel figure sur la Caderneta Predial ; l’IMI dépend du coefficient municipal et peut inclure des exonérations/réductions que l’application n’applique pas. Le coefficient est mis à jour manuellement.
- **IRS et revenus.** Le taux est configurable et ne distingue pas les résidents des non-résidents ; il ne remplace pas les déclarations fiscales. Les seuils minimaux de revenu annuel et mensuel au titre de l’IRS (impôt portugais sur le revenu des personnes physiques) utilisés par l’application sont configurables par l’installation, doivent être révisés chaque année et ne sont pas des valeurs légales permanentes.
- **Coefficients de loyer et lettres.** Le coefficient annuel est saisi manuellement ; les délais des lettres et les règles de renouvellement/révocation sont configurables mais ne valident pas juridiquement l’acte.
- **Données portugaises.** Les NIF portugais sont validés ; un identifiant fiscal étranger peut être refusé. Caderneta Predial/Matriz, certificat énergétique, inspection du gaz, licence et assurance sont des registres informatifs — vérifiez leur validité légale.
- **Ce que l’application ne fait pas.** Elle n’émet pas de factures certifiées/justificatifs électroniques/e-fatura/SAF-T, ne déclare pas les baux à l’administration fiscale, ne soumet pas l’IMI/IRS et ne gère pas le recouvrement ou l’expulsion. Les encaissements sont des registres internes.
- **Données personnelles.** L’application conserve les NIF, pièces d’identité, revenus et documents ; les sauvegardes contiennent des données personnelles. Limitez l’accès, définissez une durée de conservation et notez que l’archivage ne supprime pas.

> Ces limites s’appliquent en particulier aux sections 5 (unités), 6 (locataires), 7 (baux), 12 (modèles de lettres), 13 (calculateurs) et 14.2 (sauvegardes).

---

## 1. Premiers pas

### 1.1 Se connecter

1. Ouvrez l’adresse de l’application dans votre navigateur.
2. Saisissez votre **adresse e-mail** et votre **mot de passe**.
3. Cliquez sur **Se connecter**.
4. Si vous n’avez pas encore de compte, utilisez le lien d’**inscription** sur l’écran d’authentification (dans certaines installations, le compte est créé par l’administrateur).

### 1.2 Choisir la langue

1. Dans la barre supérieure, utilisez le **sélecteur de langue**.
2. Choisissez **Portugais**, **Anglais**, **Espagnol** ou **Français**.
3. Le choix est enregistré dans les paramètres de l’application et recharge l’interface.

> 💡 Le contenu que vous saisissez (noms, adresses, descriptions) **n’est pas traduit** : seule l’interface l’est. Vous pouvez avoir l’interface en français et vos données en portugais.
>
> 📄 **Langue de l’interface ≠ langue des documents.** Les contrats et lettres émis sont toujours en **portugais**, qui est la version qui prévaut. La langue de l’interface ne change que les menus et les textes à l’écran. Dans **Modèles de lettres**, vous pouvez consulter chaque modèle en PT/EN/ES/FR ; les versions traduites sont marquées comme **traductions de courtoisie** (filigrane et pied de page) et ne remplacent pas la version portugaise.

### 1.3 Configurer le Propriétaire (bailleur)

Le **Propriétaire** est le bailleur unique — l’utilisateur réel de l’application. C’est la personne propriétaire des immeubles, l’**expéditeur** de toutes les lettres et le **premier comparant** des contrats. Dans une nouvelle installation, commencez ici : tant que le nom, l’adresse ou le code postal manquent, la création de baux est bloquée.

1. Dans le menu latéral, ouvrez **Propriétaire** (`/ProprietarioPage`).
2. Renseignez les données personnelles : **Nom**, **Adresse**, **Code postal** (texte libre, ex. : `2870-348 Montijo`), **Naturel de**, **Date de naissance**, **État Civil**, **Documentation**, **Validité**, **NIF** et, le cas échéant, **IBAN**, **Contacts** et **e-mail**.
3. Cliquez sur **Enregistrer**. Si les champs sont valides, la confirmation des données (création/modification) est demandée ; **Oui** enregistre, **Non** revient au formulaire.
4. Si un champ manque ou n’est pas valide, une fenêtre de validation liste les erreurs ; corrigez les champs indiqués et enregistrez à nouveau.
5. Une fois l’enregistrement réussi, vous revenez aux **Paramètres** (`/admin/appsettings`).

> 💡 Il n’existe qu’**un seul** enregistrement de Propriétaire. N’en créez pas un second : ces données constituent l’expéditeur de toutes les lettres (`NomeSenhorio`, `MoradaSenhorio`, `CodigoPostalSenhorio`) et le premier comparant du contrat.

### 1.4 Créer votre premier immeuble

1. Dans le menu latéral, ouvrez **Immeubles** (`/imoveis`).
2. Cliquez sur **Nouveau** (le bouton vert avec `+`).
3. Renseignez les informations d’identification et l’**adresse** de l’immeuble.
4. Cliquez sur **Enregistrer**.

### 1.5 Créer votre première unité

1. Ouvrez **Immeubles** et sélectionnez l’immeuble souhaité.
2. Ajoutez une **unité**, par exemple un appartement ou une boutique.
3. Renseignez l’identification de l’unité, le **loyer**, le **type** et la **situation**.
4. Vous pouvez téléverser des **images** de l’unité dans le gestionnaire d’images (`/fracoes/imagesmanager`).

### 1.6 Créer votre premier locataire

1. Dans le menu latéral, ouvrez **Locataires** (`/inquilinos`).
2. Cliquez sur **Nouveau** et renseignez les données personnelles et les coordonnées.
3. Le cas échéant, associez un **garant**.
4. Enregistrez.

### 1.7 Créer votre premier bail

1. Ouvrez **Baux** (`/arrendamentos`).
2. Cliquez sur **Nouveau**.
3. Associez l’**unité** et le **locataire**, puis indiquez la date de début, la durée et le montant du loyer.
4. Enregistrez. À partir de là, vous pouvez générer le contrat et les lettres associées.

### 1.8 Tableau « je veux faire X → je vais à Y »

| Je veux… | Je vais à… | Route |
|---|---|---|
| Voir le résumé général | Accueil | `/` |
| Configurer les données du bailleur | Propriétaire | `/ProprietarioPage` |
| Gérer les immeubles | Immeubles | `/imoveis` |
| Gérer les unités et les images | Immeubles → unité | `/fracoes/viewunits` |
| Gérer les locataires | Locataires | `/inquilinos` |
| Gérer les baux | Baux | `/arrendamentos` |
| Traiter les loyers mensuels | Paiements → Traiter les loyers | `/monthlyrentprocessing` |
| Saisir un paiement | Paiements → Maintenance | `/recebimentos/manutencao` |
| Gérer les dépenses | Dépenses → Maintenance | `/despesas/manutencao` |
| Modifier les lettres | Administration → Modèles de lettres | `/LetterTemplates` |
| Voir les notifications | Cloche dans la barre supérieure | `/notifications` |
| Ouvrir l’agenda | Agenda | `/scheduler` |
| Paramètres et sauvegardes | Maintenance | `/admin/appsettings` |

---

## 2. Vue d’ensemble et navigation

### 2.1 Barre supérieure

Elle contient :

- Le bouton d’**ouverture/fermeture du menu latéral**.
- Le nom de l’application.
- Le bouton d’**aide** (`?`) — ouvre ce manuel sans quitter la page.
- Le bouton avec l’**icône de livre** — ouvre le **Guide des opérations** (loyers impayés, paiements partiels et alertes).
- La **cloche de notifications**.
- Le **sélecteur de langue**.
- Le **nom d’utilisateur** (lien vers la gestion du compte).
- Le bouton de **thème clair/sombre**.
- L’option de **déconnexion**.

### 2.2 Menu latéral

Le menu est organisé en groupes :

- **Général** — Accueil, Immeubles, Locataires, Baux, Dépenses, Paiements, Calculateurs, Contacts, Documents, Messages et Agenda.
- **Administration / maintenance** — Journaux, Paramètres, Sauvegarde de la base de données et Sauvegarde des fichiers.

Les groupes avec des sous-éléments se déplient/replient au clic. L’élément actif est mis en évidence.

### 2.3 Grilles

Presque toutes les listes utilisent une grille avec une barre d’outils. Les opérations les plus courantes sont :

| Action | Comment |
|---|---|
| Rechercher | Zone de recherche dans la barre d’outils |
| Trier | Cliquer sur l’en-tête d’une colonne |
| Exporter | `PdfExport` ou `ExcelExport` dans la barre d’outils |
| Déplier/replier les lignes | Boutons de dépliage/repliage dans la barre |
| Créer | Bouton **Nouveau** |
| Modifier / supprimer | Boutons sur la ligne ou menu contextuel |

> 💡 Dans certaines grilles, un clic droit ouvre un **menu contextuel** avec des actions rapides (lettres de retard, mise à jour des loyers, etc.).

---

## 3. Tableau de bord

La page d’accueil (`/`) présente les indicateurs généraux : résumé des immeubles, locataires, baux, loyers et dépenses, ainsi que les alertes et l’activité récente.

- Utilisez les cartes pour accéder directement à la zone correspondante.
- Si un chiffre n’est pas à jour, rechargez la page (F5).
- Les **alertes** du tableau de bord sont les mêmes que celles de la cloche de notifications : ce ne sont pas des avertissements différents par page.

---

## 4. Immeubles

Page : **Immeubles** (`/imoveis`). Une vue alternative est également disponible sur `/properties`.

### 4.1 Qu’est-ce qu’un immeuble

L’**immeuble** est le niveau supérieur : un bâtiment, une maison ou un ensemble. Les **unités** se trouvent à l’intérieur.

### 4.2 Créer et modifier

1. Cliquez sur **Nouveau**.
2. Renseignez l’identification et l’adresse.
3. Enregistrez.
4. Pour modifier, utilisez le bouton d’édition sur la ligne de la grille.

### 4.3 Exporter et rechercher

La grille permet de rechercher, trier et exporter au format PDF. Lorsqu'un immeuble est sélectionné, **Exporter en PDF** génère le **Résumé de l'Immeuble** : l'en-tête avec la photo et les données de l'immeuble, suivi d'une fiche par unité actuelle (non aliénée) avec type, typologie, étage/côté, loyer, surfaces, salles de bain, équipements cochés, certification énergétique, état de conservation, article de matrice, permis d'habitation et remarques. Les unités aliénées ne sont pas incluses.

---

## 5. Unités

Pages : **Unités** (`/fracoes/viewunits`) et **Gestionnaire d’images** (`/fracoes/imagesmanager`).

### 5.1 Qu’est-ce qu’une unité

Une **unité** est une division à l’intérieur de l’immeuble, par exemple un appartement, une boutique ou un garage. Le **bail** et le **loyer** sont associés à l’unité.

### 5.2 Champs principaux

- Identification et description.
- **Type d’unité** et **situation** (par exemple disponible ou louée).
- **Loyer** et valeur de l’**impôt municipal sur les biens immobiliers (IMI)**.
- **Assurance** associée.
- **Active / inactive**.

> 💡 Lorsque vous décochez **Active**, le **statut** passe automatiquement à **Réservée** : une unité inactive ne peut pas rester « Louée ». La réactiver la fait passer à **Libre**.

### 5.3 Images

1. Ouvrez le gestionnaire d’images (`/fracoes/imagesmanager`).
2. Sélectionnez l’unité.
3. Téléversez une ou plusieurs images.
4. Confirmez le téléversement ; les images sont disponibles dans la vue de l’unité.

> 💡 Si le téléversement échoue avec `Access to the path ... is denied`, le dossier de téléversement du serveur n’est pas accessible en écriture : demandez à l’administrateur de corriger les autorisations IIS.

---

## 6. Locataires

Page : **Locataires** (`/inquilinos`).

### 6.1 Créer un locataire

1. Cliquez sur **Nouveau**.
2. Renseignez le **nom**, les **coordonnées** et les données d’identification.
3. Le cas échéant, associez un **garant**.
4. Enregistrez.

### 6.2 La fiche du locataire

La fiche regroupe :

- Les données personnelles et les coordonnées.
- Les **documents** téléversés (`DocumentosInquilino`).
- Le **solde courant** (`SaldoCorrenteInquilino`) : ce qui est dû ou ce qui est en crédit.
- Les baux associés.

### 6.3 Mettre à jour le montant du loyer

Deux possibilités :

- **Manuellement** : dans **Baux**, sélectionnez le bail et choisissez **Mettre à jour le montant du loyer** dans la barre d’outils (ouvre `/updaterentvalue/{id}` pour le locataire du bail). Dans la boîte de dialogue, vous pouvez choisir l’**année du coefficient** ; le nouveau montant est `loyer × coefficient`, arrondi au centime.
- **Par lettre** : via **Baux → Mise à jour des loyers** (`/updaterentsletter`).

> ℹ️ La lettre d’actualisation des loyers générée depuis **Baux** utilise l’augmentation manuelle la plus récente du locataire et le coefficient de son **année de référence**. La période valide va de `Data_Fim - PrazoEnvioCartaAumento` jusqu’à `Data_Fim` (inclus) ; en dehors, un avertissement non bloquant s’affiche. Un délai de `0` désactive l’avertissement.

### 6.4 Lettres rapides

Le menu contextuel du locataire permet de générer directement :

- **Lettre de retard de paiement**.
- **Lettre de révocation / opposition au contrat**.
- **Lettre de mise à jour des loyers**.

> ⚠️ Avant de générer une lettre, vérifiez que les données du bail et du locataire sont correctes : la lettre utilise les valeurs enregistrées.

> ℹ️ Le bail généré utilise l'**IBAN** du propriétaire, la **caution** définie dans les Paramètres (loyer × mois) et la **validité du certificat énergétique** (date d'émission de l'unité + années configurées).

> ℹ️ Les documents émis sont toujours en **portugais** et utilisent le modèle `_Portugues` ; les montants sont toujours en **euros**. La langue par défaut dans **Administration → Paramètres** n’affecte que l’interface. Pour consulter un modèle dans une autre langue, utilisez **Modèles de lettres → Langue du document** : les versions EN/ES/FR sont des traductions de courtoisie, signalées par un filigrane et un pied de page, et la version portugaise prévaut. Il n’est pas nécessaire de changer la langue de l’application pour émettre des documents en portugais.

### 6.5 Archiver un locataire ou un garant

- Le bouton de la grille à l’icône de boîte est passé de **Supprimer** à **Archiver**. L’opération met `Ativo=0` et ajoute une note avec la date de la décision ; elle ne supprime aucun enregistrement.
- Les baux, reçus, documents, historique et notifications restent consultables, y compris les anciens contrats.
- Un locataire ou un garant ayant un bail actif ne peut pas être archivé : terminez d’abord le bail. L’enregistrement reste dans la grille avec le champ **Actif** décoché.
- La liste **Locataires** n’affiche que les **Actifs** par défaut ; utilisez **Tous** pour voir les archivés et **Réactiver** (icône de flèche) pour les remettre en actif. Archiver un enregistrement déjà archivé affiche seulement un avis et ne modifie rien.

### 6.6 Retirer une fraction du patrimoine

Dans **Biens**, utilisez **Retirer du patrimoine** sur la fraction. La fraction passe en historique, en lecture seule ; rien n’est supprimé. Les baux, locataires, paiements, dépenses et documents sont conservés, et les loyers reçus restent dans les statistiques. Le retrait n’est permis qu’en l’absence de bail actif, de dette ou de lot en attente. Il est définitif et irréversible. La grille des Biens affiche tous les biens et indique s'ils sont **Actifs** ou en **Historique** (patrimoine) ; l'occupation est indiquée au niveau de la fraction. Les fractions hors patrimoine sont en lecture seule.

---

## 7. Baux

Page : **Baux** (`/arrendamentos`).

### 7.1 Qu’est-ce qu’un bail

Un bail relie un **locataire** à une **unité**, avec une date de début, une durée et un montant de loyer. L’application avertit lorsqu’un contrat arrive à échéance ou lorsque des loyers sont en retard.

### 7.2 Créer un contrat

Deux boutons sont disponibles selon que le contrat existe déjà ou non :

| Bouton | Quand l’utiliser | Ce que l’application fait à l’enregistrement |
|---|---|---|
| **Nouveau** | Contrat qui commence maintenant et n’a pas encore d’historique dans l’application. | Crée le bail et génère automatiquement le premier loyer et la caution. Le solde courant du locataire est mis à jour avec les paiements initiaux. La durée, le renouvellement automatique, les justificatifs et la caution suivent **Administration → Paramètres**. |
| **Existant** | Contrat déjà signé ou en cours dont l’historique n’est pas enregistré dans l’application. | Ne génère pas le loyer ni la caution initiaux. Demande la **date du dernier paiement**, calcule le montant déjà dû et permet de cocher **Paiements à jour** ou d’indiquer le montant **Manquant** ; ce montant est enregistré dans le compte courant du locataire comme solde à la date. |

**Nouveau**

1. Cliquez sur **Nouveau**.
2. Sélectionnez l’**unité** et le **locataire**.
3. Saisissez la **date de début**, la **durée** et le **montant du loyer**.
4. Enregistrez.

**Existant**

1. Cliquez sur **Existant**.
2. Sélectionnez l’**unité** et le **locataire** et indiquez la **date de début** réelle du contrat.
3. Indiquez la **date du dernier paiement** (elle doit être récente : à partir du 1er jour du mois d’il y a deux mois).
4. Si les paiements sont à jour, cochez **Paiements à jour** ; sinon, confirmez le montant **Manquant**.
5. Enregistrez.

> ℹ️ À la fin, dans les deux cas, l’application demande si vous voulez **Émettre le contrat**. Avec **Existant**, cela sert à enregistrer le document déjà signé ; le bail est enregistré même si vous ne l’émettez pas.

> ⚠️ L’unité ne peut pas avoir un autre bail actif enregistré. **Existant** ne remplace pas **Nouveau** pour les contrats nouveaux : il ne crée pas le loyer ni la caution initiaux.

> ⚠️ Pour créer ou enregistrer un bail, un propriétaire, un bien, une unité et un locataire doivent être enregistrés. Tant qu’ils manquent, les boutons **Nouveau**, **Existant** et **Enregistrer** sont désactivés et un avertissement est affiché.

### 7.3 Actions dans la grille

La barre d’outils et le menu contextuel permettent de :

- **Émettre le contrat** — pour les baux actifs, génère le contrat et enregistre le document ; permet aussi de le régénérer lorsque le contrat est marqué comme émis mais qu’aucun document n’est enregistré.
- **Voir le contrat** (`Voir le contrat`).

> ℹ️ L’émission exige un propriétaire, une unité et un locataire valides. Si le bail a un garant, les données du garant doivent également être valides ; si une donnée obligatoire manque, l’application affiche une erreur et laisse le bail inchangé. Si le bail n’a pas de garant, le bloc du tiers est omis dans le document généré ; lorsqu’il existe, le NIF du garant est renseigné.

> ℹ️ Pendant la génération du contrat, l’application bloque les actions et indique l’étape en cours. À la fin, elle affiche toujours le résultat : contrat émis ou erreur. En cas d’erreur, le message inclut une référence (Ref.) pour retrouver l’entrée dans **Administration → Logs**.
- **Prolonger la durée du contrat**.
- **Mettre à jour le montant du loyer** (modifie le loyer de l’unité, utilisé par le traitement mensuel).
- **Mettre à jour les loyers** et générer la lettre correspondante.
- Consulter le **solde courant du locataire** dans la fiche du locataire.

> Dans **Historique**, seul **Voir le contrat** est disponible, et uniquement si le contrat a été émis ; les actions qui modifient le bail nécessitent un bail actif.

### 7.4 Terminer un bail (archivage)

1. Dans la vue **Actifs** (par défaut), sélectionnez un bail actif.
2. Cliquez sur **Terminer le contrat** dans la barre d’outils — le bouton n’est actif que lorsqu’un bail actif est sélectionné.
3. Indiquez la **date de sortie**, le **motif** et, si vous le souhaitez, des **notes** ; confirmez.
4. Le bail passe dans **Historique**. Dans **Tous**, la colonne **État** indique quels baux sont actifs et lesquels sont historiques.

Terminer est une opération **transactionnelle** : elle fixe la date de sortie, libère l’unité, écrit l’historique et ajoute `Contrato já não está ativo; decisão tomada em <date>` aux notes du bail, du locataire et du garant éligible. Rien n’est supprimé — locataires, garants et baux restent consultables. Le locataire est archivé ; le garant ne l’est que s’il n’a pas d’autre bail actif.

> ⚠️ Des loyers impayés **n’empêchent pas** la fin du bail, mais déclenchent une alerte d’avertissement, avec une suggestion de régularisation.

> ℹ️ Le dialogue affiche aussi un avertissement non bloquant sur la **lettre de révocation** : il utilise les délais configurés pour l’envoi et la réponse et demande confirmation en l’absence de lettre envoyée, si la réponse est en retard ou si la lettre a été envoyée trop tard. La date du bail n’est jamais modifiée automatiquement.

> 💡 `Data_Fim` n’est pas modifiable. Le **renouvellement automatique** génère uniquement une alerte de confirmation ; il ne change jamais la date silencieusement. Pour modifier le terme, sélectionnez le bail dans **Baux** et utilisez **Prolonger la durée du contrat** dans la barre d’outils. Chaque action ajoute la durée du contrat à la `Data_Fim` actuelle ; si le terme est dépassé depuis plusieurs années, plusieurs actions peuvent être nécessaires.

### 7.5 Coefficients de mise à jour

Dans **Baux → Coefficients** (`/updatecoefficients`), vous pouvez gérer les coefficients utilisés pour calculer les mises à jour annuelles du loyer.

> ℹ️ L’**année** comporte 4 chiffres et le coefficient doit être compris entre 0 et 10 (jusqu’à 5 décimales) ; le séparateur décimal accepté est `.` ou `,`. En cas d’échec de l’enregistrement, le message affiche le motif et un ID de corrélation : recherchez cet ID dans les journaux de l’application.

> ℹ️ Dans **Mettre à jour le montant du loyer**, vous pouvez choisir l’**année du coefficient** (l’année en cours par défaut). Le montant proposé est `loyer × coefficient`, arrondi au centime (ex. : 400 € × 1,0256 = 410,24 €). L’avertissement « déjà mis à jour » est vérifié pour l’année de référence choisie.

> 💡 Selon la configuration de l’installation, le menu *Baux* peut apparaître avec des sous-menus (Maintenance et Mise à jour des loyers) au lieu d’un seul élément.

### 7.6 Litiges (dossier)

Page : **Litiges** (`/litigios`).

Un litige est un **dossier par lot + locataire** — pas par bail. Un dossier existant ne disparaît pas lorsque le bail passe en **Historique** : il reste dans **Litiges** pour consultation (et pour modification, s’il est encore ouvert). **Impossible de créer un nouveau dossier à partir d’un bail en Historique** — **Nouveau litige** exige un lot loué avec un bail actif. Chaque dossier a une référence automatique `LIT-AAAA-NNN`, une catégorie, un motif, une date de début, un état et des notes.

N’ouvrez un litige que lorsque la situation ne se règle pas à l’amiable — par exemple, des loyers impayés sans accord, un manquement aux travaux ou le refus de libérer le lot à la fin du bail après la lettre de révocation. Un échéancier de paiement peut être suivi dans **Paiements → Maintenance** avec des paiements partiels, sans dossier. Si un dossier est ouvert puis un accord intervenu, clôturez-le comme **Résolu — Reste loué**. L’application n’enregistre pas qui a gagné ou perdu : utilisez le **motif** et les **notes** pour l’issue. La lettre de révocation et les alertes **n’ouvrent pas de dossiers automatiquement**.

1. Dans **Litiges**, cliquez sur **Nouveau litige**.
2. Choisissez la **propriété** (uniquement les propriétés actives avec des lots loués) puis le **lot loué** de cette propriété ; le **locataire** est purement informatif et est rempli à partir du bail actif du lot.
3. Choisissez la **catégorie** (la liste se gère dans **Catégories**), indiquez le **motif** et la **date de début** (elle ne peut pas être future).
4. Enregistrez.

Règles :

- Il ne peut exister qu’**un dossier ouvert par lot + locataire** ; plusieurs motifs vivent dans le même dossier. Les dossiers d’autres locataires, d’anciens locataires ou déjà clos peuvent coexister.
- La création d’un **nouveau litige** est limitée aux **lots loués** (avec un bail actif) ; les situations postérieures à la fin du bail ne sont pas traitées dans cette application. Les dossiers existants restent consultables/modifiables, même après le passage du bail en **Historique**.
- Tant qu’il existe un dossier ouvert du **locataire/bail actuel**, le lot est bloqué pour la modification et la suppression (**En litige**) ; les loyers, paiements et reçus continuent de fonctionner. Un dossier d’un ancien locataire **ne bloque pas** le lot.
- **États** : **Ouvert**, **En négociation**, **En traitement**, **En phase judiciaire** (ouverts) et **Résolu** / **Sans résolution** (clos). Entre les états ouverts, vous pouvez passer librement.
- La clôture se fait avec **Résoudre le litige** : choisissez l’état (**Résolu** ou **Sans résolution**), la date de clôture (entre le début, le dernier événement non annulé et aujourd’hui) et, le cas échéant, le **résultat** : **Reste loué** ou **Le lot est devenu libre** — ce dernier termine le bail par le flux normal de fin de bail. Le résultat décrit le sort du lot, non le gagnant : **Reste loué** couvre aussi un accord avec le locataire et **Le lot est devenu libre** ne nécessite pas de décision de justice. Vous pouvez saisir des **notes de clôture**. Un dossier clos **ne se rouvre pas** et devient en lecture seule.
- **Événements** (dans le dossier) : type **Note**, **Communication**, **Tribunal**, **Paiement** ou **Autre**, avec une date (jamais avant le début du dossier) et une description. Ils sont modifiables tant que le dossier est ouvert, mais **ne sont jamais supprimés** : utilisez **Annuler l’événement** et indiquez le motif ; l’événement reste enregistré comme annulé.
- **Actions** : tâches du dossier (ex. « envoyer une lettre recommandée »), avec description, date limite facultative et, en option, **Événement associé**. Cette liste affiche les événements du dossier qui ne sont pas annulés (format `date - description`) ; si le dossier n’a pas encore d’événements, la liste n’affiche que **Aucun événement associé** et une indication pour créer d’abord un événement dans **Événements**. Choisissez **Aucun événement associé** pour retirer le lien. Si l’événement associé est annulé, il reste visible dans la liste, marqué **(annulé)**. Les actions restent **En attente** jusqu’à être marquées **Terminées** ou **Annulées** ; celles dont la date limite est dépassée apparaissent **en retard** et un dossier ne peut pas être clôturé tant qu’il y a des actions en attente.
- **Documents** : cliquez sur **Joindre un document**, saisissez une description (facultative) et choisissez le fichier jusqu’à **20 Mo** (PDF, Word, Excel, texte, images, e-mail `.msg`/`.eml` et `.zip`) ; l’envoi est immédiat. Le même nom de fichier ne peut pas être répété dans un dossier. Les PDF s’ouvrent dans le visualiseur de l’application ; supprimer un document efface l’enregistrement et le fichier.
- **Catégories** : gérées dans **Catégories** ; une catégorie inactive n’apparaît plus pour les nouveaux dossiers mais reste sur les dossiers existants et ne peut pas être désactivée tant qu’elle est utilisée.
- **Lettres du bail** : le détail du dossier affiche les lettres de loyer impayé et de résiliation (envoi et réponse) enregistrées sur le bail ; l’avertissement en haut de la page rappelle qu’elles font partie du dossier.
- Sur les dossiers existants, **Modifier le litige** permet de changer catégorie, motif, notes, état, lot et bail (le bail doit appartenir au lot choisi).
- Après la clôture, données, événements, actions et documents sont **en lecture seule**.
- Le **tableau de bord** en haut affiche le nombre de dossiers par état et les actions en attente/en retard.
- **Exporter en PDF** : dans le détail du dossier, le bouton **Exporter en PDF** génère le dossier complet en PDF (identification, actions, événements, documents et lettres du bail), dans la langue de l’interface, avec un aperçu pour télécharger ou imprimer. Les documents sont listés ; les fichiers ne sont pas intégrés au PDF.
- Depuis l’historique du **locataire** (grille des locataires, onglet **Litiges**) et depuis le **lot** (bouton marteau **En litige** dans la grille des lots), la liste s’ouvre déjà filtrée ; utilisez **Tout afficher** pour effacer le filtre.

**Flux complet (de l’ouverture à la clôture) :**

1. **Ouvrir le dossier** avec **Nouveau litige** (propriété → lot loué → catégorie, motif et date de début).
2. **Enregistrer les événements** dans **Événements** (Note, Communication, Tribunal, Paiement ou Autre), avec date et description ; utilisez **Annuler** avec un motif pour corriger un enregistrement (il n’est jamais supprimé).
3. **Créer des actions** dans **Actions** (tâches/échéances), en reliant éventuellement chacune à un événement ; marquez-les **Terminées** ou **Annulées** quand elles sont faites.
4. **Joindre des documents** avec **Joindre un document** (jusqu’à 20 Mo par fichier) ; les PDF s’ouvrent dans le visualiseur de l’application et supprimer un document efface l’enregistrement et le fichier.
5. **Mettre à jour l’état** entre **Ouvert**, **En négociation**, **En traitement** et **En phase judiciaire** selon l’avancement.
6. **Résoudre le litige** à la fin : choisissez **Résolu** (avec résultat **Reste loué** ou **Le lot est devenu libre**) ou **Sans résolution**, indiquez la date de clôture (pas avant le début ni le dernier événement non annulé, ni dans le futur) et les notes de clôture. Si vous choisissez **Le lot est devenu libre**, le bail est terminé dans la même étape.
7. **Exporter en PDF** à tout moment (ouvert ou clos) pour obtenir le dossier complet ; après la clôture, le dossier est en lecture seule.

---

## 8. Loyers et paiements

Pages : **Paiements → Maintenance** (`/recebimentos/manutencao`), **Traiter les loyers** (`/monthlyrentprocessing`) et **Tableau de bord des paiements** (`/payments/dashboard`).

### 8.1 Saisir un paiement

1. Ouvrez **Paiements → Maintenance**.
2. Cliquez sur **Nouveau** (ou équivalent).
3. Sélectionnez le **locataire**, le **concept**, le **montant** et la **date**.
4. Enregistrez.

La grille permet de rechercher, trier et exporter au format Excel.

### 8.2 Traitement mensuel des loyers

1. Ouvrez **Paiements → Traiter les loyers** (`/monthlyrentprocessing`).
2. Confirmez le **mois/année** et les critères.
3. Vérifiez l’aperçu des loyers à traiter.
4. Confirmez le traitement.

> ⚠️ Le lot est créé avec **tous les loyers marqués comme payés** (`ValorRecebido` = loyer,
> `ValorEmFalta` = 0). Utilisez l’écran de confirmation pour corriger ceux qui n’ont pas payé ou
> n’ont payé qu’une partie : indiquez le montant reçu (0 pour « n’a pas payé », une valeur
> intermédiaire pour un paiement partiel).

> ⚠️ Le traitement par lot crée plusieurs enregistrements à la fois. Vérifiez toujours la liste avant de confirmer.
>
> 💡 Le pas à pas « a tout payé / a payé une partie / n’a pas payé / a payé plus tard » se trouve
> dans le **Guide des opérations** (icône de livre, à côté de `?`).

> ⚠️ Seuls les baux **actifs** et dans leur durée génèrent des loyers. Les baux terminés restent dans l’historique et ne produisent aucun nouveau mouvement.

> ℹ️ Les baux commencent le **1er jour du mois** ; le mois de début est inclus dans le traitement de
> ce mois, à condition que le bail soit actif et que le loyer de l’unité soit renseigné.

> ℹ️ Si aucun bail ni aucune unité n’est enregistré, le bouton **Nouveau** est désactivé et le motif est affiché. La page ne reste plus bloquée sur « Préparation des données ».

> ℹ️ Lors de la génération des loyers pour le mois/année choisi, l’application distingue trois situations : **aucun bail actif**, **baux actifs sans loyer éligible pour la période** (par exemple, des baux dont la date de fin ou de sortie est antérieure au mois) et **une erreur lors de la génération des paiements**. Chaque situation affiche son propre message ; en cas d’erreur, vérifiez les journaux.

### 8.3 Tableau de bord des paiements

Le tableau de bord (`/payments/dashboard`) résume les paiements par période et permet de suivre ce qui a été payé et ce qui reste dû.

Si aucun paiement n’est enregistré, le tableau de bord affiche **Aucune donnée à afficher** au lieu de cartes à zéro et de grilles vides.

Le tableau de bord affiche aussi **Montant net** et **IRS retenu** (impôt portugais sur le revenu) pour l’année en cours et l’année précédente. Le taux en vigueur lors du traitement de chaque mois est enregistré avec ce traitement ; les traitements antérieurs à la migration utilisent `25 %` comme valeur de rattrapage.

### 8.4 Régler les paiements et paiements partiels

Dans la grille **Paiements → Maintenance**, chaque paiement propose deux actions :

- **Régler** (✓) — règle en une seule fois le **montant total restant dû**. Disponible uniquement
  pour les loyers **en retard** ou **partiellement payés** ; un loyer déjà payé n’a rien à régler.
- **Modifier** (✏️) — permet d'enregistrer un **montant payé partiel**. « Restant dû » affiche ce qu'il reste et l'enregistrement passe à **payé partiellement**. Pour « payer comme on peut », modifiez le paiement et indiquez le **total payé à ce jour** (somme des échéances) ; lorsque le montant prévu est atteint, l'enregistrement devient **Payé**.

Pour un **loyer**, l’**icône de corbeille** ne supprime pas l’historique : elle ouvre **« Marquer le
loyer comme non payé »**. La ligne reste, avec `ValorRecebido = 0` et `ValorEmFalta` égal au montant
prévu, et la dette est inscrite dans le compte courant du locataire. Utilisez-la lorsque le locataire
n’a pas payé ; utilisez **Régler** lorsqu’il paie ensuite le montant restant.

> 💡 Le **Guide des opérations** (icône de livre dans la barre supérieure) décrit les quatre
> scénarios du mois de loyers et les limites du traitement.

---

## 9. Dépenses

Pages : **Dépenses → Maintenance** (`/despesas/manutencao`), **Types de dépense** (`/despesas/tipodespesas`) et **Tableau de bord des dépenses** (`/expenses/dashboard`).

### 9.1 Saisir une dépense

1. Ouvrez **Dépenses → Maintenance**.
2. Cliquez sur **Nouveau**.
3. Renseignez la **description**, le **montant**, la **date** et le **type de dépense**.
4. Enregistrez.

### 9.2 Types de dépense

Dans **Types de dépense**, vous pouvez créer, modifier et organiser les catégories utilisées lors de la saisie.

### 9.3 Graphiques

Le tableau de bord affiche les dépenses par type et au fil du temps (graphiques en courbes et en secteurs). Survolez un point pour voir la valeur exacte.

> ℹ️ Le calcul de l’IRS utilise le **taux d’IRS (%)** défini dans les paramètres (25 % par défaut). Les anciennes bases qui enregistraient le taux comme une fraction (`0,25`) sont automatiquement converties en `25`.

---

## 10. Contacts, propriétaire et documents

### 10.1 Contacts

Page : `/contactos`. Enregistre les contacts utiles (administrateurs, copropriétés, fournisseurs, etc.).

### 10.2 Propriétaire

Page : **Propriétaire** (`/ProprietarioPage` ; l’ancienne route `/Proprietario` redirige vers celle-ci). Regroupe les données du **bailleur unique** — l’utilisateur réel de l’application et propriétaire des immeubles.

- **Expéditeur et premier comparant :** ce sont ces données qui remplissent le bloc de l’expéditeur de toutes les lettres (`NomeSenhorio`, `MoradaSenhorio`, `CodigoPostalSenhorio`) et le premier comparant des contrats. Configurez-les avant de créer des immeubles, des unités et des locataires ; sans **nom**, **adresse** et **code postal**, il est impossible de créer des baux.
- **Champs obligatoires :** **Nom** (5 à 60 caractères), **Adresse** (jusqu’à 60), **Code postal** (texte libre ; peut inclure la localité, ex. : `2870-348 Montijo` ; le format n’est pas validé), **Naturel de** (jusqu’à 50), **Date de naissance** (antérieure à aujourd’hui), **État Civil**, **Documentation** (jusqu’à 75), **Validité** et **NIF** (9 chiffres valides). **Contacts** (jusqu’à 20), **e-mail** (jusqu’à 128) et **IBAN** sont facultatifs ; si vous renseignez l’IBAN, il est validé (format et clé de contrôle). Le code postal est utilisé dans les lettres et contrats tel qu’il est saisi (localité comprise) ; le risque du format est assumé par l’utilisateur.
- **Enregistrer :** le bouton **Enregistrer** valide les champs et affiche les erreurs dans une fenêtre dédiée ; si un champ manque ou n’est pas valide, rien n’est enregistré. S’ils sont valides, la confirmation du résumé des données à créer/modifier est demandée ; l’enregistrement n’a lieu qu’après **Oui** et, en cas de succès, vous revenez aux **Paramètres** (`/admin/appsettings`).
- **Un seul enregistrement :** l’application utilise le premier enregistrement de `Proprietarios` ; n’en créez jamais un second. Si des doublons existent dans la base de données, ne les supprimez pas sans confirmation préalable.

### 10.3 Documents

Page : **Documents** (`/documentos`). C’est la **bibliothèque de référence du propriétaire** : un seul endroit pour conserver et consulter les portarias, les règles de mise à jour des loyers, les modifications IRS/IMI, les modèles de lettres et les registres fonciers — l’ancienne version, son évolution et la version actuelle — sans chercher dans chaque fiche de bien ou de locataire. Pour les documents propres à un locataire, utilisez sa fiche.

- **Créer :** **Nouveau** → choisissez la **Catégorie** (Immeubles, Unités, Locataires, Contrats, Paiements, Autres) et le **Type** correspondant (par exemple, *Règles et réglementations*, *Registres fonciers*, modèles et lettres) → remplissez **Titre** et **Synopsis** → téléversez un PDF ou collez l’URL de la page dans le champ **URL**. La catégorie découle du type choisi.
- **Consulter :** en cliquant sur l’icône PDF, un **lien externe** (`http://` ou `https://`) ouvre la page dans un nouvel onglet ; un **PDF téléversé** s’affiche dans le visualiseur de l’application. Le lien copié ou le fichier enregistré est toujours à portée de main.
- **Organiser :** la grille permet de filtrer, grouper, trier et rechercher ; l’exportation produit un PDF de la liste.
- **Évolution :** pour suivre les changements (par exemple, une règle de 2024 et une de 2027), créez une entrée par version et identifiez-la dans le titre/la synopsis et par la date. L’application n’a pas de champ « actuel » : les anciennes versions et la version courante coexistent dans la liste.

Exemple : vous trouvez une page sur la nouvelle loi des loyers de 2027 — copiez l'URL, créez une entrée dans **Autres → Règles et réglementations**, collez le lien et indiquez dans la synopsis pourquoi elle est utile. Dès lors, l'icône PDF ouvre la page directement.

### 10.4 Rapports et export comptable

Le menu **Rapports** regroupe quatre écrans et le bloc **Vue d'ensemble du portefeuille** sur Accueil. Ils servent à suivre le portefeuille, clôturer le mois avec le comptable sans ressaisie et conserver l'historique de valeur des fractions ; ils ne créent pas d'écritures et ne remplacent pas la comptabilité. Le guide détaillé se trouve dans `docs/RELATORIOS.md`.

- **Export comptable** (`/relatorios/exportacao-contabilidade`)
  - **Objectif et situations :** remettre chaque mois au comptable les loyers/encaissements et dépenses déjà mappés vers des comptes de destination ; vérifier les totaux avant l'export ; conserver l'historique des lots. Les dépenses sont globales (sans centre de coût par fraction) et l'application n'émet pas de facturation certifiée, e-fatura/SAF-T ni ne remplace la comptabilité.
  - **Utilisation :** choisissez ou créez un profil et renseignez les champs obligatoires (nom, format CSV/XLSX, séparateur, décimal, encodage, format de date) ; dans le **mappage comptable**, associez loyers, types d'encaissement et catégories/types de dépense à un compte de destination (le type de dépense prime sur la catégorie) et **enregistrez le profil**. Définissez la période et incluez loyers et/ou dépenses ; **Prévisualiser** vérifie les sources sans mappage, affiche les totaux du fichier vs l'application, le bouclage et les premières lignes ; ensuite seulement **Exporter CSV/XLSX**. Modifier le profil ou la période efface l'aperçu et impose un nouvel aperçu ; réexporter le même profil/période demande confirmation. L'historique enregistre chaque lot.
  - **Fichiers :** CSV de détail avec séparateur/décimal/encodage/format de date du profil (BOM par défaut ; choisissez `utf-8` sans BOM) ; XLSX avec feuilles **Movimentos** et **Resumo**. Seuls les mouvements dont le montant est différent de zéro sont exportés ; les textes commençant par `=`, `+`, `-` ou `@` sont neutralisés dans le CSV.
- **Rent roll** (`/relatorios/rent-roll`) : **Objectif :** lister les contrats actifs pour revoir les conditions, renouvellements, transmissions de dossier ou vérifier avec le comptable. **Utilisation :** consultez la grille (fraction, localisation, locataire, NIF, contact, loyer, dépôt de garantie, dates, état du paiement, dernière augmentation) et exportez en CSV, Excel ou PDF ; l'en-tête affiche le nombre de contrats et le loyer mensuel total.
- **Carte annuelle** (`/relatorios/mapa-anual`) : **Objectif :** vue annuelle mois par mois pour la clôture de l'année et la vérification avec le comptable. **Utilisation :** choisissez l'année ; consultez les revenus par fraction, les dépenses par catégorie et les totaux par mois ; exportez en CSV (tout dans un fichier) ou Excel/PDF par grille. Inclut toutes les fractions ayant des encaissements dans l'année (y compris inactives/hors patrimoine) et les dépenses globales ; ce n'est pas un résultat par fraction.
- **Évaluations** (`/relatorios/avaliacoes`) : **Objectif :** historique des valeurs par fraction pour suivre la valorisation et mettre à jour la valeur actuelle utilisée pour l'IMI/VPT et les assurances. **Utilisation :** filtrez par fraction (toutes sont affichées avec `(Inactive)`/`(Hors patrimoine)`), utilisez **Nouvelle évaluation** (fractions actives et toujours dans le patrimoine uniquement) ou modifiez/supprimez dans la colonne **Actions** ; exportez en CSV, Excel ou PDF. Date et montant (> 0) sont obligatoires ; évaluateur et notes sont facultatifs. Une évaluation plus récente met à jour la valeur actuelle de la fraction ; modifier/supprimer celle qui définissait la valeur applique la précédente, si elle existe.

Sur **Accueil**, le bloc **Vue d'ensemble du portefeuille** donne une lecture rapide du portefeuille pour l'année sélectionnée : occupation (fractions actives et dans le patrimoine avec contrat actif), ancienneté des créances (0–30, 31–60, 61–90 et plus de 90 jours), principaux débiteurs par locataire, échéances à venir (10 jours), contrats à échéance (90 jours) et flux mensuel encaissé par rapport aux dépenses.

---

## 11. Messages, notifications et agenda

### 11.1 Notifications

La **cloche** dans la barre supérieure ouvre le centre de notifications. Vous pouvez aussi ouvrir la page complète sur `/notifications`.

- Les notifications comprennent les alertes opérationnelles (rendez-vous, loyers, lettres, contrats).
- Chaque alerte peut inclure une **action suggérée** — par exemple ouvrir la fiche du locataire, enregistrer un paiement ou générer la lettre correspondante. La suggestion est une indication de la prochaine étape, pas une explication complète.
- Les alertes comprennent : loyers en retard, lettre de rappel manquante, loyer à échoir prochainement, mise à jour du loyer à venir (anniversaire du bail), lettre de révocation sans réponse, bail marqué comme émis sans document généré et bail terminé avec des loyers impayés. Les messages des alertes sont affichés dans la langue de l’interface.
- Les messages non lus sont mis en évidence.
- Chaque alerte fonctionne comme une tâche : utilisez **Marquer comme terminé** pour la terminer et **Rouvrir** pour la remettre en attente. Ouvrir l’alerte suit seulement le lien suggéré ; cela ne la termine pas.
- **Marquer comme terminé ne résout pas le problème** : cela archive seulement l’alerte. Corriger la dette ou émettre la lettre **ne ferme pas l’alerte automatiquement** ; après résolution, cliquez sur **Marquer comme terminé**. Si vous l’avez terminée par erreur, utilisez **Rouvrir**.
- L’application est **mono-utilisateur** (un seul bailleur) : il existe une seule boîte de notifications.
- L'alerte **lettre de révocation sans réponse** se ferme en enregistrant la réponse du locataire : dans la modification du bail, le bouton **Enregistrer la réponse du locataire** enregistre la date de réponse.
- L’onglet **Toutes** affiche les alertes en attente et terminées ; l’onglet **À traiter** affiche uniquement les alertes en attente. Le compteur de la cloche compte les alertes en attente.
- Le pied du panneau contient **Tout marquer comme terminé** (avec confirmation) ; l’icône de l’en-tête ouvre la liste complète sur `/notifications`, qui dispose d’un bouton pour la fermer.
- Les alertes en attente sont générées automatiquement au démarrage de l’API, même sur une base neuve ; ouvrir la cloche ne les duplique pas.

> 💡 Le tableau « alerte → quand elle apparaît → que faire → comment elle se ferme » se trouve dans
> le **Guide des opérations** (icône de livre dans la barre supérieure).

### 11.2 Messages

Page : **Messages** (`/messages-modern` ; l’ancienne version se trouve sur `/messages`). Permet d’envoyer et de consulter des messages.

### 11.3 Agenda

Page : **Agenda** (`/scheduler`). Permet d'enregistrer des rendez-vous et de les consulter dans un calendrier, avec recherche d'événements (`/scheduler/search-events`).

En plus des rendez-vous que vous créez, l’agenda reçoit automatiquement des **rappels `[PMFL]`** (événements horodatés, à partir de 09:00), calculés à partir des délais définis dans **Admin → Paramètres → Général → Délais et valeurs** :

- envoi de la lettre de mise à jour du loyer (anniversaire du bail moins le délai d’envoi) ;
- date effective de la mise à jour du loyer ;
- révision du terme du bail (date de fin moins le délai d’envoi de la communication) ;
- délais de réponse des lettres réellement envoyées (révocation et retard), avec un nouveau rappel lorsque la réponse n’arrive pas ;
- loyer à échoir dans les 10 prochains jours.

Les rappels sont créés au démarrage de l’API et à l’ouverture de la cloche/notifications ; ils ne sont pas dupliqués et ne sont pas supprimés automatiquement (vous pouvez les supprimer dans l’agenda comme tout autre événement).

---

## 12. Modèles de lettres

Page : **Modèles de lettres** (`/LetterTemplates`).

### 12.1 Que sont les modèles

Ce sont des fichiers `.dotx` utilisés pour générer automatiquement des lettres et des contrats (avis de retard, mise à jour des loyers, révocations, baux, etc.).

### 12.2 Modifier un modèle

1. Ouvrez **Modèles de lettres**.
2. Sélectionnez le modèle dans la liste.
3. Modifiez le document dans l’éditeur de texte.
4. Pour voir le résultat avec des valeurs d’exemple, utilisez **Aperçu**.
5. **Enregistrez** uniquement lorsque vous êtes satisfait.

### 12.3 Champs de fusion

Les modèles contiennent des **champs de fusion** (par exemple `«NomeInquilino»`) qui sont remplis avec les données du bail ou du locataire lors de la génération de la lettre. Le bloc de l’expéditeur utilise `«NomeSenhorio»`, `«MoradaSenhorio»` et `«CodigoPostalSenhorio»`, remplis à partir de la fiche **Propriétaire**. Ne supprimez pas ces champs sans nécessité.

> ⚠️ La suppression d’un modèle est définitive. Confirmez toujours avant de supprimer.

---

## 13. Calculateurs et cartes

### 13.1 Calculateurs

Le menu **Calculateurs** comprend :

- **Impôt municipal sur les biens immobiliers (IMI)** (`/CalculadoraIMI`) — calcul de l’impôt municipal portugais sur les biens immobiliers.
- **Valeur patrimoniale imposable (VPT)** (`/CalculadoraVPT`) — calculateur de valeur patrimoniale imposable (VPT).
  Le VPT est la valeur patrimoniale imposable utilisée comme base de l'IMI. Elle est généralement inférieure à la valeur de marché et le calculateur ne produit qu'une estimation ; la valeur officielle figure sur la Caderneta Predial (document fiscal portugais).
  La formule est `Vt = Vc × A × Ca × Cl × Cq × Cv` ; les champs `A` et `Cv` sont remplis automatiquement à partir de la fraction et du bien.
- **Gestion des coefficients de l’impôt municipal (IMI)** (`/ManutencaoCoeficientesIMI`).

> ℹ️ Les calculateurs de l’impôt municipal (IMI) et du VPT nécessitent des biens et des unités enregistrés. Sans données, les listes déroulantes sont désactivées, un avertissement est affiché et le bouton **Calculer** est désactivé. Pour l’IMI, confirmez le VPT et le coefficient ; pour le VPT, confirmez les données de la fraction et les coefficients.

### 13.2 Cartes

Les pages `/maps` et `/gmap` affichent la localisation des immeubles sur une carte.

---

## 14. Administration

### 14.1 Paramètres

Page : **Paramètres** (`/admin/appsettings`). Permet de configurer les paramètres généraux, comme la langue par défaut et l’ajustement automatique des loyers.

Elle contient aussi le **taux d’IRS (%)** (un pourcentage, 25 par défaut), utilisé pour le montant net des loyers traités et dans les tableaux de bord. Modifier la langue par défaut ici ne change que l’interface ; les lettres/contrats émis restent en portugais.

Le **Profil de marché** (PT/ES/FR/EN) définit le marché de l'application : hors de `PT`, les calculatrices **IMI/VPT** — spécifiques au Portugal — sont masquées du menu.

### 14.2 Sauvegardes

- **Base de données** (`/BackupDatabase`) — crée une copie de la base de données.
- **Fichiers / téléversements** (`/backupuploads/1`) — crée des copies des dossiers de fichiers téléversés.

> 💡 Effectuez des sauvegardes régulièrement et conservez les copies hors du serveur.

### 14.3 Journaux

- **Journaux de l’application** (`/admin/viewapplogs`) — erreurs, avertissements et événements.
- **Informations de connexion** (`/admin/logininfo`) — enregistrements des connexions.

### 14.4 Tableaux et tableaux de bord

- **Panneau d’administration** (`/admin/adminpanel`) et **configuration des tables** (`/admin/configapptables`).
- **Tableau de bord récapitulatif** (`/summarydashboard`).

---

## 15. Dépannage

| Symptôme | Cause probable | Que faire |
|---|---|---|
| « Accès refusé au chemin… » lors du téléversement | Le dossier de téléversement du serveur n’est pas accessible en écriture | Demandez à l’administrateur de corriger les autorisations IIS |
| L’enregistrement du Propriétaire affiche une fenêtre de validation | Des champs obligatoires manquent (nom, adresse, code postal, lieu de naissance, NIF, identification, validité, état civil) ou des valeurs sont invalides (NIF, IBAN, e-mail) | Corrigez les champs indiqués dans la fenêtre et enregistrez à nouveau |
| La grille ne charge pas | API indisponible ou connexion à la base de données impossible | Consultez les journaux (`/admin/viewapplogs`) et réessayez |
| Le manuel ne s’ouvre pas | Fichier `docs/Help*.md` absent sur le serveur | Vérifiez que le dossier `docs` a été publié avec l’application |
| Des données ont « disparu » | Filtre actif dans la grille ou utilisateur différent | Effacez les filtres et confirmez le compte utilisé pour la connexion |
| Les boutons ne répondent pas | Page chargée avant que la connexion Blazor soit prête | Attendez une seconde et réessayez ; rechargez si le problème persiste |

---

## 16. Questions fréquentes

**Dois-je savoir programmer pour utiliser l’application ?**
Non. Tout se fait à l’aide de formulaires et de grilles.

**Puis-je utiliser l’application dans une autre langue ?**
Oui. Portugais, anglais, espagnol et français. Utilisez le sélecteur de langue dans la barre supérieure.

**Mes données sont-elles supprimées lorsque je change de langue ?**
Non. Seule l’interface change.

**Que se passe-t-il si je supprime un locataire avec des contrats ?**
Les locataires ne sont pas supprimés : ils sont **archivés**. Le bouton d’archivage met `Ativo=0` et
conserve l’historique. Il n’est pas possible d’archiver un locataire avec un bail actif ; terminez
d’abord le bail.

**Comment savoir si un loyer a été payé ?**
Ouvrez **Paiements → Maintenance** et consultez **Montant reçu**, **Restant dû** et **État**
(filtrez par locataire si nécessaire). Le **tableau de bord des paiements** donne la vue agrégée.
L’ancienne page de solde courant n’est pas fiable dans cette version.

**Que faire si le locataire n’a pas payé ou n’a payé qu’une partie ?**
Indiquez le montant reçu dans la confirmation du lot (0 pour « n’a pas payé ») ou modifiez la ligne
dans **Paiements → Maintenance**. Le pas à pas se trouve dans le **Guide des opérations** (icône de
livre).

**Le manuel est-il mis à jour sans redémarrer l’application ?**
Oui. Le fichier est relu du disque à chaque ouverture de la boîte de dialogue.

---

## Annexe A — Routes principales

| Zone | Route |
|---|---|
| Accueil | `/` |
| Immeubles | `/imoveis`, `/properties` |
| Unités | `/fracoes/viewunits`, `/fracoes/imagesmanager` |
| Locataires | `/inquilinos`, `/Inquilinos/Detalhe` |
| Baux | `/arrendamentos`, `/updaterentsletter`, `/updatecoefficients` |
| Litiges | `/litigios` |
| Loyers | `/monthlyrentprocessing` |
| Paiements | `/recebimentos/manutencao`, `/payments/dashboard` |
| Dépenses | `/despesas/manutencao`, `/despesas/tipodespesas`, `/expenses/dashboard` |
| Contacts | `/contactos` |
| Propriétaire | `/ProprietarioPage` (l’ancienne route `/Proprietario` redirige) |
| Documents | `/documentos` |
| Messages | `/messages-modern`, `/messages` |
| Notifications | `/notifications` |
| Agenda | `/scheduler` |
| Modèles de lettres | `/LetterTemplates` |
| Calculateurs | `/CalculadoraIMI`, `/CalculadoraVPT`, `/ManutencaoCoeficientesIMI` |
| Cartes | `/maps`, `/gmap` |
| Paramètres | `/admin/appsettings` |
| Sauvegardes | `/BackupDatabase`, `/backupuploads/1` |
| Journaux | `/admin/viewapplogs`, `/admin/logininfo` |
