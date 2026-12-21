# Feuille de notes — Examen pratique 2

ASP.NET Core, EF Core, LINQ et JavaScript — MyLittleRPG

## 1. LINQ

| Méthode | Utilité |
|---|---|
| Where | Filtrer |
| OrderBy / OrderByDescending | Trier |
| ThenBy / ThenByDescending | Tri secondaire |
| Select | Projection |
| Skip / Take | Pagination |
| Any | Vérifier une existence |
| CountAsync | Compter |
| FindAsync | Rechercher par clé primaire |
| FirstOrDefaultAsync | Premier résultat ou null |
| ToListAsync | Exécuter la requête |

```csharp
var monstres = await _context.Monster
    .Where(m => m.forceBase >= forceMin)
    .OrderByDescending(m => m.forceBase)
    .ThenBy(m => m.Id)
    .ToListAsync();
```

### Pagination

```csharp
if (page < 1 || taillePage < 1)
    return BadRequest("Pagination invalide.");
var query = _context.Monster.Where(m => m.forceBase >= forceMin);
var total = await query.CountAsync();
var totalPages = (int)Math.Ceiling((double)total / taillePage);
var resultats = await query.OrderBy(m => m.Id)
    .Skip((page - 1) * taillePage).Take(taillePage).ToListAsync();
```
Compter avant Skip/Take et toujours trier avant de paginer.

## 2. DTO et projection

```csharp
public class MonsterCombatDTO
{
    public int Id { get; set; }
    public string Nom { get; set; } = "";
    public int Force { get; set; }
}
```

```csharp
var resultats = await _context.Monster
    .Where(m => m.forceBase >= forceMin)
    .Select(m => new MonsterCombatDTO {
        Id = m.Id, Nom = m.nom, Force = m.forceBase
    }).ToListAsync();
return Ok(resultats);
```

### Validation

```csharp
[Required, MaxLength(50)]
public string Nom { get; set; } = "";
[Required, MaxLength(250)]
public string Description { get; set; } = "";
[Required, Range(0, 100)]
public int? CoutMana { get; set; }
```
Avec `[ApiController]`, un DTO invalide produit automatiquement un 400. Un DTO évite aussi d'exposer des propriétés sensibles et des références circulaires.

## 3. Relations EF Core

- Un-à-un : `HasOne().WithOne()`
- Un-à-plusieurs : `HasOne().WithMany()`
- Plusieurs-à-plusieurs : `HasMany().WithMany()`

```csharp
var instances = await _context.InstanceMonsters
    .Include(i => i.Monster).Include(i => i.Tuile).ToListAsync();
var utilisateurs = await _context.Utilisateurs
    .Include(u => u.Personnage)
    .ThenInclude(p => p!.VilleDomicile).ToListAsync();
```
Include charge une navigation directe; ThenInclude une navigation de l'entité incluse. Une projection directe peut souvent remplacer Include.

### Plusieurs-à-plusieurs

Dans Personnage :
```csharp
public ICollection<Competence> Competences { get; set; } = new List<Competence>();
```
Dans Competence :
```csharp
public ICollection<Personnage> Personnages { get; set; } = new List<Personnage>();
```
Dans le contexte :
```csharp
public DbSet<Competence> Competences { get; set; }
// Dans OnModelCreating :
modelBuilder.Entity<Competence>().HasMany(c => c.Personnages)
    .WithMany(p => p.Competences);
```
EF crée une table intermédiaire avec deux clés étrangères et une clé primaire composée.

```powershell
Add-Migration AjoutCompetences
Update-Database
# Annuler une migration non appliquée :
Remove-Migration
```

## 4. Contrôleur et CRUD

```csharp
[Route("api/[controller]")]
[ApiController]
public class CompetenceController : ControllerBase
{
    private readonly MyLittleRPGContext _context;
    public CompetenceController(MyLittleRPGContext context) { _context = context; }
}
```
### Provenance des paramètres (Model Binding)

| Attribut | Provenance | Exemple |
|---|---|---|
| `[FromBody]` | Corps HTTP (généralement JSON) | `[FromBody] SimulationDTO dto` |
| `[FromQuery]` | Paramètres après `?` | `[FromQuery] int page` |
| `[FromRoute]` | Chemin de l’URL | `[FromRoute] int id` |
| `[FromHeader]` | En-têtes HTTP | `[FromHeader(Name = "Accept-Language")] string langue` |
| `[FromForm]` | Données de formulaire | `[FromForm] IFormFile image` |
| `[FromServices]` | Injection de dépendances côté serveur | `[FromServices] MyLittleRPGContext context` |

```csharp
// GET /api/Monster/42
[HttpGet("{id}")]
public IActionResult Obtenir([FromRoute] int id) { /* ... */ }

// GET /api/Monster/recherche?forceMin=10&page=2
[HttpGet("recherche")]
public IActionResult Rechercher([FromQuery] int forceMin, [FromQuery] int page) { /* ... */ }

// POST /api/Expedition/simuler — JSON : { "nombreEvenements": 5 }
[HttpPost("simuler")]
public IActionResult Simuler([FromBody] SimulationDTO dto) { /* ... */ }

// PUT /api/Competence/42 — ID dans la route, DTO dans le corps
[HttpPut("{id}")]
public IActionResult Modifier([FromRoute] int id, [FromBody] CompetenceDTO dto) { /* ... */ }
```

Exemples de signatures (corps des méthodes à compléter).

Avec `[ApiController]`, ASP.NET Core déduit généralement la provenance : paramètre présent dans la route → FromRoute; objet complexe non enregistré comme service → FromBody; autre paramètre simple → FromQuery. Les annotations explicites améliorent la lisibilité.

Un seul `[FromBody]` par action : regrouper les propriétés dans un DTO. Pour les fichiers, utiliser `[FromForm]` avec `multipart/form-data`. `[FromServices]` ne reçoit aucune donnée du client. Les claims d’authentification se récupèrent avec `User.FindFirstValue()`, pas avec un attribut From.


### GET
```csharp
[HttpGet("{id}")]
public async Task<IActionResult> Get(int id)
{
    var c = await _context.Competences.FindAsync(id);
    if (c == null) return NotFound();
    return Ok(new { c.IdCompetence, c.Nom, c.Description, c.CoutMana });
}
```
### POST
```csharp
[HttpPost]
public async Task<IActionResult> Creer([FromBody] CompetenceDTO dto)
{
    var c = new Competence { Nom = dto.Nom, Description = dto.Description,
        CoutMana = dto.CoutMana!.Value };
    _context.Competences.Add(c);
    await _context.SaveChangesAsync();
    return StatusCode(201, c);
}
```
### PUT
```csharp
[HttpPut("{id}")]
public async Task<IActionResult> Modifier(int id, [FromBody] CompetenceDTO dto)
{
    var c = await _context.Competences.FindAsync(id);
    if (c == null) return NotFound();
    c.Nom = dto.Nom;
    c.Description = dto.Description;
    c.CoutMana = dto.CoutMana!.Value;
    await _context.SaveChangesAsync();
    return NoContent();
}
```
Le Change Tracker détecte les modifications des entités suivies : Update() inutile ici.
### DELETE (entité entière)
```csharp
[HttpDelete("{id}")]
public async Task<IActionResult> Supprimer(int id)
{
    var c = await _context.Competences.FindAsync(id);
    if (c == null) return NotFound();
    _context.Competences.Remove(c);
    await _context.SaveChangesAsync();
    return NoContent();
}
```

## 5. Associations

### Ajouter
```csharp
var personnage = await _context.Personnages.Include(p => p.Competences)
    .FirstOrDefaultAsync(p => p.IdPersonnage == personnageId);
if (personnage == null) return NotFound();
var competence = await _context.Competences.FindAsync(competenceId);
if (competence == null) return NotFound();
if (personnage.Competences.Any(c => c.IdCompetence == competenceId))
    return Conflict();
personnage.Competences.Add(competence);
await _context.SaveChangesAsync();
return NoContent();
```
### Retirer (après récupération du personnage avec Include)
```csharp
var competence = personnage.Competences.FirstOrDefault(c => c.IdCompetence == competenceId);
if (competence == null) return NotFound();
personnage.Competences.Remove(competence);
await _context.SaveChangesAsync();
return NoContent();
```
`_context.Competences.Remove(c)` supprime l'entité; `personnage.Competences.Remove(c)` retire seulement l'association.

## 6. Codes HTTP

| Code | Méthode | Signification |
|---|---|---|
| 200 | Ok() | Succès avec contenu |
| 201 | StatusCode(201, objet) | Création |
| 204 | NoContent() | Succès sans contenu |
| 400 | BadRequest() | Requête invalide |
| 401 | Unauthorized() | Non authentifié |
| 403 | Forbid() | Accès interdit |
| 404 | NotFound() | Introuvable |
| 409 | Conflict() | Conflit |
| 500 | StatusCode(500) | Erreur serveur |

## 7. Authentification et autorisation

```csharp
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
```
```csharp
[Authorize]
[HttpGet("me/competences")]
public async Task<IActionResult> GetMesCompetences()
{
    var idUtilisateur = User.FindFirstValue(ClaimTypes.NameIdentifier);
    if (!int.TryParse(idUtilisateur, out int id)) return Unauthorized();
    var personnage = await _context.Personnages.Include(p => p.Competences)
        .FirstOrDefaultAsync(p => p.UtilisateurId == id);
    if (personnage == null) return NotFound();
    return Ok(personnage.Competences.Select(c => new ConsultationCompetenceDTO {
        IdCompetence = c.IdCompetence, Nom = c.Nom,
        Description = c.Description, CoutMana = c.CoutMana
    }).OrderBy(c => c.CoutMana).ToList());
}
```
Pour une action sur un personnage récupéré par son ID, vérifier le propriétaire :
```csharp
if (personnage.UtilisateurId != id) return Forbid();
```
Protéger les routes de modification selon les permissions requises. Ne jamais faire confiance aux seuls identifiants du client.

Claims : NameIdentifier = ID utilisateur; Name = pseudo; Role = rôle si configuré.

### Middleware (Program.cs)
```csharp
app.UseCors("NomPolitique");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
```
Un middleware intervient dans le pipeline HTTP. `_next(context)` transmet au suivant.

# JavaScript

## 8. Fonction API générique
```javascript
const API_URL = "https://localhost:7156/api";
async function apiRequest(url, options = {}) {
    const response = await fetch(`${API_URL}${url}`, {
        ...options, credentials: "include"
    });
    if (!response.ok) {
        const message = await response.text();
        throw new Error(message || `Erreur HTTP ${response.status}`);
    }
    if (response.status === 204) return null;
    return response.json();
}
```
fetch effectue la requête; ...options décompose les options; credentials inclut les cookies; response.ok vérifie le succès; await attend la promesse. Un 204 n'a pas de JSON.

## 9. DOM et événements
```javascript
const element = document.getElementById("nom");
const nom = element.value;
const id = Number(element.value);
element.textContent = "Succès";
element.innerHTML = "";
element.className = "succes";
const cellule = document.createElement("td");
ligne.appendChild(cellule);
document.getElementById("formulaire").reset();
document.getElementById("btnRechercher").addEventListener("click", rechercher);
document.getElementById("formulaire").addEventListener("submit", creer);
```
Dans une fonction de soumission : `event.preventDefault()` empêche le rechargement de la page.

## 10. GET
```javascript
async function rechercherMonstres() {
    const message = document.getElementById("message");
    message.textContent = "";
    message.className = "";
    try {
        const forceMin = document.getElementById("forceMin").value;
        const monstres = await apiRequest(`/Monster/statistiques-combat?forceMin=${forceMin}`);
        afficherMonstres(monstres);
    } catch (error) {
        message.textContent = error.message;
        message.className = "erreur";
    }
}
```
## 11. Tableau dynamique
```javascript
function afficherMonstres(monstres) {
    const resultats = document.getElementById("resultats");
    resultats.innerHTML = "";
    monstres.forEach(monstre => {
        const ligne = document.createElement("tr");
        const celluleId = document.createElement("td");
        celluleId.textContent = monstre.id;
        const celluleNom = document.createElement("td");
        celluleNom.textContent = monstre.nom;
        ligne.appendChild(celluleId);
        ligne.appendChild(celluleNom);
        resultats.appendChild(ligne);
    });
}
```
Structure : tbody > tr > td. L'ordre des appendChild détermine les colonnes. Respecter les IDs HTML et les propriétés JSON.

## 12. POST
```javascript
async function creerCompetence(event) {
    event.preventDefault();
    const message = document.getElementById("messageCompetence");
    message.textContent = "";
    message.className = "";
    try {
        const competence = {
            nom: document.getElementById("nom").value,
            description: document.getElementById("description").value,
            coutMana: Number(document.getElementById("coutMana").value)
        };
        await apiRequest("/Competence", {
            method: "POST", headers: { "Content-Type": "application/json" },
            body: JSON.stringify(competence)
        });
        message.textContent = "Création réussie !";
        message.className = "succes";
        document.getElementById("formCompetence").reset();
    } catch (error) {
        message.textContent = error.message;
        message.className = "erreur";
    }
}
```
## 13. PUT
Même structure que POST, avec l'identifiant et la méthode PUT.
```javascript
const id = Number(document.getElementById("modifId").value);
await apiRequest(`/Competence/${id}`, {
    method: "PUT", headers: { "Content-Type": "application/json" },
    body: JSON.stringify(competence)
});
```
## 14. DELETE
```javascript
if (!confirm("Confirmer la suppression ?")) return;
await apiRequest(`/Competence/${id}`, { method: "DELETE" });
```
Pas de body nécessaire lorsque les identifiants sont dans l'URL.

## 15. Boutons dynamiques
Dans le forEach :
```javascript
const celluleAction = document.createElement("td");
const bouton = document.createElement("button");
bouton.textContent = "Retirer";
bouton.className = "btnSupprimer";
bouton.addEventListener("click", () => {
    retirerMaCompetence(competence.idCompetence);
});
celluleAction.appendChild(bouton);
ligne.appendChild(celluleAction);
```
- `addEventListener("click", fonction)` : appel au clic.
- `addEventListener("click", () => fonction(id))` : appel avec paramètre au clic.
- `addEventListener("click", fonction(id))` : exécution immédiate, erreur habituelle.

## 16. Retrait dynamique
```javascript
async function retirerMaCompetence(competenceId) {
    const message = document.getElementById("messageMesCompetences");
    message.textContent = "";
    message.className = "";
    if (!confirm("Retirer cette compétence ?")) return;
    try {
        const personnage = await apiRequest("/Personnage/me");
        const personnageId = personnage.idPersonnage;
        await apiRequest(`/Competence/${personnageId}/competences/${competenceId}`, {
            method: "DELETE"
        });
        await rechercherMesCompetences();
        message.textContent = "Compétence retirée !";
        message.className = "succes";
    } catch (error) {
        message.textContent = error.message;
        message.className = "erreur";
    }
}
```
Le bouton transmet l'ID de la compétence. GET récupère le personnage connecté, DELETE retire l'association, puis GET actualise le tableau. Attention : si rechercherMesCompetences intercepte ses erreurs sans les relancer, le succès peut masquer une erreur d'actualisation.

## 17. Communication front/API

JavaScript (fetch + JSON) → contrôleur API → EF Core (LINQ) → MySQL → réponse HTTP + JSON → actualisation du DOM.

## 18. Démarrage et dépannage
```powershell
python -m http.server 5500
dotnet dev-certs https --trust
```
Front : http://localhost:5500 ; API maison : https://localhost:7156 ; API école : http://localhost:5143. Adapter API_URL et la configuration des cookies/CORS à l'environnement.

| Erreur | Vérification |
|---|---|
| Failed to fetch | API démarrée, port, HTTPS, CORS |
| 401 | Cookie, connexion, credentials |
| 403 | Permissions, propriétaire |
| 404 | Route, contrôleur, ID |
| 400 | DTO, JSON |
| Unexpected end of JSON input | Réponse 204 |
| Cannot read properties of null | ID HTML |
| Variable is not defined | Nom ou portée |
| Table inexistante | Migrations, connexion BD |
| Bouton exécuté immédiatement | Fonction fléchée manquante |

## Checklist avant l'examen

- [ ] LINQ : filtrage, tri, pagination
- [ ] DTO : validation et projection
- [ ] Include et ThenInclude
- [ ] Relations plusieurs-à-plusieurs et migrations
- [ ] GET, POST, PUT, DELETE
- [ ] Ajouter et retirer une association
- [ ] Authorize, claims, vérification du propriétaire
- [ ] apiRequest, cookies, async/await
- [ ] Formulaires et événements
- [ ] Tableau et boutons dynamiques
- [ ] Actualisation sans rechargement
- [ ] Gestion des erreurs HTTP

Cette feuille couvre les exercices guidés, pas nécessairement toutes les notions de l'examen officiel. Les exemples CRUD isolés doivent être protégés selon les autorisations requises dans une application réelle.
