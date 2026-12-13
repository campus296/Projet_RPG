function calculerDegats(force, defense) {
    const facteurAleatoire = 0.8 + Math.random() * 0.45;

    const degats = (force - defense) * facteurAleatoire;

    return Math.max(1, Math.round(degats));
}

function simulerCombat(joueur, monstre) {
    let pvJoueur = joueur.pv;
    let pvMonstre = monstre.pv;
    let tours = 0;

    while (pvJoueur > 0 && pvMonstre > 0) {
        const degatsMonstre = calculerDegats(
            joueur.force,
            monstre.defense
        );

        const degatsJoueur = calculerDegats(
            monstre.force,
            joueur.defense
        );

        pvMonstre = Math.max(0, pvMonstre - degatsMonstre);
        pvJoueur = Math.max(0, pvJoueur - degatsJoueur);

        tours++;
    }

    return {
        victoire: pvMonstre <= 0,
        pvJoueur: pvJoueur,
        pvMonstre: pvMonstre,
        tours: tours
    };
}

function simulerPlusieursCombats(joueur, monstre) {
    const nombreSimulations = 1000;

    let victoires = 0;
    let defaites = 0;
    let totalTours = 0;

    for (let i = 0; i < nombreSimulations; i++) {
        const resultat = simulerCombat(joueur, monstre);

        if (resultat.victoire) {
            victoires++;
        } else {
            defaites++;
        }

        totalTours += resultat.tours;
    }

    return {
        victoires: victoires,
        defaites: defaites,
        chanceVictoire: victoires / nombreSimulations * 100,
        chanceDefaite: defaites / nombreSimulations * 100,
        moyenneTours: totalTours / nombreSimulations
    };
}

function lireStatistiques(prefixe) {
    return {
        pv: Number(document.getElementById(`${prefixe}-pv`).value),
        force: Number(document.getElementById(`${prefixe}-force`).value),
        defense: Number(document.getElementById(`${prefixe}-defense`).value)
    };
}

function statistiquesValides(stats) {
    return Number.isInteger(stats.pv)
        && Number.isInteger(stats.force)
        && Number.isInteger(stats.defense)
        && stats.pv > 0
        && stats.force >= 0
        && stats.defense >= 0;
}

function afficherResultatSimulation(resultat) {
    const panel = document.getElementById("simulateur-resultat");

    const statistiques = [
        `Chances de victoire : ${resultat.chanceVictoire.toFixed(1)} %`,
        `Chances de défaite : ${resultat.chanceDefaite.toFixed(1)} %`,
        `Victoires : ${resultat.victoires}`,
        `Défaites : ${resultat.defaites}`,
        `Nombre moyen de tours : ${resultat.moyenneTours.toFixed(1)}`
    ];

    const paragraphes = statistiques.map(texte => {
        const paragraphe = document.createElement("p");
        paragraphe.textContent = texte;
        return paragraphe;
    });

    panel.replaceChildren(...paragraphes);
}

const simulateur = document.getElementById("simulateur-combat");

document.getElementById("ouvrir-simulateur")
    .addEventListener("click", () => {
        simulateur.hidden = false;
    });

document.getElementById("fermer-simulateur")
    .addEventListener("click", () => {
        simulateur.hidden = true;
    });

document.getElementById("simulateur-form")
    .addEventListener("submit", event => {
        event.preventDefault();

        const joueur = lireStatistiques("sim-joueur");
        const monstre = lireStatistiques("sim-monstre");

        if (!statistiquesValides(joueur)
            || !statistiquesValides(monstre)) {

            document.getElementById("simulateur-resultat")
                .textContent = "Statistiques invalides.";

            return;
        }

        const resultat = simulerPlusieursCombats(joueur, monstre);

        afficherResultatSimulation(resultat);
    });