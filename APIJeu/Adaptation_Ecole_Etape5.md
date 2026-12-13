# MyLittleRPG — Adaptation du projet à l'école (étape 5)

## 1. Récupérer le projet

- Récupérer la dernière version du projet (git pull si le dépôt est configuré, sinon copier les fichiers).
- Ouvrir la solution dans Visual Studio 2022 et restaurer les packages NuGet.
- Vérifier que MyLittleRPGAPI est le projet de démarrage (.NET 8).

## 2. Configurer la base de données de l'école

Dans `MyLittleRPGAPI`, la connexion utilisée dans `Program.cs` est `DefaultConnection` et non `Default`.

Configurer la connexion suivante avec le vrai mot de passe de l'école. De préférence, clic droit sur le projet API > Gérer les secrets utilisateur, puis ajouter dans `secrets.json` :

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=sql.decinfo-cchic.ca;Port=33306;Database=a26_sda_2033511;Uid=dev-2033511;Pwd=MOT_DE_PASSE;"
  }
}
```

Ne pas publier le mot de passe sur GitHub. Retirer également les identifiants réels éventuellement présents dans `appsettings.json` avant le push. Si un secret a déjà été publié, le changer.

## 3. Appliquer les migrations

Dans Visual Studio : Outils > Gestionnaire de package NuGet > Console du Gestionnaire de package. Sélectionner MyLittleRPGAPI comme projet par défaut.

```powershell
Update-Database
```

La migration `AjoutInstanceMonsterEtVilleDomicile` existe déjà : ne pas la recréer. Elle ajoute les instances de monstres et les coordonnées de la ville domicile.

Vérifier que la connexion cible bien la base de l'école avant d'exécuter la commande.

## 4. Adapter l'API pour l'école (HTTP)

Si HTTPS fonctionne à l'école, conserver la configuration HTTPS actuelle (7156) et passer directement à la section 6 en conservant les URL HTTPS. Sinon, utiliser les réglages HTTP ci-dessous uniquement pour le développement local.

Dans `Program.cs`, remplacer la politique du cookie par :

```csharp
options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
options.Cookie.SameSite = SameSiteMode.Lax;
```

Conserver `HttpOnly = true` et les réponses 401/403.

Éviter la redirection HTTPS en développement :

```csharp
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
```

Sélectionner le profil `http` dans Visual Studio (pas IIS Express). L'API sera accessible à `http://localhost:5143/swagger`.

Ces réglages HTTP ne sont pas destinés à un déploiement public. Utiliser localhost pour les deux applications, sans mélanger localhost et 127.0.0.1.

## 5. Adapter les URL du site Web (si HTTP)

Dans `MyLittleRPGWeb/app.js` :

```javascript
const API_BASE_URL = "http://localhost:5143/api";
```

Dans `MyLittleRPGWeb/auth.js` :

```javascript
const AUTH_API_URL = "http://localhost:5143/api";
```

Conserver `credentials: "include"` dans les requêtes fetch authentifiées.

Si HTTPS est conservé, les deux URL doivent plutôt être `https://localhost:7156/api`.

## 6. Vérifier le CORS

Dans `Program.cs`, conserver la politique existante et vérifier les origines :

```csharp
policyBuilder
    .WithOrigins("http://localhost:8080", "http://localhost:8000", "http://localhost:5500")
    .AllowAnyHeader()
    .AllowAnyMethod()
    .AllowCredentials();
```

Conserver `app.UseCors("CorsPolicy");` avant l'authentification et l'autorisation. Ne pas utiliser AllowAnyOrigin avec AllowCredentials.

## 7. Vérifier les données et démarrer l'API

Dans MySQL, vérifier :

```sql
SELECT DATABASE();
SELECT COUNT(*) FROM Monster;
SELECT COUNT(*) FROM Tile;
SELECT COUNT(*) FROM InstanceMonsters;
SELECT COUNT(*) FROM Tile WHERE TypeTuile = 4;
```

La table Monster doit contenir les types de monstres importés précédemment (réutiliser l'outil d'importation si elle est vide). Les migrations ne transfèrent pas les données locales.

Au démarrage, l'API génère les tuiles manquantes (2 500 au total), les instances de monstres (jusqu'à 300) et initialise les villes domiciles manquantes. Une carte déjà existante ne sera pas automatiquement remplacée. La régénération des monstres utilise un seuil de 10 manquants.

## 8. Facultatif — Régénérer l'ancienne carte de l'école

Seulement si nécessaire pour appliquer la nouvelle distribution des villes (1 % au lieu de 5 %). Si la carte actuelle convient, sauter cette section.

**Attention : cette opération efface la carte, les instances de monstres et les découvertes de tous les personnages de cette base. Faire une sauvegarde, vérifier que la base est bien la tienne et arrêter l'API avant de continuer.** Les utilisateurs, les personnages et leurs statistiques sont conservés.

```sql
SET SQL_SAFE_UPDATES = 0;
START TRANSACTION;
UPDATE Personnages SET VilleDomicileX = NULL, VilleDomicileY = NULL;
DELETE FROM InstanceMonsters;
DELETE FROM TuilesDecouvertes;
DELETE FROM Tile;
COMMIT;
SET SQL_SAFE_UPDATES = 1;
```

En cas d'erreur avant le COMMIT, exécuter ROLLBACK plutôt que de valider une opération partielle. Adapter la casse des noms de tables si nécessaire.

Redémarrer l'API pour recréer la carte et initialiser les domiciles. Vérifier qu'il existe des villes et que chaque personnage a un domicile valide. Arrêter ensuite l'API avant de repositionner les personnages et de redécouvrir leur zone de départ :

```sql
START TRANSACTION;
UPDATE Personnages
SET PositionX = VilleDomicileX, PositionY = VilleDomicileY
WHERE VilleDomicileX IS NOT NULL AND VilleDomicileY IS NOT NULL;

INSERT INTO TuilesDecouvertes (IdPersonnage, PositionX, PositionY)
SELECT p.IdPersonnage, t.PositionX, t.PositionY
FROM Personnages p
JOIN Tile t ON ABS(t.PositionX - p.PositionX) <= 1
           AND ABS(t.PositionY - p.PositionY) <= 1
WHERE NOT EXISTS (
    SELECT 1 FROM TuilesDecouvertes td
    WHERE td.IdPersonnage = p.IdPersonnage
      AND td.PositionX = t.PositionX AND td.PositionY = t.PositionY
);
COMMIT;
```

Vérifier qu'aucune instance de monstre n'occupe la position d'un personnage (les domiciles sont des villes, donc normalement exclus de la génération).

## 9. Démarrer le site Web

Démarrer l'API dans Visual Studio, puis ouvrir un terminal dans `MyLittleRPGWeb` :

```powershell
python -m http.server 5500
```

Ouvrir `http://localhost:5500` dans le navigateur. Si le port est occupé, utiliser 8000 ou 8080 (déjà autorisés dans le CORS ci-dessus).

## 10. Tests rapides

- [ ] Swagger accessible.
- [ ] Inscription, connexion et déconnexion fonctionnelles.
- [ ] Carte et personnage chargés.
- [ ] Monstres visibles et statistiques consultables.
- [ ] Combat, expérience et retour au domicile fonctionnels.
- [ ] Simulateur hors ligne fonctionnel.
- [ ] Mémoire de la carte et changement de thème fonctionnels.

## En cas de problème

| Problème | Vérification |
|---|---|
| Failed to fetch | API démarrée, port et protocole corrects dans les deux JS, CORS, redirection HTTPS. |
| 401 après connexion | Cookie, SameSite, SecurePolicy, credentials: include, même hostname. Effacer les anciens cookies et se reconnecter. |
| Erreur MySQL | Identifiants, réseau de l'école, port 33306, base sélectionnée. |
| Table ou colonne inexistante | Update-Database sur la bonne base. |
| Aucun monstre | Vérifier la table Monster, les tuiles admissibles et les logs de démarrage. |
| Ancienne carte | La génération complète ne remplace pas les tuiles existantes. Voir section 8 si nécessaire. |

Note : procédure basée sur les archives du projet et les modifications réalisées pendant l'étape 5. Les réglages réseau et la migration restent à tester sur le poste de l'école.
