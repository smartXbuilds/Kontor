# Manuel

Kontor est une petite suite bureautique dans le navigateur. Elle modifie des documents texte, des classeurs,
des présentations, des blocs-notes, des fichiers Markdown et JSON, et affiche des PDF. Kontor conserve tout
sous forme de fichiers ordinaires dans un dossier. Il n’y a pas de base de données.

## Vue d’ensemble

| Zone | Rôle |
|---|---|
| **Fichiers** | Liste de tous les documents : créer, importer, ouvrir, renommer, supprimer |
| **Éditeur** | Modifie un fichier, ou deux fichiers côte à côte |
| **Manuel** | Cette page |
| **Paramètres** | Emplacement de stockage, langue, version et licences des paquets utilisés |

Le bouton ☰ en haut à gauche ouvre le menu. Un clic sur **Kontor** dans la barre supérieure ramène toujours à
la liste des fichiers.

## Types de fichiers pris en charge

| Type | Extensions | Éditeur |
|---|---|---|
| Document | `.docx`, `.doc`, `.rtf`, `.odt` | Traitement de texte avec ruban |
| Classeur | `.xlsx`, `.csv` | Tableur |
| Présentation | `.pptx` | Éditeur de diapositives |
| Bloc-notes | `.mxnb` | Bloc-notes avec cellules de texte et de code |
| Markdown | `.md` | Éditeur de texte avec aperçu en direct |
| JSON | `.json` | Éditeur de texte avec arborescence |
| PDF | `.pdf` | affichage uniquement |

Kontor masque les autres fichiers du dossier des documents.

## Liste des fichiers

### Créer un fichier

1. Cliquez sur l’un des boutons colorés en haut, p. ex. **Nouveau : Document**.
2. Saisissez un nom sans extension. Kontor ajoute la bonne extension.
3. **Créer** ouvre le nouveau fichier dans l’éditeur.

Si le nom est déjà pris, Kontor ajoute un numéro, p. ex. `Lettre (2).docx`.

### Importer des fichiers

**Importer** (en haut à droite) copie jusqu’à 20 fichiers à la fois, de 200 Mo maximum chacun, dans le
dossier des documents. Les types de fichiers que Kontor ne connaît pas sont ignorés avec un message.

### Rechercher, trier, filtrer

- Les puces au-dessus de la liste filtrent par type de fichier ; un second clic retire le filtre.
- Le champ de recherche filtre par nom de fichier.
- Un clic sur un en-tête de colonne (Nom, Modifié, Taille) trie la liste.

### Ouvrir, renommer, supprimer

- **Ouvrir :** cliquez sur une ligne.
- **Renommer :** icône crayon en fin de ligne. L’extension est conservée.
- **Supprimer :** icône corbeille. Le fichier n’est pas effacé mais déplacé dans le sous-dossier `.trash`
  du dossier des documents (avec la date et l’heure devant le nom). On peut le restaurer depuis là avec un
  gestionnaire de fichiers.

Le dossier contenant les fichiers est affiché sous la liste.

## Éditeur

Le haut de l’éditeur affiche le nom du fichier et, s’il y a des modifications non enregistrées,
**Modifications non enregistrées**. La flèche à gauche ramène à la liste des fichiers.

### Enregistrer

- **Document, classeur, présentation, bloc-notes :** avec l’icône d’enregistrement ou le menu Fichier du
  ruban de l’éditeur. **Enregistrer sous** et **Enregistrer une copie** s’y trouvent aussi ; Kontor demande
  un nouveau nom et prévient avant de remplacer un fichier existant.
- **Markdown et JSON :** icône d’enregistrement dans la petite barre d’outils, ou **Ctrl+S**.

Kontor écrit d’abord dans un fichier temporaire, puis remplace l’ancien. Si l’enregistrement échoue, la
version précédente reste intacte.

Quitter l’éditeur avec des modifications non enregistrées demande s’il faut les abandonner.

### Markdown et JSON

La barre d’outils à droite bascule entre trois vues :

- **Texte seul**
- **Texte et aperçu** côte à côte ; faites glisser le séparateur pour redimensionner
- **Aperçu seul**

L’aperçu suit la saisie après une courte pause. Pour le JSON, il affiche une arborescence dépliable, ou un
message d’erreur si le JSON n’est pas valide.

### Afficher des PDF

Les PDF sont affichés, pas modifiés.

### Deux documents à la fois

1. Cliquez sur **Ouvrir un second document** en haut à droite de l’éditeur.
2. Choisissez le second fichier dans la liste.
3. Basculez entre **Côte à côte** et **L’un au-dessus de l’autre** avec les deux icônes en haut à droite.

Le séparateur entre les documents peut être déplacé ; un double-clic sur le séparateur horizontal rétablit
50/50. Le ✕ dans l’en-tête du second document le ferme.

La disposition et le second document ne peuvent être changés que si rien n’est en attente d’enregistrement,
car les éditeurs sont rechargés.

## Exporter en PDF

L’icône PDF dans l’en-tête d’un fichier ouvre la boîte de dialogue d’export. C’est la version enregistrée
qui est exportée ; le bouton est donc désactivé tant qu’il y a des modifications non enregistrées.

| Paramètre | Signification |
|---|---|
| Format de page | A4, A5, A3, Letter ou **Comme dans le document** |
| Orientation | Portrait, paysage ou **Comme dans le document** |
| Marge | en millimètres ; vide conserve la marge du document |
| En-tête et pied de page | un champ chacun pour gauche, centre et droite |
| Pas d’en-tête ni de pied de page sur la première page | p. ex. pour une page de garde |
| Filigrane | texte en diagonale sur chaque page, p. ex. BROUILLON |

Variables dans l’en-tête et le pied de page :

| Variable | devient |
|---|---|
| `{page}` | numéro de page |
| `{pages}` | nombre de pages |
| `{datei}` | nom du fichier |
| `{datum}` | date du jour |

Le PDF est écrit sous le nom `<nom>.pdf` à côté du fichier dans le dossier des documents. S’il existe déjà,
Kontor demande avant de le remplacer. Après l’export, **Ouvrir** dans le message l’affiche. Kontor retient les
derniers paramètres ; **Réinitialiser** rétablit les valeurs par défaut.

Remarques :

- Les diapositives gardent leur taille ; format, orientation et marge ne s’y appliquent pas.
- Markdown, JSON et classeurs sans mise en page propre reçoivent le format A4.
- Le JSON est imprimé comme bloc de code.
- Les blocs-notes n’ont pas d’export PDF ; utilisez plutôt la fonction d’impression de l’éditeur de bloc-notes.

## Emplacement de stockage

Tous les documents sont des fichiers ordinaires dans le **dossier des documents**. Par défaut, c’est
`Kontor` dans le dossier Documents de l’utilisateur. Le chemin réel est affiché sous la liste des fichiers et
dans les paramètres.

Kontor crée en plus deux sous-dossiers :

| Dossier | Contenu |
|---|---|
| `.trash` | fichiers supprimés |
| `.kontor` | données internes, p. ex. `pdf-settings.json` avec les derniers paramètres d’export |

Comme ce sont des fichiers ordinaires, tout outil de sauvegarde ou de synchronisation peut les enregistrer,
et d’autres programmes peuvent les ouvrir. Kontor n’affiche pas les sous-dossiers du dossier des documents.

Pour changer de dossier, définissez `Kontor:DocumentsPath` dans `appsettings.json` ou la variable
d’environnement `Kontor__DocumentsPath`, puis redémarrez Kontor. `~` désigne le dossier personnel.

## Langue et apparence

- **Langue :** sélecteur en haut à droite ou dans les paramètres (allemand, anglais, espagnol, français,
  chinois, japonais). La page se recharge et le navigateur retient le choix.
- **Clair/sombre :** bouton soleil/lune en haut à droite.

## Bon à savoir

- Kontor n’a pas de connexion. Utilisez-le uniquement sur votre propre ordinateur ou dans un réseau de
  confiance.
- La modification simultanée d’un même fichier par plusieurs personnes n’est pas prise en charge : le
  dernier enregistrement l’emporte.
- Les éditeurs bureautiques (ruban) s’affichent en anglais.
