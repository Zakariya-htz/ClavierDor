using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ClavierDor.Migrations
{
    /// <inheritdoc />
    public partial class AddQuestions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Players",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Role = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Players", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Questions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Text = table.Column<string>(type: "TEXT", nullable: false),
                    OptionA = table.Column<string>(type: "TEXT", nullable: false),
                    OptionB = table.Column<string>(type: "TEXT", nullable: false),
                    OptionC = table.Column<string>(type: "TEXT", nullable: false),
                    OptionD = table.Column<string>(type: "TEXT", nullable: false),
                    CorrectAnswer = table.Column<char>(type: "TEXT", nullable: false),
                    Hint = table.Column<string>(type: "TEXT", nullable: false),
                    Difficulty = table.Column<int>(type: "INTEGER", nullable: false),
                    Category = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GameSessions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PlayerId = table.Column<int>(type: "INTEGER", nullable: false),
                    Score = table.Column<int>(type: "INTEGER", nullable: false),
                    CurrentQuestionIndex = table.Column<int>(type: "INTEGER", nullable: false),
                    Level = table.Column<int>(type: "INTEGER", nullable: false),
                    Stage = table.Column<int>(type: "INTEGER", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    JokerAvailable = table.Column<bool>(type: "INTEGER", nullable: false),
                    StartedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    EndedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameSessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GameSessions_Players_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "Players",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Scores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    GameSessionId = table.Column<int>(type: "INTEGER", nullable: false),
                    QuestionId = table.Column<int>(type: "INTEGER", nullable: false),
                    IsCorrect = table.Column<bool>(type: "INTEGER", nullable: false),
                    PointsEarned = table.Column<int>(type: "INTEGER", nullable: false),
                    AnsweredAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Scores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Scores_GameSessions_GameSessionId",
                        column: x => x.GameSessionId,
                        principalTable: "GameSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Scores_Questions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "Questions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Questions",
                columns: new[] { "Id", "Category", "CorrectAnswer", "Difficulty", "Hint", "OptionA", "OptionB", "OptionC", "OptionD", "Text" },
                values: new object[,]
                {
                    { 1, "Front", 'B', 0, "Elle se place dans le <head>.", "<style>", "<link>", "<css>", "<script>", "Quelle balise HTML est utilisée pour lier une feuille de style CSS ?" },
                    { 2, "Front", 'C', 0, "Axe principal de Flexbox.", "align-items: center", "text-align: center", "justify-content: center", "margin: auto", "Quelle propriété CSS permet de centrer un élément horizontalement avec Flexbox ?" },
                    { 3, "Front", 'B', 0, "C'est la représentation de la page en mémoire.", "Data Object Model", "Document Object Model", "Dynamic Object Manager", "Document Oriented Method", "Que signifie DOM en JavaScript ?" },
                    { 4, "Front", 'C', 0, "La méthode la plus classique pour cibler un ID.", "getElement()", "querySelector()", "getElementById()", "findById()", "Quelle méthode JavaScript permet de sélectionner un élément par son ID ?" },
                    { 5, "Front", 'B', 0, "4 couches autour du contenu.", "Un framework CSS", "Content + Padding + Border + Margin", "Un système de grille", "Un modèle de couleurs", "Qu'est-ce que le CSS Box Model ?" },
                    { 6, "Front", 'D', 0, "Viewport Width.", "px", "em", "rem", "vw", "Quelle unité CSS est relative à la taille de la fenêtre ?" },
                    { 7, "Front", 'B', 0, "Utile pour les formulaires.", "Supprime l'élément", "Empêche le comportement par défaut du navigateur", "Propage l'événement", "Recharge la page", "Que fait `event.preventDefault()` en JavaScript ?" },
                    { 8, "Front", 'C', 1, "Elle s'applique lors d'un changement d'état.", "animation", "transform", "transition", "keyframe", "Quelle propriété CSS crée une animation de transition ?" },
                    { 9, "Front", 'B', 1, "Égalité stricte vs souple.", "Aucune différence", "=== vérifie aussi le type", "== est plus rapide", "=== ne fonctionne que sur les strings", "Quelle est la différence entre `==` et `===` en JavaScript ?" },
                    { 10, "Front", 'A', 1, "Lignes ET colonnes.", "Un système de mise en page en 2D", "Une bibliothèque JavaScript", "Un système de mise en page en 1D", "Un framework CSS", "Qu'est-ce que le CSS Grid ?" },
                    { 11, "Front", 'C', 1, "C'est un bug historique de JavaScript.", "null", "undefined", "object", "boolean", "Que retourne `typeof null` en JavaScript ?" },
                    { 12, "Front", 'B', 1, "Comme empiler.", "add()", "push()", "append()", "insert()", "Quelle méthode permet d'ajouter un élément à la fin d'un tableau JS ?" },
                    { 13, "Front", 'A', 1, "React compare avant de mettre à jour.", "Une copie légère du DOM réel pour optimiser les mises à jour", "Un DOM stocké en base de données", "Un DOM côté serveur", "Une extension Chrome", "Qu'est-ce que le Virtual DOM dans React ?" },
                    { 14, "Front", 'D', 1, "Il ne bouge pas.", "relative", "fixed", "absolute", "static", "Quelle est la valeur par défaut de `position` en CSS ?" },
                    { 15, "Front", 'C', 1, "Transformation sans mutation.", "Filtre les éléments", "Trie le tableau", "Crée un nouveau tableau transformé", "Retourne le premier élément", "Que fait `Array.prototype.map()` en JavaScript ?" },
                    { 16, "Front", 'B', 1, "CSS avec des super-pouvoirs.", "Un framework JavaScript", "Un préprocesseur CSS", "Un langage de template HTML", "Un gestionnaire de paquets", "Qu'est-ce que le SASS/SCSS ?" },
                    { 17, "Front", 'B', 3, "La fonction se souvient de son contexte de création.", "Une fonction qui ferme la page", "Une fonction qui mémorise son environnement lexical", "Une classe abstraite", "Un type de boucle", "BOSS : Expliquez le concept de closure en JavaScript." },
                    { 18, "Front", 'B', 3, "Le HTML est généré avant d'arriver dans le navigateur.", "Le rendu de la page côté client", "Le rendu de la page côté serveur avant envoi au client", "Un système de cache", "Un protocole réseau", "BOSS : Qu'est-ce que le SSR (Server Side Rendering) ?" },
                    { 19, "Front", 'B', 3, "Accessibilité pour tous.", "Un framework CSS", "Des directives pour rendre le web accessible aux personnes handicapées", "Un protocole de sécurité", "Un standard de compression d'images", "BOSS : Qu'est-ce que le Web Accessibility (WCAG) ?" },
                    { 20, "Front", 'B', 2, "L'un touche la structure, l'autre les pixels.", "Ce sont deux mots pour la même chose", "Reflow recalcule la géométrie, repaint redessine visuellement", "Repaint est plus lent que reflow", "Reflow ne concerne que les images", "CLAVIER D'OR : Quelle est la différence entre repaint et reflow dans le navigateur ?" },
                    { 21, "Back", 'A', 0, "Fait le lien entre objets et tables SQL.", "Object Relational Mapping", "Open Resource Manager", "Object Runtime Model", "Optimized Request Method", "Que signifie ORM ?" },
                    { 22, "Back", 'C', 0, "Création.", "GET", "PUT", "POST", "PATCH", "Quelle méthode HTTP est utilisée pour créer une ressource ?" },
                    { 23, "Back", 'B', 0, "Condition sur les lignes.", "Trie les résultats", "Filtre les lignes", "Groupe les résultats", "Joint deux tables", "Que fait la clause SQL WHERE ?" },
                    { 24, "Back", 'B', 0, "Unicité garantie.", "La première colonne d'une table", "Un identifiant unique pour chaque ligne", "Une clé de chiffrement", "Un index de recherche", "Qu'est-ce qu'une clé primaire en base de données ?" },
                    { 25, "Back", 'B', 0, "Architecture d'API web.", "Rapid Execution Standard Technology", "Representational State Transfer", "Remote Execution Service Tool", "Resource Exchange Standard Type", "Que signifie REST en développement web ?" },
                    { 26, "Back", 'B', 0, "Tout ou rien.", "Une requête de suppression", "Un ensemble d'opérations atomiques", "Une connexion à la BDD", "Un type d'index", "Qu'est-ce qu'une transaction SQL ?" },
                    { 27, "Back", 'D', 0, "La page introuvable classique.", "200", "403", "500", "404", "Quel code HTTP signifie 'Non trouvé' ?" },
                    { 28, "Back", 'B', 1, "Sécurité critique.", "Une technique d'optimisation", "Une attaque exploitant des requêtes SQL malveillantes", "Un type de jointure", "Un ORM spécifique", "Qu'est-ce que l'injection SQL ?" },
                    { 29, "Back", 'B', 1, "Les orphelins de gauche.", "Aucune différence", "LEFT JOIN retourne aussi les lignes sans correspondance à gauche", "INNER JOIN est plus lent", "LEFT JOIN ne fonctionne qu'avec 2 tables", "Quelle est la différence entre INNER JOIN et LEFT JOIN ?" },
                    { 30, "Back", 'A', 1, "Éviter la duplication de code.", "Don't Repeat Yourself", "Dynamic Runtime Yield", "Distributed Resource Yield", "Data Routing YAML", "Qu'est-ce que le principe DRY ?" },
                    { 31, "Back", 'A', 1, "Comme l'index d'un livre.", "Une copie triée d'une colonne pour accélérer les recherches", "Le numéro d'une ligne", "Une clé étrangère", "Un type de contrainte", "Qu'est-ce qu'un index en base de données ?" },
                    { 32, "Back", 'A', 1, "4 propriétés des transactions.", "Atomicité, Cohérence, Isolation, Durabilité", "Asynchrone, Concurrence, Intégration, Distribution", "Authentification, Chiffrement, Intégrité, Décentralisation", "Agrégation, Compression, Index, Déduplication", "Que signifie ACID en base de données ?" },
                    { 33, "Back", 'B', 1, "Token signé encodé en Base64.", "Java Web Tool", "JSON Web Token pour l'authentification", "JavaScript Worker Thread", "Joint Web Transaction", "Qu'est-ce que le JWT ?" },
                    { 34, "Back", 'B', 1, "Identité vs permissions.", "Ce sont deux mots identiques", "Authentification = qui es-tu, autorisation = que peux-tu faire", "Autorisation précède toujours l'authentification", "L'authentification concerne les APIs uniquement", "Quelle est la différence entre authentification et autorisation ?" },
                    { 35, "Back", 'B', 1, "Décomposition par domaine métier.", "Une petite application monolithique", "Un service indépendant avec une responsabilité unique", "Un service avec moins de 100 lignes de code", "Un conteneur Docker", "Qu'est-ce qu'un microservice ?" },
                    { 36, "Back", 'B', 1, "Redis, Memcached.", "Un type de chiffrement", "Stocker temporairement des données pour accélérer les accès", "Un algorithme de tri", "Un protocole réseau", "Qu'est-ce que le caching ?" },
                    { 37, "Back", 'A', 3, "Consistancy, Availability, Partition tolerance.", "Un système distribué ne peut garantir que 2 des 3 propriétés : Cohérence, Disponibilité, Tolérance aux partitions", "Un théorème de tri", "Un protocole de consensus", "Une méthode de chiffrement", "BOSS : Qu'est-ce que le CAP Theorem ?" },
                    { 38, "Back", 'B', 3, "Schéma fixe vs schéma flexible.", "SQL est plus rapide que NoSQL", "SQL est structuré et relationnel, NoSQL est flexible et non-relationnel", "NoSQL n'utilise pas de serveur", "SQL ne supporte pas les transactions", "BOSS : Quelle est la différence entre SQL et NoSQL ?" },
                    { 39, "Back", 'A', 3, "L'état = replay de tous les événements.", "Un design pattern qui stocke les changements d'état comme une séquence d'événements", "Un système de log d'erreurs", "Un protocole de messaging", "Un type de cache", "BOSS : Qu'est-ce que l'Event Sourcing ?" },
                    { 40, "Back", 'B', 2, "Include() ou eager loading résout ce problème.", "Une erreur de syntaxe SQL", "1 requête pour la liste + N requêtes pour chaque élément = très lent sans eager loading", "Un problème de connexion", "Un bug de pagination", "CLAVIER D'OR : Expliquez le N+1 query problem en ORM." },
                    { 41, "Mobile", 'A', 0, "Le format d'installation Android.", "Application Package Kit", "Android Program Key", "App Process Kernel", "Android Publishing Kit", "Que signifie APK dans le développement Android ?" },
                    { 42, "Mobile", 'C', 0, "Google l'a adopté en 2017.", "Java", "Swift", "Kotlin", "C#", "Quel langage est officiellement recommandé pour le développement Android ?" },
                    { 43, "Mobile", 'B', 0, "Créé par Apple en 2014.", "Kotlin", "Swift", "Dart", "Objective-Java", "Quel langage est utilisé pour le développement iOS natif ?" },
                    { 44, "Mobile", 'A', 0, "JavaScript → composants natifs.", "Un framework mobile qui utilise JavaScript pour créer des apps natives", "Une version mobile de React.js uniquement pour iOS", "Un émulateur Android", "Un langage de programmation", "Qu'est-ce que React Native ?" },
                    { 45, "Mobile", 'B', 0, "Depuis 2008.", "Google Play", "App Store", "Apple Market", "iOS Hub", "Quel est le store officiel d'Apple pour les applications ?" },
                    { 46, "Mobile", 'B', 0, "Android Studio en inclut un.", "Un vrai téléphone de test", "Un logiciel simulant un appareil mobile sur ordinateur", "Un compilateur de code mobile", "Un outil de débogage réseau", "Qu'est-ce qu'un émulateur en développement mobile ?" },
                    { 47, "Mobile", 'A', 0, "Web app installable comme une app native.", "Progressive Web App", "Private Web Access", "Portable Widget Application", "Professional Web Assembly", "Que signifie PWA ?" },
                    { 48, "Mobile", 'B', 1, "Un seul code pour iOS, Android, Web.", "Un framework iOS uniquement", "Un framework cross-platform de Google utilisant Dart", "Un langage de programmation de Google", "Un outil de build Android", "Qu'est-ce que Flutter ?" },
                    { 49, "Mobile", 'B', 1, "onCreate → onStart → onResume → onPause...", "La durée de vie de l'application", "Les états (onCreate, onStart, onResume...) d'un écran Android", "Le processus de publication sur le Play Store", "La gestion de la mémoire", "Qu'est-ce que le cycle de vie d'une Activity Android ?" },
                    { 50, "Mobile", 'B', 1, "Media queries en CSS.", "Une technique pour accélérer les animations", "Une conception qui adapte l'interface à toutes les tailles d'écran", "Un framework CSS", "Un protocole de communication", "Qu'est-ce que le responsive design en mobile ?" },
                    { 51, "Mobile", 'A', 1, "Kit d'outils pour développer.", "Software Development Kit", "System Design Key", "Server Data Kernel", "Secure Device Kit", "Que signifie SDK dans le développement mobile ?" },
                    { 52, "Mobile", 'A', 1, "myapp://profil/123", "Un lien qui ouvre directement un écran spécifique d'une application", "Un lien vers un site web profond", "Une technique de compression", "Un protocole Bluetooth", "Qu'est-ce que le deep linking en mobile ?" },
                    { 53, "Mobile", 'B', 1, "Swift/Kotlin vs React Native/Flutter.", "L'app native est gratuite, l'hybride est payante", "L'app native est développée pour une plateforme spécifique, l'hybride tourne sur plusieurs", "L'hybride est plus rapide que la native", "Il n'y a pas de différence", "Quelle est la principale différence entre app native et app hybride ?" },
                    { 54, "Mobile", 'A', 1, "FCM pour Android, APNs pour iOS.", "Un message envoyé par le serveur vers l'application sur l'appareil", "Une notification que l'utilisateur envoie", "Un type de requête HTTP", "Un système de mise à jour", "Qu'est-ce que le push notification ?" },
                    { 55, "Mobile", 'A', 1, "Latitude/longitude via le capteur GPS.", "Une API permettant d'obtenir la position de l'appareil", "Un protocole réseau", "Un capteur photo", "Un type de stockage", "Qu'est-ce que la géolocalisation GPS en développement mobile ?" },
                    { 56, "Mobile", 'B', 1, "Idéal pour les paramètres simples.", "Une base de données relationnelle", "Un stockage clé-valeur léger pour les préférences utilisateur", "Un système de fichiers chiffré", "Une API cloud", "Qu'est-ce que le stockage local sur mobile (SharedPreferences / UserDefaults) ?" },
                    { 57, "Mobile", 'A', 3, "Le ViewModel expose les données à la View.", "Model-View-ViewModel : sépare la logique UI de la logique métier", "Multiple Views Virtual Machine", "Model-View-View-Manager", "Un framework de test", "BOSS : Qu'est-ce que le pattern MVVM en développement mobile ?" },
                    { 58, "Mobile", 'B', 3, "Réutiliser les cellules visibles.", "Charger tous les éléments d'un coup", "Utiliser RecyclerView/FlatList avec virtualisation et lazy loading", "Mettre la liste en cache complet", "Réduire la taille des polices", "BOSS : Comment optimiser les performances d'une liste longue sur mobile ?" },
                    { 59, "Mobile", 'B', 3, "Doze mode, App Standby.", "Un paramètre de luminosité", "Des restrictions système limitant les tâches en arrière-plan pour économiser la batterie", "Un protocole de charge rapide", "Un type de capteur", "BOSS : Qu'est-ce que le Battery Optimization en Android ?" },
                    { 60, "Mobile", 'B', 2, "Kotlin Coroutines, async/await en Swift.", "Ce sont deux mots identiques", "Les coroutines sont plus légères, suspendables et n'occupent pas un thread entier en attendant", "Les threads sont plus modernes que les coroutines", "Les coroutines ne fonctionnent que sur iOS", "CLAVIER D'OR : Quelle est la différence entre threads et coroutines en mobile ?" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_GameSessions_PlayerId",
                table: "GameSessions",
                column: "PlayerId");

            migrationBuilder.CreateIndex(
                name: "IX_Scores_GameSessionId",
                table: "Scores",
                column: "GameSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_Scores_QuestionId",
                table: "Scores",
                column: "QuestionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Scores");

            migrationBuilder.DropTable(
                name: "GameSessions");

            migrationBuilder.DropTable(
                name: "Questions");

            migrationBuilder.DropTable(
                name: "Players");
        }
    }
}
