const API_BASE_URL = "https://localhost:7156/api";
//const API_BASE_URL = "http://localhost:5143/api";

const TILE_TYPES_URL = {
    0: "img/Plains.png",
    1: "img/River.png",
    2: "img/Mountain.png",
    3: "img/Forest.png",
    4: "img/Town.png",
    5: "img/Road.png"
};

let personnage = null;
let currentOffset = { x: 0, y: 0 };
let worldData = [];
let selectedTile = null;
let isLoading = false;

// Effectuer une requête authentifiée
async function apiRequest(url, options = {}) {
    const response = await fetch(`${API_BASE_URL}${url}`, {
        ...options,
        credentials: "include"
    });

    if (!response.ok) {
        const message = await response.text();
        throw new Error(message || `Erreur HTTP ${response.status}`);
    }

    return response.json();
}

// Charger le personnage et la carte
async function loadWorldArea() {
    if (isLoading) return;

    setLoadingState(true);

    try {
        personnage = await apiRequest("/Personnage/me");

        const vision = await apiRequest("/Personnage/vision");

        currentOffset = {
            x: vision.positionX,
            y: vision.positionY
        };

        worldData = vision.tuiles;

        renderWorld();
        updateUI();
        afficherPersonnage();
        chargerStatistiquesJoueur();

        setAPIStatus("connected", "Connecté");
    } catch (error) {
        console.error(error);
        setAPIStatus("error", "Erreur de chargement");
    } finally {
        setLoadingState(false);
    }
}

// Générer la carte 5 x 5
function renderWorld() {
    const worldContent = document.getElementById("world-content");
    if (!worldContent) return;

    const grid = document.createElement("div");
    grid.className = "world-grid";
    grid.style.gridTemplateColumns = "repeat(5, 1fr)";

    const minX = currentOffset.x - 2;
    const minY = currentOffset.y - 2;

    for (let row = 0; row < 5; row++) {
        for (let col = 0; col < 5; col++) {
            const x = minX + col;
            const y = minY + row;

            const tileData = worldData.find(t =>
                t.positionX === x && t.positionY === y
            );

            grid.appendChild(createTileElement(tileData, x, y));
        }
    }

    worldContent.replaceChildren(grid);
}

// Créer une case
function createTileElement(tileData, x, y) {
    const tile = document.createElement("div");
    tile.className = "tile";
    tile.style.position = "relative";

    // Tuile inconnue ou non découverte
    if (!tileData || !tileData.decouvert) {
        tile.classList.add("tile-unexplored");
        tile.style.background = "#252932";
        tile.textContent = "?";
        tile.title = `(${x}, ${y}) - Non découvert`;
        tile.style.cursor = "pointer";

        // Explorer la tuile au clic
        tile.addEventListener("click", () => {
            explorerTuile(x, y);
        });

    } else {
        // Tuile découverte
        tile.classList.add(`tile-${tileData.typeTuile}`);

        if (!tileData.estTraversable) {
            tile.classList.add("non-traversable");
        }

        const image = document.createElement("img");
        image.src = TILE_TYPES_URL[tileData.typeTuile];
        image.alt = "Terrain";
        image.style.width = "100%";
        image.style.height = "100%";
        image.style.objectFit = "cover";

        tile.appendChild(image);
        tile.title = `(${x}, ${y})`;
        tile.style.cursor = "pointer";

        // Afficher le monstre présent sur la tuile
        if (tileData.monstre && tileData.monstre.estVivant) {
            const monstre = document.createElement("img");

            monstre.className = "monster-sprite";
            monstre.src = tileData.monstre.spriteUrl;
            monstre.alt = tileData.monstre.nom;

            monstre.style.position = "absolute";
            monstre.style.top = "50%";
            monstre.style.left = "50%";
            monstre.style.transform = "translate(-50%, -50%)";
            monstre.style.width = "80%";
            monstre.style.height = "80%";
            monstre.style.objectFit = "contain";
            monstre.style.pointerEvents = "none";
            monstre.style.zIndex = "1";

            tile.appendChild(monstre);

            tile.title = `(${x}, ${y}) - ${tileData.monstre.nom}
                Niveau ${tileData.monstre.niveau}`;
        }
        // Sélectionner la tuile au clic
        tile.addEventListener("click", event => {
            selectTile(tileData, event.currentTarget);
        });
    }

    // Afficher le personnage sur sa position actuelle 
    if (
        currentOffset &&
        x === currentOffset.x &&
        y === currentOffset.y
    ) {
        const player = document.createElement("div");
        player.className = "player-marker";
        player.textContent = "🧍";
        player.style.position = "absolute";
        player.style.top = "50%";
        player.style.left = "50%";
        player.style.transform = "translate(-50%, -50%)";
        player.style.pointerEvents = "none";
        player.style.fontSize = "24px";
        player.style.zIndex = "2";

        tile.appendChild(player);
    }

    return tile;
}

// Déplacer le personnage dans la direction spécifiée
async function moveView(direction) {
    if (isLoading) return;

    const directions = {
        north: { x: 0, y: -1 },
        south: { x: 0, y: 1 },
        east: { x: 1, y: 0 },
        west: { x: -1, y: 0 }
    };

    const mouvement = directions[direction.toLowerCase()];

    if (!mouvement) {
        console.error("Direction inconnue :", direction);
        return;
    }

    const x = currentOffset.x + mouvement.x;
    const y = currentOffset.y + mouvement.y;

    try {
        const response = await fetch(
            `${API_BASE_URL}/Personnage/deplacer?x=${x}&y=${y}`,
            {
                method: "PUT",
                credentials: "include"
            }
        );

        if (!response.ok) {
            const erreur = await response.text();
            throw new Error(erreur || `Erreur HTTP ${response.status}`);
        }

        const resultat = await response.json();

        await loadWorldArea();

        if (resultat.resultat) {
            afficherResultatCombat(resultat);
}

    } catch (erreur) {
        console.error("Déplacement impossible :", erreur);
        alert(`Déplacement impossible : ${erreur.message}`);
    }
}

// Actualiser la carte
async function refreshWorld() {
    await loadWorldArea();
}

// Sélectionner une tuile
async function selectTile(tileData, element) {

    // Si la tuile est inconnue, tenter de l'explorer
    if (!tileData || !tileData.decouvert) {
        const x = Number(element.dataset.x);
        const y = Number(element.dataset.y);

        if (!Number.isInteger(x) || !Number.isInteger(y)) {
            console.error("Coordonnées de la tuile introuvables.");
            return;
        }

        await explorerTuile(x, y);
        return;
    }

    // Retirer l'ancienne sélection
    document.querySelectorAll(".tile.selected").forEach(tile => {
        tile.classList.remove("selected");
    });

    element.classList.add("selected");
    selectedTile = tileData;

    showTileDetails(tileData);
}

// Afficher les détails de la tuile et donc si un monstre est présent, ses statistiques
function showTileDetails(tile) {
    const panel = document.getElementById("tile-details-panel");
    const details = document.getElementById("tile-details");

    if (!panel || !details) return;

    details.innerHTML = `
        <div class="detail-row">
            <span class="detail-label">Position :</span>
            <span>(${tile.positionX}, ${tile.positionY})</span>
        </div>
        <div class="detail-row">
            <span class="detail-label">Type :</span>
            <span>${tile.typeTuile}</span>
        </div>
        <div class="detail-row">
            <span class="detail-label">Traversable :</span>
            <span>${tile.estTraversable ? "Oui" : "Non"}</span>
        </div>
        <div class="detail-row">
            <span class="detail-label">Découverte :</span>
            <span>${tile.decouvert ? "Oui" : "Non"}</span>
        </div>
    `;

    if (tile.monstre && tile.monstre.estVivant) {
        const monstre = tile.monstre;

        const titre = document.createElement("h3");
        titre.textContent = monstre.nom;

        const sprite = document.createElement("img");
        sprite.src = monstre.spriteUrl;
        sprite.alt = monstre.nom;
        sprite.width = 96;
        sprite.height = 96;

        const statistiques = [
            `Niveau : ${monstre.niveau}`,
            `PV : ${monstre.pv} / ${monstre.pvMax}`,
            `Force : ${monstre.force}`,
            `Défense : ${monstre.defense}`,
            `Expérience offerte : ${monstre.experienceDonnee}`
        ];

        const paragraphes = statistiques.map(texte => {
            const paragraphe = document.createElement("p");
            paragraphe.textContent = texte;
            return paragraphe;
        });

        details.append(
            document.createElement("hr"),
            titre,
            sprite,
            ...paragraphes
        );
    }
    panel.style.display = "block";
}

// Afficher les statistiques du personnage
function afficherPersonnage() {
    if (!personnage) return;

    let panel = document.getElementById("personnage-info");

    if (!panel) {
        panel = document.createElement("section");
        panel.id = "personnage-info";
        panel.className = "personnage-panel";

        const worldContent = document.getElementById("world-content");
        worldContent.parentElement.insertBefore(panel, worldContent);
    }

    const titre = document.createElement("h3");
    titre.textContent = personnage.nom;

    const lignes = [
        `Niveau : ${personnage.niveau}`,
        `PV : ${personnage.pointsVie} / ${personnage.pointsVieMax}`,
        `Force : ${personnage.force}`,
        `Défense : ${personnage.defense}`,
        `Position : (${currentOffset.x}, ${currentOffset.y})`
    ];

    const paragraphes = lignes.map(texte => {
        const paragraphe = document.createElement("p");
        paragraphe.textContent = texte;
        return paragraphe;
    });

    panel.replaceChildren(titre, ...paragraphes);
}

// Mise à jour des informations de carte
function updateUI() {
    const position = document.getElementById("current-position");
    const zone = document.getElementById("zone-coordinates");
    const tiles = document.getElementById("tiles-loaded");

    if (position) {
        position.textContent =
            `Position : (${currentOffset.x}, ${currentOffset.y})`;
    }

    if (zone) {
        zone.textContent =
            `Zone : (${currentOffset.x - 2}, ${currentOffset.y - 2}) → ` +
            `(${currentOffset.x + 2}, ${currentOffset.y + 2})`;
    }

    if (tiles) {
        tiles.textContent = worldData.length;
    }
}

function setLoadingState(loading) {
    isLoading = loading;
}

function setAPIStatus(status, text) {
    const element = document.getElementById("api-status");
    if (!element) return;

    element.className = `status-${status}`;
    element.textContent = text;
}

// Charger la carte si une session existe déjà
document.addEventListener("DOMContentLoaded", async () => {
    try {
        const response = await fetch(`${API_BASE_URL}/auth/me`, {
            credentials: "include"
        });

        if (response.ok) {
            if (typeof afficherJeu === "function") {
                afficherJeu();
            }

            await loadWorldArea();
        }
    } catch (error) {
        console.log("Aucune session active.");
    }
});

// Explorer une tuile
async function explorerTuile(x, y) {
    try {
        const response = await fetch(
            `${API_BASE_URL}/Personnage/explorer?x=${x}&y=${y}`,
            {
                method: "POST",
                credentials: "include"
            }
        );

        if (!response.ok) {
            throw new Error(await response.text());
        }

        const resultat = await response.json();

        console.log(resultat.message);

        // Actualiser la vision du personnage
        await loadWorldArea();

    } catch (error) {
        console.error("Erreur d'exploration :", error);
        alert("Exploration impossible : " + error.message);
    }
}

// Afficher le résultat du combat
function afficherResultatCombat(resultat) {
    let panel = document.getElementById("combat-result");

    if (!panel) {
        panel = document.createElement("section");
        panel.id = "combat-result";

        const worldContent = document.getElementById("world-content");

        worldContent.parentElement.insertBefore(panel, worldContent);
    }

    let message;

    switch (resultat.resultat) {
        case "Victoire":
            message = `Victoire ! +${resultat.experienceGagnee} XP.`;

            if (resultat.niveauAugmente) {
                message += ` Niveau ${resultat.niveauPersonnage} atteint !`;
            }

            break;

        case "Defaite":
            message = "Défaite ! Retour à votre ville de domicile.";
            break;

        case "Indecis":
            message = "Combat indécis. Vous pouvez attaquer de nouveau.";
            break;

        default:
            return;
    }

    const titre = document.createElement("h3");
    titre.textContent = message;

    const pvJoueur = document.createElement("p");
    pvJoueur.textContent = `Vos PV : ${resultat.pvPersonnage}`;

    const pvMonstre = document.createElement("p");
    pvMonstre.textContent = `PV du monstre : ${resultat.pvMonster}`;

    panel.className = `combat-result ${resultat.resultat.toLowerCase()}`;

    panel.replaceChildren(titre, pvJoueur, pvMonstre);
}

// Charger les statistiques du joueur dans le simulateur
function chargerStatistiquesJoueur() {
    if (!personnage) return;

    document.getElementById("sim-joueur-pv").value =
        personnage.pointsVie;

    document.getElementById("sim-joueur-force").value =
        personnage.force;

    document.getElementById("sim-joueur-defense").value =
        personnage.defense;
}

// Charger les statistiques du monstre sélectionné dans le simulateur
function chargerMonstreSelectionne() {
    const tuile = worldData.find(t =>
        t.positionX === selectedTile?.positionX &&
        t.positionY === selectedTile?.positionY
    );

    if (!tuile?.monstre || !tuile.monstre.estVivant) {
        document.getElementById("simulateur-resultat")
            .textContent = "Sélectionnez une tuile contenant un monstre vivant.";

        return;
    }

    const monstre = tuile.monstre;

    document.getElementById("sim-monstre-pv").value =
        monstre.pv;

    document.getElementById("sim-monstre-force").value =
        monstre.force;

    document.getElementById("sim-monstre-defense").value =
        monstre.defense;

    document.getElementById("simulateur-resultat")
        .textContent = "";
}

document.getElementById("charger-monstre")
    .addEventListener("click", chargerMonstreSelectionne);