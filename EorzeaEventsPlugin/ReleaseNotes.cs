namespace EorzeaEventsPlugin;

/// <summary>
/// Notes d'une version, dans les deux langues.
///
/// Le corps est du Markdown, rendu par
/// <see cref="Ui.Components.MarkdownView"/> : titres, gras, listes et liens.
/// </summary>
internal sealed record ReleaseNote(
    string Version,
    string TitleFr, string TitleEn,
    string BodyFr,  string BodyEn)
{
    // Les notes ne sont rédigées qu'en français et en anglais : l'italien,
    // l'allemand et l'espagnol lisent la version anglaise.
    public string Title => Plugin.L.IsFrench ? TitleFr : TitleEn;
    public string Body  => Plugin.L.IsFrench ? BodyFr  : BodyEn;
}

/// <summary>
/// Nouveautés présentées au joueur après une mise à jour.
///
/// Le contenu est embarqué dans le binaire, comme le font les plugins de
/// l'écosystème (Penumbra, Simple Tweaks, Craftimizer) : il reste disponible
/// hors ligne et ne peut pas se désynchroniser de la version installée.
///
/// Les notes vivent ici plutôt que dans <see cref="Loc"/>, qui compte déjà
/// plusieurs centaines de propriétés obligatoires à renseigner deux fois.
///
/// ─── Comment se rédige une note ───────────────────────────────────────────
///
/// Le corps est une liste à puces sans rubrique en en-tête : chaque ligne porte
/// son étiquette, <c>**Nouveauté :**</c>, <c>**Amélioration :**</c>,
/// <c>**Correction :**</c>, <c>**Sécurité :**</c> ou <c>**Merci :**</c>
/// (<c>New</c>, <c>Improvement</c>, <c>Fix</c>, <c>Security</c>, <c>Thanks</c>).
/// <see cref="Ui.Components.MarkdownView"/> les reconnaît et remplace la puce
/// par l'icône colorée correspondante. Jamais d'emoji dans le texte : les
/// polices du jeu n'en ont pas, un carré vide s'afficherait à la place.
///
/// Les règles d'écriture, dans l'ordre où elles servent :
///
/// 1. Décrire le changement concret, du point de vue de ce que le joueur voit,
///    peut faire ou constate dans l'interface. Ni l'implémentation, ni
///    l'intention du développeur.
/// 2. Une conséquence ne s'ajoute que si elle apporte une information utile et
///    non évidente, garantie par la fonctionnalité. Une puce peut parfaitement
///    s'arrêter à la description du changement.
/// 3. Bannir les formulations vagues laissées sans précision : « passe devant »,
///    « là où le jeu met », « facilite l'utilisation ».
/// 4. Chaque pronom, chaque « à la place », chaque « désormais » doit avoir un
///    référent parfaitement clair pour qui découvre la fonctionnalité.
/// 5. Pas de masculin générique : passer par le verbe (« les rôlistes que tu
///    croises ») ou interroger plutôt que désigner (« qui est à portée de
///    vue »). Les libellés de l'interface gardent leur forme (« Amis RP »).
///
/// Le test avant de valider une ligne : en la retirant, qu'est-ce que le joueur
/// ignore ? Une énumération d'attributs ne répond pas.
/// </summary>
internal static class ReleaseNotes
{
    /// <summary>
    /// Notes de version, la plus récente en tête. L'ordre compte : la fenêtre
    /// affiche l'historique dans cet ordre et déplie ce qui n'a pas été vu.
    /// </summary>
    public static readonly ReleaseNote[] All =
    [
        new(
            Version: "2.20.2",
            TitleFr: "Montre l’apparence de ton personnage sans dévoiler son histoire",
            TitleEn: "Show your character’s appearance without revealing their background",
            BodyFr: """
                    - **Nouveauté :** Dans « Visibilité » sur ta fiche RP, tu peux choisir séparément qui voit l’apparence, la personnalité et l’histoire de ton personnage.
                    - **Nouveauté :** Les trois textes reprennent ton ancien réglage « Description ». Tu peux maintenant montrer l’apparence à tout le monde, réserver la personnalité à tes amis RP et garder l’histoire pour toi.
                    """,
            BodyEn: """
                    - **New:** Under “Visibility” on your RP profile, you can choose a separate audience for your character’s appearance, personality and background.
                    - **New:** All three texts inherit your previous “Description” setting. You can now show everyone your character’s appearance, share their personality with your RP friends and keep their background to yourself.
                    """),
        new(
            Version: "2.20.1",
            TitleFr: "Le thème de la Fête des étoiles dès le 1er décembre",
            TitleEn: "The Starlight Celebration theme from December 1st",
            BodyFr: """
                    - **Amélioration :** Le thème de la Fête des étoiles s'affiche dès le 1er décembre, premier jour du calendrier de l'Avent, et dure jusqu'à la fin de l'événement en jeu. Jusqu'ici, il attendait le début de l'événement, vers le 16 décembre.
                    - **Nouveauté :** PlayerSync rejoint les services proposés dans « Codes de sync », quand tu modifies ta fiche RP.
                    - **Correction :** Sur les fiches RP et les pages d'établissement, les services PlayerSync et Linkpearl s'affichent sous leur nom.
                    """,
            BodyEn: """
                    - **Improvement:** The Starlight Celebration theme now appears from December 1st, the first day of the Advent calendar, and lasts until the end of the in-game event. Until now, it waited for the event to begin, around December 16th.
                    - **New:** PlayerSync joins the services offered under "Sync codes" when you edit your RP profile.
                    - **Fix:** On RP profiles and venue pages, the PlayerSync and Linkpearl services show their name.
                    """),
        new(
            Version: "2.20.0",
            TitleFr: "Une page pour tes relations",
            TitleEn: "A page for your relationships",
            BodyFr: """
                    - **Nouveauté :** Une page Relations, dans la section Communauté du menu, rassemble les demandes de relation reçues, les relations de ta fiche publiée et les demandes que tu as envoyées. Sa pastille compte les demandes qui attendent ta réponse. Dans « Mon profil RP », il ne reste qu'un résumé et le bouton « Gérer mes relations ».
                    - **Nouveauté :** Une demande reçue, et une demande envoyée qui vient d'être acceptée, s'annoncent par une notification à l'écran et une ligne dans le chat. À la connexion, le plugin rappelle les demandes qui t'attendent. Les deux alertes se règlent dans Paramètres › Rôleplay, et la commande /eorzea relations ouvre la page.
                    - **Amélioration :** Sur la fiche d'un autre joueur, le bouton de relation dit où vous en êtes : une demande envoyée se retire, une demande reçue a son bouton « Répondre », un lien existant son bouton « Modifier ».
                    - **Amélioration :** Une relation en texte libre, pour un PNJ ou quelqu'un sans fiche, s'ajoute depuis la page Relations et peut être renommée. Une demande sans réponse expire au bout de 30 jours.
                    - **Amélioration :** Au clic droit sur un joueur, les entrées d'Eorzea Events sont réunies dans un sous-menu « Eorzea Events ».
                    - **Nouveauté :** Avec ton compte lié, « Voir la fiche RP » s'y trouve pour tout joueur croisé : sa fiche s'ouvre s'il en a une visible en jeu.
                    - **Nouveauté :** « Bloquer », dans ce même sous-menu, demande une confirmation. Ensuite, tes personnages et le sien ne peuvent plus se proposer de relation, s'ajouter en ami RP ni rejoindre leurs RP ouverts, et ce qui vous liait est retiré. Aucune notification n'est envoyée.
                    """,
            BodyEn: """
                    - **New:** A Relationships page, in the Community section of the menu, gathers the relationship requests you received, the relationships on your published profile and the requests you sent. Its badge counts the requests awaiting your reply. "My RP profile" now only keeps a summary and the "Manage my relationships" button.
                    - **New:** A request you receive, and a request you sent that has just been accepted, show up as an on-screen notification and a chat line. When you log in, the plugin reminds you of the requests waiting for you. Both alerts are set in Settings › Roleplay, and the /eorzea relations command opens the page.
                    - **Improvement:** On another player's profile, the relationship button tells where you stand: a sent request can be withdrawn, a received request has its "Reply" button, an existing tie its "Edit" button.
                    - **Improvement:** A free-text relationship, for an NPC or someone without a profile, can be added from the Relationships page and renamed. An unanswered request expires after 30 days.
                    - **Improvement:** When you right-click a player, the Eorzea Events entries are grouped in an "Eorzea Events" submenu.
                    - **New:** With your account linked, "View RP profile" is there for any player you come across: their profile opens if it is visible in game.
                    - **New:** "Block", in the same submenu, asks for confirmation. Afterwards, your characters and theirs can no longer propose relationships to each other, add each other as RP friends or join each other's open RPs, and what tied you is removed. No notification is sent.
                    """),
        new(
            Version: "2.19.1",
            TitleFr: "Le Discord dans le menu",
            TitleEn: "The Discord in the menu",
            BodyFr: """
                    - **Nouveauté :** Une entrée « Discord », dans la section Communauté du menu, ouvre dans ton navigateur l'invitation au serveur Discord officiel d'Eorzea Events.
                    - **Amélioration :** Les boutons qui mènent à un serveur Discord portent le logo de Discord, à la place de l'icône de bulles : celui du serveur officiel dans les Paramètres, et ceux des établissements, sur leur fiche et dans la liste.
                    """,
            BodyEn: """
                    - **New:** A "Discord" entry, in the Community section of the menu, opens the invite to the official Eorzea Events Discord server in your browser.
                    - **Improvement:** Buttons that lead to a Discord server show the Discord logo instead of the speech bubbles icon: the official server's button in Settings, and the venue buttons, on their page and in the list.
                    """),
        new(
            Version: "2.19.0",
            TitleFr: "Le Discord officiel",
            TitleEn: "The official Discord",
            BodyFr: """
                    - **Nouveauté :** Dans Paramètres › Divers › À propos, le bouton « Rejoindre le Discord officiel » ouvre dans ton navigateur l'invitation au serveur Discord d'Eorzea Events. Le serveur parle français et anglais : chaque établissement public y a son salon, et les actualités du site comme l'ouverture des concours y sont annoncées.
                    """,
            BodyEn: """
                    - **New:** In Settings › Misc › About, the "Join the official Discord" button opens the invite to the Eorzea Events Discord server in your browser. The server speaks French and English: every public venue has its own channel there, and site news and contest openings are announced there.
                    """),
        new(
            Version: "2.18.0",
            TitleFr: "Les concours dans le plugin",
            TitleEn: "Contests in the plugin",
            BodyFr: """
                    - **Nouveauté :** Une page Concours, dans la section Communauté du menu, montre les concours ouverts et à venir, avec leurs lots, leurs dates et leurs conditions. L'inscription se fait sur le site, avec le bouton « Participer sur le site ».
                    - **Nouveauté :** Quand un concours ouvre, une pastille s'allume sur la page Concours. Le concours mis en avant s'annonce aussi en tête de fenêtre, jusqu'à ce que tu fermes ce bandeau ou que tu y participes.
                    - **Nouveauté :** Avec ton compte lié, chaque concours indique si tu y participes déjà.
                    """,
            BodyEn: """
                    - **New:** A Contests page, in the Community section of the menu, shows open and upcoming contests, with their prizes, dates and conditions. You enter on the website, with the "Enter on the website" button.
                    - **New:** When a contest opens, a badge lights up on the Contests page. The featured contest is also announced at the top of the window, until you close that banner or enter it.
                    - **New:** With your account linked, each contest shows whether you have already entered.
                    """),
        new(
            Version: "2.17.2",
            TitleFr: "Les maisons rénovées dans le bon quartier",
            TitleEn: "Renovated houses in the right district",
            BodyFr: """
                    - **Correction :** Dans une maison rénovée au style d'un autre quartier, le lieu annoncé pour toi est celui de la maison : une villa de La Coupe refaite au style de Lavandière s'affiche « Villa - La Coupe » dans « Autour de moi », et non plus « Villa - Lavandière ».
                    - **Correction :** Le RP ouvert qui se joue dans une maison rénovée apparaît dans le groupe « Dans ta zone » quand tu t'y trouves.
                    - **Correction :** Dans un établissement installé dans une maison rénovée, ta présence compte parmi les joueurs présents.
                    """,
            BodyEn: """
                    - **Fix:** In a house renovated in another district's style, the location shown for you is the house's own: a villa in the Goblet redone in the Lavender Beds style now reads "Private Mansion - The Goblet" in "Around me", no longer "Private Mansion - The Lavender Beds".
                    - **Fix:** An open RP held in a renovated house appears in the "In your zone" group when you are there.
                    - **Fix:** In a venue set up in a renovated house, your presence now counts among the players present.
                    """),
        new(
            Version: "2.17.1",
            TitleFr: "Quatre nouvelles fêtes",
            TitleEn: "Four more festivals",
            BodyFr: """
                    - **Nouveauté :** Le plugin prend aussi les couleurs de la Fête des demoiselles, du Festival du Gold Saucer, des Feux de la Mort et de la Fête de la Commémoration, aux dates annoncées par Square Enix.
                    - **Nouveauté :** Chacune a ses surprises : une couronne à fleurir page après page, un Mini Cactpot à gratter chaque jour au Gold Saucer… À toi de trouver les autres.
                    """,
            BodyEn: """
                    - **New:** The plugin now also takes on the colours of Little Ladies' Day, the Make It Rain Campaign, the Moonfire Faire and The Rising, on the dates announced by Square Enix.
                    - **New:** Each one hides its surprises: a crown to fill with flowers page after page, a Mini Cactpot to scratch every day at the Gold Saucer… The rest is up to you to discover.
                    """),
        new(
            Version: "2.17.0",
            TitleFr: "Le plugin fête les saisons du jeu",
            TitleEn: "The plugin celebrates the game's seasons",
            BodyFr: """
                    - **Nouveauté :** Pendant les événements saisonniers du jeu (Fête de la transition, Valention, Chasse aux Prœufs, Veillée des saints, Fête des étoiles), le plugin en prend les couleurs et s'anime, aux dates annoncées par Square Enix.
                    - **Nouveauté :** Chaque saison cache ses surprises : citrouilles et œufs à dénicher dans les pages, calendrier de l'Avent, fantôme de minuit… À toi de trouver les autres.
                    - **Nouveauté :** Tout se règle dans Paramètres › Divers › Thèmes saisonniers : selon la date ou la Nuit dorée toute l'année, avec le décor et les surprises à couper séparément.
                    """,
            BodyEn: """
                    - **New:** During the game's seasonal events (Heavensturn, Valentione's Day, Hatching-tide, All Saints' Wake, Starlight Celebration), the plugin takes on their colours and comes alive, on the dates announced by Square Enix.
                    - **New:** Each season hides its surprises: pumpkins and eggs to find in the pages, an Advent calendar, a midnight ghost… The rest is up to you to discover.
                    - **New:** Everything is set in Settings › Misc › Seasonal themes: by date or the Golden Night all year, with the decor and the surprises switchable separately.
                    """),
        new(
            Version: "2.16.1",
            TitleFr: "Le site en maintenance, dit clairement",
            TitleEn: "Website maintenance, clearly shown",
            BodyFr: """
                    - **Amélioration :** Quand le site est en maintenance ou injoignable, un bandeau le dit en tête de la fenêtre principale, de « Ma session de RP ouvert » et de la fiche consultée. Les listes et les fiches restées en échec se rechargent d'elles-mêmes dès qu'il revient.
                    - **Amélioration :** Une action qui échoue pendant une maintenance l'explique avec le même message partout, à la place de « HTTP 503 » ou de « le serveur a refusé la requête ».
                    - **Correction :** Terminer ta session pendant une maintenance n'annonce plus « Session terminée » : la session reste affichée, puisqu'elle tourne encore sur le site.
                    - **Correction :** Si ta fiche RP ne peut pas être chargée, la page le dit et propose Actualiser, au lieu d'ouvrir un éditeur vide dont l'enregistrement aurait effacé ta fiche.
                    - **Correction :** La liste des scènes n'affiche plus « Lance la première ! » quand le site ne répond pas, et l'aperçu de ta fiche ne prétend plus qu'elle est invisible en jeu.
                    - **Correction :** Tes amis RP et les personnages de ton compte se rechargent au retour du site, s'il était en maintenance au lancement du jeu.
                    """,
            BodyEn: """
                    - **Improvement:** When the website is under maintenance or unreachable, a banner says so at the top of the main window, of "My Open RP Session" and of the profile you are viewing. Lists and profiles that failed to load reload on their own as soon as it is back.
                    - **Improvement:** An action that fails during maintenance explains it with the same message everywhere, instead of "HTTP 503" or "the server refused the request".
                    - **Fix:** Ending your session during maintenance no longer announces "Session ended": the session stays on screen, since it is still live on the website.
                    - **Fix:** If your RP profile cannot be loaded, the page says so and offers Refresh, instead of opening an empty editor whose saving would have wiped your profile.
                    - **Fix:** The scene list no longer shows "Be the first to start one!" when the website does not respond, and the preview of your profile no longer claims it is hidden in game.
                    - **Fix:** Your RP friends and your account's characters reload once the website is back, if it was under maintenance when the game started.
                    """),
        new(
            Version: "2.16.0",
            TitleFr: "Le plugin te tutoie",
            TitleEn: "One voice in French",
            BodyFr: """
                    - **Amélioration :** Le plugin te tutoie partout, comme le site. Une partie des fenêtres te vouvoyait encore, parfois à côté d'un texte qui te tutoyait.
                    """,
            BodyEn: """
                    - **Improvement:** The French version of the plugin now addresses you informally everywhere, like the website. Some windows still used the formal form, sometimes right next to text that didn't.
                    """),
        new(
            Version: "2.15.1",
            TitleFr: "Des actualités à jour",
            TitleEn: "Up-to-date news",
            BodyFr: """
                    - **Correction :** Une actualité publiée sur le site pouvait mettre jusqu'à dix minutes à apparaître dans le plugin. La liste a maintenant au plus trente secondes quand vous ouvrez la fenêtre principale ou la page « Actualités », elle se relit ensuite toutes les trois minutes tant que la fenêtre reste ouverte, et le bouton « Actualiser » de la page la relit à la demande.
                    """,
            BodyEn: """
                    - **Fix:** A news item published on the website could take up to ten minutes to show up in the plugin. The list is now at most thirty seconds old when you open the main window or the "News" page, it then refreshes every three minutes while the window stays open, and the page's "Refresh" button reloads it on demand.
                    """),
        new(
            Version: "2.15.0",
            TitleFr: "La Nuit dorée",
            TitleEn: "The Golden Night",
            BodyFr: """
                    - **Nouveauté :** La page « Actualités », en bas de la barre latérale, affiche les nouvelles du site. « Lire » ouvre l'article complet avec ses images ; une pastille compte les nouvelles depuis votre dernière visite. L'actualité épinglée apparaît aussi en haut de la fenêtre principale.
                    - **Nouveauté :** L'équipe d'Eorzea Events peut vous transmettre des messages d'incident ou de maintenance, même sans personnage lié. Ils arrivent par notification Dalamud, aussi dans le chat s'ils sont importants, et au centre de l'écran s'ils sont critiques. Ils restent en bandeau en haut de la fenêtre principale jusqu'à ce que vous les fermiez.
                    - **Nouveauté :** Les fenêtres adoptent un habillage bleu nuit et doré, avec un fond plus transparent. Réglez l'opacité et le flou dans « Paramètres › Divers › Apparence ». Les fiches RP sans bannière affichent un ciel étoilé dont vous pouvez désactiver l'animation.
                    - **Nouveauté :** L'interface est disponible en italien, en allemand et en espagnol dans « Paramètres › Divers › Langue ». Les notes de version restent en anglais dans ces trois langues.
                    - **Nouveauté :** La barre latérale regroupe les pages sous « Jouer », « Communauté » et « Agenda ». Faites glisser son bord droit pour ajuster sa largeur ou la replier en icônes ; un double-clic sur ce bord permet aussi de la replier ou de la déplier.
                    - **Nouveauté :** « Réduire à la barre de titre » réduit la fenêtre principale à sa barre supérieure. Si vous jouez avec un personnage lié, « Dispo RP » permet d'y changer votre disponibilité. Cliquez sur le compteur de personnages pour rouvrir « Autour de moi ».
                    - **Amélioration :** Maintenez le bouton jusqu'à son remplissage pour confirmer une suppression ou un retrait, et pour refuser ou annuler une demande de relation ; relâchez avant la fin pour annuler le geste. Après un retrait dans « Amis RP », une notification propose « Annuler » pendant sept secondes.
                    - **Amélioration :** Dans « Autour de moi », ouvrez « Filtres » pour n'afficher que votre monde et filtrer par langue, niveau et approche ; « Réinitialiser » retire tous les filtres. Les cartes d'« Autour de moi » et de « Rencontres » mettent en évidence les noms, les statuts et les lieux ; dans « Rencontres », « Voir la fiche RP » devient le bouton principal.
                    - **Amélioration :** Dans « RP Ouvert », les scènes sont regroupées par zone, monde et autres serveurs ; votre disponibilité et votre session se règlent dans « Mon RP ». Les cartes de scène indiquent les coordonnées, l'instance et l'annexe résidentielle lorsqu'elles s'appliquent, avec leurs boutons regroupés en bas.
                    - **Amélioration :** Les fiches d'événement, de lieu et d'actualité présentent l'image en tête et les boutons en bas. Dans les descriptions, les intertitres sont plus grands et dorés, et les émojis en début de ligne sont remplacés par des icônes.
                    - **Amélioration :** L'interrupteur d'un réglage se place désormais à gauche de son libellé, et cliquer sur le libellé ou sur la description bascule aussi l'interrupteur. Les descriptions et les textes d'aide utilisent la taille du texte courant.
                    - **Correction :** Les lignes vides dans les descriptions d'événements, de lieux et de fiches RP séparent correctement les paragraphes.
                    - **Correction :** Les liens vers les pages du site s'ouvrent correctement depuis les descriptions.
                    - **Correction :** Dans « RP Ouvert », « Autres serveurs » n'inclut plus les scènes de votre monde situées dans une autre zone.
                    """,
            BodyEn: """
                    - **New:** The "News" page, at the bottom of the sidebar, displays news from the website. "Read" opens the full article with its images; a badge counts news published since your last visit. The pinned news item also appears at the top of the main window.
                    - **New:** The Eorzea Events team can send you incident or maintenance messages, even without a linked character. They arrive as Dalamud notifications, also in the chat when they are important, and in the middle of the screen when they are critical. They stay as a banner at the top of the main window until you dismiss them.
                    - **New:** Windows now use a midnight-blue and gold theme with a more transparent background. Adjust opacity and blur under "Settings › Misc › Appearance". RP profiles without a banner display a starry sky whose animation you can turn off.
                    - **New:** The interface is available in Italian, German and Spanish under "Settings › Misc › Language". Release notes remain in English in those three languages.
                    - **New:** The sidebar groups pages under "Play", "Community" and "Calendar". Drag its right edge to adjust its width or collapse it into icons; double-clicking that edge also collapses or expands it.
                    - **New:** "Collapse to the title bar" shrinks the main window to its top bar. When playing with a linked character, use "Open to RP" to change your availability there. Click the character counter to reopen "Around me".
                    - **Improvement:** Hold the button until it fills to confirm a deletion or removal, and to decline or cancel a relationship request; release early to cancel the gesture. After a removal in "RP friends", a notification offers "Undo" for seven seconds.
                    - **Improvement:** In "Around me", open "Filters" to show only your world and filter by language, level and approach; "Reset" clears all filters. Cards in "Around me" and "Encounters" highlight names, statuses and locations; in "Encounters", "View RP profile" becomes the primary button.
                    - **Improvement:** In "Open RP", scenes are grouped by zone, world and other servers; your availability and session are managed under "My RP". Scene cards show coordinates, the instance and the residential annex where applicable, with their buttons grouped at the bottom.
                    - **Improvement:** Event, venue and news windows display their image at the top and buttons at the bottom. In descriptions, subheadings are larger and gold, and leading emoji are replaced by icons.
                    - **Improvement:** A setting's switch now sits to the left of its label, and clicking the label or the description also toggles it. Descriptions and help texts use the regular text size.
                    - **Fix:** Blank lines in event, venue and RP profile descriptions correctly separate paragraphs.
                    - **Fix:** Links to website pages open correctly from descriptions.
                    - **Fix:** In "Open RP", "Other servers" no longer includes scenes on your world in another zone.
                    """),
        new(
            Version: "2.14.1",
            TitleFr: "Le bon chemin vers vos réglages",
            TitleEn: "The right way to your settings",
            BodyFr: """
                    - **Correction :** Sur une fiche de personnage réservée aux adultes, le bouton « Régler sur le site » ouvre la page « Confidentialité » de votre espace, où se trouve le réglage du contenu adulte. Il ouvrait jusqu'ici la page « Profil », qui ne le contient plus.
                    - **Correction :** Quand votre token n'est plus valide, la notification indique de le régénérer depuis la page « Plugin » de votre espace sur le site, et non plus depuis votre profil.
                    """,
            BodyEn: """
                    - **Fix:** On an adults-only character profile, the "Set it on the website" button opens the "Privacy" page of your dashboard, where the adult content setting lives. It used to open the "Profile" page, which no longer has it.
                    - **Fix:** When your token is no longer valid, the notification tells you to generate a new one from the "Plugin" page of your dashboard on the website, instead of from your profile.
                    """),
        new(
            Version: "2.14.0",
            TitleFr: "Le jeu de rôle ouvert reste du jeu de rôle ouvert",
            TitleEn: "Open roleplay stays open roleplay",
            BodyFr: """
                    - **Nouveauté :** Lorsque votre annonce ressemble à la présentation d'un établissement (ouverture, carte, tarifs, horaires réguliers, lien vers une brochure), le plugin le signale avant de publier et explique la différence : une scène ouverte annonce un moment de jeu ponctuel, qui disparaît au bout de quelques heures. Un bouton ouvre alors dans votre navigateur le formulaire d'enregistrement du lieu, nom et adresse déjà remplis d'après votre session ; un second publie quand même.
                    - **Nouveauté :** Ouvrir une scène à l'adresse exacte d'un établissement déjà enregistré sur le site n'est plus possible. Le plugin affiche le nom du lieu, ouvre sa fiche dans votre navigateur si vous le demandez, et renvoie vers la publication d'un évènement, qui reste dans le calendrier et que le bot Discord annonce aux serveurs abonnés. Les gérantes et gérants de ce lieu, elles et eux, gardent la possibilité d'y ouvrir une scène.
                    """,
            BodyEn: """
                    - **New:** When your announcement reads like a venue presentation (opening, menu, prices, regular hours, a link to a brochure), the plugin says so before publishing and explains the difference: an open scene announces a one-off moment of play, and it disappears after a few hours. One button then opens the venue registration form in your browser, with the name and address already filled in from your session; a second one publishes anyway.
                    - **New:** Opening a scene at the exact address of a venue already registered on the website is no longer possible. The plugin shows the venue name, opens its page in your browser on request, and points to publishing an event instead, which stays in the calendar and which the Discord bot announces to subscribed servers. The people who manage that venue can still open a scene there.
                    """),
        new(
            Version: "2.13.0",
            TitleFr: "Ouvert aux visiteurs sans compte",
            TitleEn: "Open to guests without an account",
            BodyFr: """
                    - **Nouveauté :** L'écran d'accueil propose deux choix au même rang : lier un personnage ou continuer sans compte.
                    - **Nouveauté :** Le bouton « + d'infos » d'un événement ouvre désormais le détail de l'événement (description entière, horaires de début et de fin, récurrence en clair, affiche, adresse du lieu, nombre d'inscrits et nombre de joueurs détectés sur place), avec un bouton pour accéder au lieu.
                    - **Nouveauté :** Les paramètres affichent aussi les personnages de votre compte qui ne sont pas liés sur cet ordinateur et précisent qu'il faut se connecter sur chacun.
                    - **Amélioration :** En mode « visiteur » (sans compte), vous conservez l'agenda des événements, l'annuaire des lieux, les scènes de jeu de rôle ouvertes, les fiches publiques des rôlistes croisés, les noms et titres de jeu de rôle sur les plaques, la mise en forme du chat et le carnet privé des rencontres.
                    - **Amélioration :** En mode « visiteur », aucune action nécessitant un personnage lié n'est proposée (ajout d'ami, proposition de relation, ouverture de scène, disponibilité, assistant de fiche), y compris via le menu du clic droit en jeu.
                    - **Amélioration :** Les pages « Mon profil RP » et « Amis RP » expliquent ce qui manque et proposent de lier un personnage ; un cadenas marque ces pages dans la barre latérale et la barre d'état indique « Mode visiteur ».
                    - **Amélioration :** Lier un personnage passe de trois à deux clics : le bouton de l'écran d'accueil ouvre directement la page de confirmation dans le navigateur.
                    - **Amélioration :** L'onglet « RP Ouvert » est refait pour s'aligner sur le reste de l'interface (cartes, en-têtes de section, interrupteur).
                    - **Amélioration :** Le curseur de durée d'une scène adopte le style du plugin.
                    - **Amélioration :** L'onglet des lieux s'affiche sur deux colonnes quand la fenêtre est assez large.
                    - **Correction :** La page « Amis RP » n'annonce plus « aucun ami » en l'absence de compte ; elle indique qu'aucun personnage n'est lié.
                    - **Correction :** L'assistant de couplage ne se rouvre plus à chaque connexion après avoir été écarté : il retient votre choix.
                    - **Correction :** Le nom de jeu de rôle respecte partout la forme choisie sur la fiche (nom seul, surnom seul, ou nom suivi du surnom) : chat, infobulle au survol, liste « Autour de moi », fiche consultée, notification d'arrivée et carnet des rencontres.
                    - **Correction :** Sur les plaques, le contour d'un nom coloré suit la couleur du nom et non plus le halo bleu du jeu.
                    - **Correction :** Éteindre le tag « jeu de rôle » retire immédiatement le nom de jeu de rôle ; il ne persiste plus jusqu'à une minute.
                    - **Correction :** Dans « RP Ouvert », la zone de défilement ne réserve plus dix lignes vides en bas et « Aucune session active » n'apparaît plus deux fois.
                    """,
            BodyEn: """
                    - **New:** The welcome screen now offers two equal choices: link a character or continue without an account.
                    - **New:** The "More info" button on an event now opens the event's own detail (full description, start and end times, readable recurrence, poster, venue address, number of sign-ups, and number of players detected on site), with a button to open the venue.
                    - **New:** Settings also list the characters on your account that are not linked on this computer and clarify that you need to log in on each one.
                    - **Improvement:** In guest mode (no account), you keep the events agenda, venues directory, open role-play scenes, public sheets of role-players you cross paths with, role-play names and titles on nameplates, chat formatting, and the private encounters log.
                    - **Improvement:** In guest mode, actions that require a linked character are no longer offered (add friend, propose relationship, open a scene, set availability, sheet assistant), including via the in-game right-click menu.
                    - **Improvement:** The "My RP profile" and "RP friends" pages explain what is missing and offer to link a character; a lock marks these pages in the sidebar and the status bar shows "Guest mode".
                    - **Improvement:** Linking a character now takes two clicks instead of three: the welcome screen button opens the browser confirmation page directly.
                    - **Improvement:** The "Open RP" tab has been redesigned to match the rest (cards, section headers, toggle).
                    - **Improvement:** The scene duration slider now uses the plugin's style.
                    - **Improvement:** The "Venues" tab switches to two columns when the window is wide enough.
                    - **Fix:** The "RP friends" page no longer claims "no friends" when you have no account; it now indicates that no character is linked.
                    - **Fix:** The linking assistant no longer reopens at every login after you dismissed it; it remembers your choice.
                    - **Fix:** The role-play name now follows the exact form chosen on the sheet (name only, nickname only, or name then nickname) everywhere: chat, hover tooltip, "Around me" list, viewed sheet, arrival notification, and encounters log.
                    - **Fix:** On nameplates, the outline of a colored name now follows the name's color instead of the game's blue glow.
                    - **Fix:** Turning off the game's Role-playing status removes the role-play name immediately; it no longer lingers for up to a minute.
                    - **Fix:** In "Open RP", the scroll area no longer reserves ten blank lines at the bottom and "No active session" no longer appears twice.
                    """),
        new(
            Version: "2.12.0",
            TitleFr: "Les relations se demandent",
            TitleEn: "Relationships are asked for",
            BodyFr: """
                    - **Nouveauté :** Un clic droit sur un rôliste propose « Proposer une relation ». Vous choisissez le lien parmi les neuf types de la fiche, vous y joignez une phrase si vous le souhaitez, et la personne visée reçoit une demande. La relation n'apparaît sur vos deux fiches qu'une fois qu'elle a accepté.
                    - **Nouveauté :** Les demandes que vous recevez s'affichent au-dessus de vos relations, dans votre fiche RP. Accepter ouvre le choix de votre propre type de lien, pré-rempli par l'inverse de celui qu'on vous propose : à qui se dit votre mentor, le plugin propose « élève ». Vous restez libre d'en choisir un autre, chacun nomme son côté du lien.
                    - **Nouveauté :** Une pastille sur l'entrée « Fiche RP » de la barre latérale compte les demandes qui attendent une réponse. Elle se met à jour chaque minute, et sans attendre après votre réponse.
                    - **Nouveauté :** Le bouton « Proposer une relation » figure aussi sur la fiche RP que vous consultez en jeu, là où se prend la décision d'y nouer un lien.
                    - **Amélioration :** Une relation qui pointe la fiche de quelqu'un porte désormais la mention « Liée ». Son type et sa note se changent par le bouton « Modifier », et la retirer demande une confirmation : le retrait efface aussi la ligne qui vous désigne sur la fiche d'en face.
                    - **Correction :** Renommer une relation liée dans l'éditeur en jeu la faisait disparaître des deux fiches. Le nom d'une relation liée est maintenant figé : il vient du personnage tel qu'il s'appelait quand la demande a été acceptée.
                    """,
            BodyEn: """
                    - **New:** Right-clicking a roleplayer offers "Propose a relationship". You pick the tie among the nine kinds of the profile, add a sentence if you want to, and the character you picked receives a request. The relationship appears on both profiles only once they accept.
                    - **New:** Requests you receive are listed above your relationships, in your RP profile. Accepting opens the choice of your own kind of tie, prefilled with the reverse of the one proposed to you: to someone calling themselves your mentor, the plugin suggests "student". You may pick another one, each side names its own.
                    - **New:** A badge on the "RP profile" sidebar entry counts the requests waiting for an answer. It refreshes every minute, and right after you answer.
                    - **New:** The "Propose a relationship" button also sits on the RP profile you are reading in game, where the decision to tie yourselves is made.
                    - **Improvement:** A relationship pointing at someone's profile now carries a "Linked" mark. Its kind and note are changed through the "Edit" button, and removing it asks for a confirmation: the removal also erases the line naming you on the other profile.
                    - **Fix:** Renaming a linked relationship in the in-game editor made it vanish from both profiles. The name of a linked relationship is now fixed: it comes from the character as they were named when the request was accepted.
                    """),
        new(
            Version: "2.11.0",
            TitleFr: "Le nom sur votre plaque",
            TitleEn: "The name on your nameplate",
            BodyFr: """
                    - **Nouveauté :** Vous choisissez le nom que porte votre plaque de personnage : votre nom RP, votre surnom, ou votre nom RP suivi de votre surnom entre guillemets. Le réglage est dans la section Identité de votre fiche, sous le champ Surnom.
                    """,
            BodyEn: """
                    - **New:** You choose the name your character's nameplate carries: your RP name, your nickname, or your RP name followed by your nickname in quotation marks. The setting is in your profile's Identity section, under the Nickname field.
                    """),
        new(
            Version: "2.10.1",
            TitleFr: "Corrections mineures",
            TitleEn: "Minor fixes",
            BodyFr: """
                    - **Amélioration :** Des corrections mineures et des optimisations ont été apportées au plugin.
                    """,
            BodyEn: """
                    - **Improvement:** Minor fixes and optimisations have been made to the plugin.
                    """),
        new(
            Version: "2.10.0",
            TitleFr: "Votre fiche se tient en jeu",
            TitleEn: "Your profile lives in game",
            BodyFr: """
                    - **Nouveauté :** Un personnage peut avoir jusqu'à trois fiches RP. Une seule est publique à la fois, celle que vous choisissez.
                    - **Nouveauté :** Les textes longs de la fiche s'écrivent dans une fenêtre dédiée, avec des boutons de mise en forme et un aperçu à droite.
                    - **Nouveauté :** Un onglet « Rencontres » garde la liste des personnages croisés en jeu, avec une note libre par personnage. Cette mémoire reste sur votre PC et n'est jamais envoyée au site.
                    - **Nouveauté :** Vous pouvez partager votre position pendant que vous êtes disponible pour du RP. Les personnes équipées du plugin peuvent alors placer un drapeau sur la carte à votre position. Celle-ci est arrondie et n'apparaît jamais sur le site.
                    - **Amélioration :** Le nom RP s'affiche sur la plaque du personnage dans la couleur choisie sur la fiche. Cette couleur ne s'applique jamais au nom réel d'un personnage.
                    - **Amélioration :** Le titre RP remplace désormais le titre habituel sur la plaque du personnage. Quand la disponibilité pour du RP est déclarée, « Dispo RP » s'affiche à la place du titre RP.
                    - **Amélioration :** Un glyphe s'affiche devant le nom de vos amis RP sur leur plaque de personnage.
                    - **Amélioration :** « Autour de moi » classe désormais les joueuses et joueurs selon leur distance : à portée de vue, dans la région ou ailleurs dans le monde.
                    - **Amélioration :** Le plugin utilise désormais une seule entrée dans la barre de statut. Un clic gauche ouvre la fenêtre, un clic droit change votre disponibilité.
                    - **Correction :** « Prolonger (+1h) » ajoute désormais une heure au temps restant de la session, au lieu de ramener sa durée restante à une heure.
                    """,
            BodyEn: """
                    - **New:** A character can have up to three RP profiles. Only one is public at a time, the one you choose.
                    - **New:** Long profile texts are written in a dedicated window, with formatting buttons and a preview on the right.
                    - **New:** An "Encounters" tab keeps the list of characters met in game, with a free-form note for each one. This memory stays on your PC and is never sent to the website.
                    - **New:** You can share your position while you are available for RP. Players with the plugin can then place a flag on the map at your position. That position is rounded, and never appears on the website.
                    - **Improvement:** The RP name appears on the character's nameplate in the colour chosen on the profile. That colour is never applied to a character's real name.
                    - **Improvement:** The RP title now replaces the usual title on the character's nameplate. When availability for RP is declared, "RP Avail" is shown instead of the RP title.
                    - **Improvement:** A glyph appears before the name of your RP friends on their nameplate.
                    - **Improvement:** "Around me" now sorts players by distance: in sight, in this region, or elsewhere in the world.
                    - **Improvement:** The plugin now uses a single entry in the server info bar. Left click opens the window, right click changes your availability.
                    - **Fix:** "Extend (+1h)" now adds an hour to the session's remaining time, instead of resetting that time to one hour.
                    """),
        new(
            Version: "2.9.0",
            TitleFr: "Chacun sous son nom RP",
            TitleEn: "Everyone under their RP name",
            BodyFr: """
                    - **Nouveauté :** Le nom RP remplace le nom du personnage sur sa plaque, dès lors que sa fiche est publique et son tag « Jeu de rôle » allumé. Le ciblage et le clic droit visent toujours le personnage réel, dont le nom reste lisible dans l'infobulle et dans « Autour de moi ».
                    - **Amélioration :** Les noms RP s'affichent dans le chat sans réglage à activer au préalable.
                    - **Amélioration :** Le nom RP sur les plaques et le nom RP dans le chat se coupent séparément, dans les onglets « Rôleplay » et « Discussion » des réglages.
                    """,
            BodyEn: """
                    - **New:** The RP name replaces the character name on their nameplate, as soon as their profile is public and their "Role-playing" tag is on. Targeting and right-click still reach the real character, whose name stays readable in the tooltip and in "Around me".
                    - **Improvement:** RP names appear in chat with no setting to switch on first.
                    - **Improvement:** RP names on nameplates and RP names in chat are turned off separately, in the "Roleplay" and "Chat" settings tabs.
                    """),
        new(
            Version: "2.8.1",
            TitleFr: "La disponibilité RP dit enfin la même chose partout",
            TitleEn: "RP availability now says the same thing everywhere",
            BodyFr: """
                    - **Correction :** « Dispo RP » ne s'affiche plus au-dessus des personnages dont seul le tag « Jeu de rôle » est allumé. Le titre revient aux personnes qui se sont déclarées disponibles ; les autres restent visibles dans « Autour de moi ».
                    - **Correction :** La barre de statut reflète une disponibilité déclarée depuis le site.
                    - **Correction :** La question « rester disponible ? » est de nouveau posée à la connexion quand le réglage est actif.
                    - **Correction :** Une session de RP ouvert ne perd plus son lieu après une déconnexion.
                    """,
            BodyEn: """
                    - **Fix:** "RP Avail" no longer appears above characters who only have the game's "Role-playing" tag on. The title goes back to players who declared themselves available; the others remain visible in "Around me".
                    - **Fix:** The server info bar reflects an availability declared from the website.
                    - **Fix:** The "stay available?" prompt is asked again at login when the setting is on.
                    - **Fix:** An open RP session no longer loses its location after a disconnection.
                    """),
        new(
            Version: "2.8.0",
            TitleFr: "Les réglages en onglets, l'infobulle sous Ctrl",
            TitleEn: "Tabbed settings, tooltip on Ctrl",
            BodyFr: """
                    - **Amélioration :** L'infobulle des joueurs disponibles ne s'affiche plus qu'en maintenant **Ctrl**. La touche se change, ou se retire, dans les réglages.
                    - **Amélioration :** Les réglages sont rangés en cinq onglets : Personnages, Discussion, Rôleplay, Notifications et Divers.
                    - **Amélioration :** L'infobulle a sa propre carte de réglages, au lieu d'être rangée au bas du profil RP.
                    - **Correction :** Une couleur de chat choisie à la roue chromatique était oubliée à la fermeture des réglages.
                    - **Merci :** À Fan, qui a signalé l'infobulle envahissante.
                    """,
            BodyEn: """
                    - **Improvement:** The tooltip on available players now only appears while **Ctrl** is held. The key can be changed, or removed, in the settings.
                    - **Improvement:** Settings are split into five tabs: Characters, Chat, Roleplay, Notifications and Misc.
                    - **Improvement:** The tooltip has its own settings card, instead of sitting at the bottom of the RP profile.
                    - **Fix:** A chat colour picked from the colour wheel was forgotten when the settings closed.
                    - **Thanks:** To Fan, who reported the intrusive tooltip.
                    """),
        new(
            Version: "2.7.2",
            TitleFr: "Les couleurs du chat au choix",
            TitleEn: "Chat colours, your way",
            BodyFr: """
                    - **Amélioration :** Les couleurs des emotes, du hors jeu et des répliques se choisissent sur une roue chromatique, et non plus dans une courte liste.
                    - **Amélioration :** Un nom RP s'affiche dans la couleur de la fiche de son porteur. Le réglage de couleur du nom RP disparaît.
                    - **Correction :** La pastille de couleur par défaut affichait une teinte que le chat ne reprenait pas.
                    - **Correction :** Des libellés de boutons étaient coupés.
                    - **Merci :** À Liraphyra, qui a remonté le bug des couleurs.
                    """,
            BodyEn: """
                    - **Improvement:** Emote, out of character and speech colours are picked on a colour wheel instead of a short list.
                    - **Improvement:** An RP name appears in the colour of its owner's profile. The RP name colour setting is gone.
                    - **Fix:** The default colour swatch showed a shade the chat did not use.
                    - **Fix:** Some button labels were cut off.
                    - **Thanks:** To Liraphyra, who reported the colour bug.
                    """),
        new(
            Version: "2.7.1",
            TitleFr: "Le chat en couleurs, la fiche en onglets",
            TitleEn: "Coloured chat, tabbed profile",
            BodyFr: """
                    - **Nouveauté :** Les personnages dont le tag **Jeu de rôle** est actif et la fiche visible apparaissent dans « Autour de moi ».
                    - **Nouveauté :** Cibler ou survoler quelqu'un de la liste affiche son nom RP, son état et son coup d'œil, sans ouvrir sa fiche.
                    - **Nouveauté :** Le chat colore les emotes, le hors jeu et les répliques. Le message envoyé n'est jamais modifié.
                    - **Amélioration :** La disponibilité suit le tag **Jeu de rôle** : tag retiré, le personnage sort de la liste, et y revient dès qu'il est remis.
                    - **Amélioration :** La fiche s'édite en cinq onglets, et ses interrupteurs s'enregistrent d'eux-mêmes.
                    - **Amélioration :** Un réglage de confidentialité en moins : la fiche est visible ou elle ne l'est pas.
                    - **Sécurité :** Une fiche marquée **contenu sensible** ne s'ouvre que si le compte du lecteur accepte ce contenu.
                    """,
            BodyEn: """
                    - **New:** Characters with the **Role-playing** tag on and a visible profile show up in "Around me".
                    - **New:** Targeting or hovering someone from the list shows their RP name, state and glance, without opening their profile.
                    - **New:** Chat colours emotes, out of character text and spoken lines. The message sent is never altered.
                    - **Improvement:** Availability follows the **Role-playing** tag: tag off, the character leaves the list, and returns as soon as it is back on.
                    - **Improvement:** The profile is edited in five tabs, and its toggles save themselves.
                    - **Improvement:** One privacy setting fewer: the profile is viewable or it is not.
                    - **Security:** A profile flagged as **sensitive content** only opens if the reader's account accepts that content.
                    """),
        new(
            Version: "2.6.2",
            TitleFr: "Codes de sync",
            TitleEn: "Sync codes",
            BodyFr: """
                    - **Nouveauté :** Les codes de sync (**Snowcloak**, **Umbra** et consorts) arrivent sur la fiche RP, avec le choix de qui peut les voir.
                    - **Nouveauté :** Un clic copie le code depuis la fiche de quelqu'un d'autre.
                    """,
            BodyEn: """
                    - **New:** Sync codes (**Snowcloak**, **Umbra** and others) are now on the RP profile, with a choice of who can see them.
                    - **New:** One click copies the code from someone else's profile.
                    """),
        new(
            Version: "2.6.0",
            TitleFr: "Les fiches RP prennent des couleurs",
            TitleEn: "RP profiles get their colours",
            BodyFr: """
                    - **Nouveauté :** La **bannière**, la **couleur d'accent** et le **portrait** réglés sur le site s'affichent sur la fiche.
                    - **Nouveauté :** L'**adhésion** débloque un cadre de portrait, un titre personnalisé sous le nom et son animation.
                    - **Nouveauté :** L'**équipe du site** peut afficher son badge, désactivé par défaut.
                    - **Amélioration :** La fiche se met à jour d'elle-même après une modification faite sur le site. Un rafraîchissement manuel reste possible.
                    """,
            BodyEn: """
                    - **New:** The **banner**, **accent colour** and **portrait** set on the website now show on the profile.
                    - **New:** **Membership** unlocks a portrait frame, a custom title under the name and its animation.
                    - **New:** The **site team** can display its badge, off by default.
                    - **Improvement:** The profile refreshes itself after an edit made on the website. Manual refresh is still available.
                    """),
        new(
            Version: "2.5.2",
            TitleFr: "Plus de faux « lien expiré » après un téléport",
            TitleEn: "No more false \"link expired\" after a teleport",
            BodyFr: """
                    - **Correction :** Le faux **« lien expiré »** après un téléport a disparu : le jeton survit aux écrans de chargement.
                    - **Correction :** Une révocation n'est signalée qu'après plusieurs refus consécutifs. Un incident réseau passager ne suffit plus.
                    """,
            BodyEn: """
                    - **Fix:** The false **"link expired"** after a teleport is gone: the token survives loading screens.
                    - **Fix:** A revocation is only reported after several consecutive rejections. A passing network hiccup no longer counts.
                    """),
        new(
            Version: "2.5.1",
            TitleFr: "L'historique des nouveautés, rattrapé",
            TitleEn: "The what's new history, caught up",
            BodyFr: """
                    - **Correction :** Les versions 2.3.1 à 2.5.0 étaient sorties **sans notes** : tout ce qui a été manqué est déplié ci-dessous.
                    - **Correction :** La fenêtre s'ouvre dès qu'une version non lue a des notes, même si la version installée n'en a pas.
                    """,
            BodyEn: """
                    - **Fix:** Versions 2.3.1 to 2.5.0 shipped **without notes**: everything that was missed is expanded below.
                    - **Fix:** The window opens as soon as an unread version has notes, even when the installed one has none.
                    """),
        new(
            Version: "2.5.0",
            TitleFr: "Compteur « sur place » partout",
            TitleEn: "\"On site\" count everywhere",
            BodyFr: """
                    - **Amélioration :** Le compteur **sur place** d'un RP ouvert fonctionne dans toutes les zones, et plus seulement en quartier résidentiel.
                    - **Amélioration :** L'**instance publique** entre dans le décompte : deux personnages dans « Thanalan occidental 1 » et « 2 » ne sont plus comptés ensemble.
                    """,
            BodyEn: """
                    - **Improvement:** The **on site** count for an open RP session works in every zone, not only in housing wards.
                    - **Improvement:** The **public instance** counts: two characters in "Western Thanalan 1" and "2" are no longer counted together.
                    """),
        new(
            Version: "2.4.1",
            TitleFr: "Une panne ne ressemble plus à une liste vide",
            TitleEn: "An outage no longer looks like an empty list",
            BodyFr: """
                    - **Nouveauté :** Les personnages détectés sur place, l'avertissement de contenu sensible et le numéro d'appartement s'affichent.
                    - **Correction :** Site injoignable ou erreur serveur : les listes **gardent leur contenu** et proposent de réessayer, au lieu de paraître vides.
                    - **Correction :** L'enregistrement d'une fiche dit s'il a réussi, et un champ vidé est réellement effacé.
                    - **Correction :** Douze thèmes et neuf races restaient en français dans la version anglaise.
                    """,
            BodyEn: """
                    - **New:** Characters detected on site, the sensitive content warning and the apartment number now appear.
                    - **Fix:** Site unreachable or server error: lists **keep their content** and offer to retry, instead of looking empty.
                    - **Fix:** Saving a profile reports whether it worked, and a cleared field is really erased.
                    - **Fix:** Twelve themes and nine races stayed in French in the English build.
                    """),
        new(
            Version: "2.4.0",
            TitleFr: "Amis RP et confidentialité",
            TitleEn: "RP friends and privacy",
            BodyFr: """
                    - **Nouveauté :** Nouvel onglet **Amis RP** : les personnages à qui la fiche est ouverte, avec marqueur de réciprocité et note privée.
                    - **Nouveauté :** L'ajout se fait par **clic droit sur un personnage**, sans notification envoyée.
                    - **Nouveauté :** Nouvel échelon de visibilité **« Mes amis RP »**, avec un aperçu de ce qu'un ami voit.
                    - **Correction :** Republier une fiche depuis le jeu n'écrase plus les réglages faits sur le site : page web, indexation et sections masquées restent en place.
                    """,
            BodyEn: """
                    - **New:** New **RP friends** tab: the characters the profile is open to, with a mutual marker and a private note.
                    - **New:** Adding a friend happens by **right-clicking a character**, with no notification sent.
                    - **New:** New **"My RP friends"** visibility tier, with a preview of what a friend sees.
                    - **Fix:** Republishing a profile from the game no longer overwrites settings made on the website: web page, search indexing and hidden sections stay as they were.
                    """),
        new(
            Version: "2.3.2",
            TitleFr: "Accroches et thèmes conservés",
            TitleEn: "Hooks and themes preserved",
            BodyFr: """
                    - **Correction :** L'assistant de première configuration effaçait les **accroches**, les **thèmes recherchés** et les **thèmes évités**. Il ne touche plus qu'à ce qu'il affiche.
                    """,
            BodyEn: """
                    - **Fix:** The first-time setup wizard erased **hooks**, **sought themes** and **avoided themes**. It now only touches what it displays.
                    """),
        new(
            Version: "2.3.1",
            TitleFr: "Fiche préservée et portrait agrandi",
            TitleEn: "Profile preserved, larger portrait",
            BodyFr: """
                    - **Nouveauté :** Portrait plus grand dans la fiche comme dans les listes, et cliquable pour l'afficher en grand.
                    - **Correction :** La **disponibilité RP** n'efface plus ce qui ne s'édite que sur le site : le reste de la fiche est laissé intact.
                    - **Correction :** La disponibilité RP affiche une erreur au lieu de rester allumée à tort quand le serveur refuse.
                    - **Correction :** Plus de seconde barre de défilement dans les fenêtres à pied fixe.
                    """,
            BodyEn: """
                    - **New:** Larger portrait in the profile and in lists, clickable to view it full size.
                    - **Fix:** **RP availability** no longer wipes what can only be edited on the website: the rest of the profile is left intact.
                    - **Fix:** RP availability shows an error instead of wrongly staying on when the server refuses.
                    - **Fix:** No more second scrollbar in windows with a fixed footer.
                    """),
        new(
            Version: "2.3.0",
            TitleFr: "Nouvelle interface, fiches RP et confidentialité",
            TitleEn: "A new interface, RP profiles and privacy",
            BodyFr: """
                    - **Nouveauté :** Interface repensée : navigation par menu latéral, cartes plus lisibles, et textes du site rendus avec leur mise en forme.
                    - **Nouveauté :** Une **fiche RP par personnage**, partagée section par section, avec le référencement par les moteurs désactivé par défaut.
                    - **Nouveauté :** Page **Autour de moi**, et clic droit sur un personnage pour consulter sa fiche.
                    - **Nouveauté :** Événements regroupés par jour, avec recherche, filtres et bouton **Y aller** via Lifestream.
                    - **Correction :** Un RP démarré en quartier résidentiel affiche la bonne zone.
                    - **Correction :** Le plugin ne plante plus au changement de zone.
                    """,
            BodyEn: """
                    - **New:** Redesigned interface: sidebar navigation, clearer cards, and website text rendered with its formatting.
                    - **New:** One **RP profile per character**, shared section by section, with search engine listing off by default.
                    - **New:** New **Around me** page, plus right-click on a character to view their profile.
                    - **New:** Events grouped by day, with search, filters and a **Go there** button via Lifestream.
                    - **Fix:** An RP session started in a housing ward shows the right zone.
                    - **Fix:** The plugin no longer crashes when changing zone.
                    """),
        new(
            Version: "2.2.0",
            TitleFr: "Un jeton par personnage",
            TitleEn: "One token per character",
            BodyFr: """
                    - **Nouveauté :** **Un jeton d'accès par personnage** au lieu d'un seul pour tout le compte, choisi automatiquement selon le personnage connecté.
                    - **Nouveauté :** Plusieurs personnages liés se gèrent depuis les paramètres.
                    - **Nouveauté :** Paliers de fidélité et suivi de présence dans les établissements.
                    - **Correction :** Les événements annulés disparaissaient de la liste sans explication.
                    """,
            BodyEn: """
                    - **New:** **One access token per character** instead of a single account-wide one, picked automatically for the character in play.
                    - **New:** Several linked characters can be managed from the settings.
                    - **New:** Loyalty tiers and presence tracking in venues.
                    - **Fix:** Cancelled events vanished from the list without explanation.
                    """),
        new(
            Version: "2.1.0",
            TitleFr: "Disponibilité RP et première fiche",
            TitleEn: "RP availability and the first profile",
            BodyFr: """
                    - **Nouveauté :** La **disponibilité RP** devient un statut permanent plutôt qu'une annonce ponctuelle.
                    - **Nouveauté :** Première version de la **fiche RP** : niveau de jeu, mode d'approche, langues.
                    - **Nouveauté :** Les informations de logement accompagnent la présence, de quoi se faire retrouver dans un quartier résidentiel.
                    """,
            BodyEn: """
                    - **New:** **RP availability** becomes a lasting status rather than a one-off announcement.
                    - **New:** First version of the **RP profile**: play level, approach style, languages.
                    - **New:** Housing details travel with presence, making a character findable inside a residential ward.
                    """),
        new(
            Version: "2.0.0",
            TitleFr: "Refonte de la configuration",
            TitleEn: "Setup rework",
            BodyFr: """
                    - **Amélioration :** Fenêtre de configuration et composants d'interface repensés : la liaison du compte est plus claire à la première utilisation.
                    """,
            BodyEn: """
                    - **Improvement:** Reworked setup window and interface components: linking an account is clearer on first use.
                    """),
    ];

    /// <summary>
    /// Vrai si cette version est plus récente que celle déjà acquittée, donc à
    /// déplier dans l'historique.
    ///
    /// Une version illisible est considérée comme nouvelle : mieux vaut montrer
    /// une entrée de trop que d'en cacher une que le joueur n'a jamais vue.
    /// </summary>
    public static bool IsUnseen(string version, string? lastSeen)
    {
        if (string.IsNullOrWhiteSpace(lastSeen)) return true;
        if (!Version.TryParse(version, out var current)) return true;
        return !Version.TryParse(lastSeen, out var seen) || current > seen;
    }
}
