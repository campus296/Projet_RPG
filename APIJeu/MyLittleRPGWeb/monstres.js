const API_URL = "https://localhost:7156/api"


// Effectuer une requête authentifiée
async function apiRequest(url, options = {}) {
    const response = await fetch(`${API_URL}${url}`, {
        ...options,
        credentials: "include"
    });

    if (!response.ok) {
        const message = await response.text();
        throw new Error(message || `Erreur HTTP ${response.status}`);
    }

    if (response.status === 204) {
    return null;
    }

    return response.json();
}

async function rechercherMonstres() 
{
    try{

        const forceMin = document.getElementById("forceMin").value;
        
        const monstres = await apiRequest(`/Monster/statistiques-combat?forceMin=${forceMin}`);
        
        afficherMonstres(monstres);
    }
    catch (error){
        console.log(error.message);
    }
    
}

document.getElementById("btnRechercher").addEventListener("click", rechercherMonstres);

function afficherMonstres(monstres){
    const resultats = document.getElementById("resultats");

    resultats.innerHTML="";

    monstres.forEach(monstre => {
        const ligne = document.createElement("tr")

        const celluleId = document.createElement("td");
        celluleId.textContent = monstre.id;

        const celluleNom = document.createElement("td");
        celluleNom.textContent = monstre.nom;

        const cellulePv = document.createElement("td");
        cellulePv.textContent = monstre.pointsVie;

        const celluleForce = document.createElement("td");
        celluleForce.textContent = monstre.force;

        const celluleDefense = document.createElement("td");
        celluleDefense.textContent = monstre.defense;

        ligne.appendChild(celluleId)
        ligne.appendChild(celluleNom);
        ligne.appendChild(cellulePv);
        ligne.appendChild(celluleForce);
        ligne.appendChild(celluleDefense);

        resultats.appendChild(ligne);
    })
}

async function creerCompetence(event) {
    event.preventDefault();

    const message= document.getElementById("messageCompetence")
    message.textContent = "";
    message.className = "";

    try {
        const competence = {
            nom: document.getElementById("nom").value,
            description: document.getElementById("description").value,
            coutMana: Number(document.getElementById("coutMana").value)
        };

        const resultat = await apiRequest("/Competence", {

            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(competence)
        });
        message.textContent = "Compétence créée avec succès !";
        message.className = "succes";
        document.getElementById("formCompetence").reset();
        console.log(resultat)
    }
    catch(error){
        message.textContent = error.message;
        message.className = "erreur";
    }
    
}

document.getElementById("formCompetence").addEventListener("submit", creerCompetence);

async function modifierCompetence(event) {
    event.preventDefault();

    const id = Number(document.getElementById("modifId").value);

    const message = document.getElementById("messageModification")
    message.textContent = "";
    message.className = "";

    try{
        const competence = {
            nom: document.getElementById("modifNom").value,
            description: document.getElementById("modifDescription").value,
            coutMana: Number(document.getElementById("modifCoutMana").value)
        };

        await apiRequest(`/Competence/${id}`, {

            method: "PUT",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(competence)
        });
        message.textContent = "Compétence modifié avec succès !";
        message.className = "succes";
        document.getElementById("formModificationCompetence").reset();
    }
    catch(error){
        message.textContent = error.message;
        message.className = "erreur";
    }
}

document.getElementById("formModificationCompetence").addEventListener("submit", modifierCompetence);

async function supprimerCompetence(event) {
    event.preventDefault();

    const personnageId = Number(document.getElementById("personnageId").value);
    const competenceId = Number(document.getElementById("competenceId").value);

    const message = document.getElementById("messageRetrait")
    message.textContent = "";
    message.className = "";

    if (!confirm("Voulez-vous vraiment retirer cette compétence ?")) {
        return;
    }
    try{

        await apiRequest(`/Competence/${personnageId}/competences/${competenceId}`, {

            method: "DELETE"
        });
        message.textContent = "Compétence supprimé avec succès !";
        message.className = "succes";
        document.getElementById("formRetraitCompetence").reset();
    }
    catch(error){
        message.textContent = error.message;
        message.className = "erreur";
    }
}

document.getElementById("formRetraitCompetence").addEventListener("submit", supprimerCompetence);

async function rechercherMesCompetences() 
{
    const message = document.getElementById("messageMesCompetences")
    message.textContent = "";
    message.className = "";
    try{
        
        const competences = await apiRequest(`/Competence/me/competences`);
        
        afficherMesCompetences(competences);
        message.textContent = "Compétence affichés avec succès !";
        message.className = "succes";
    }
    catch (error){
        message.textContent=error.message;
        message.className = "erreur";
    }
    
}

document.getElementById("btnMesCompetences").addEventListener("click", rechercherMesCompetences);

function afficherMesCompetences(competences){
    const resultats = document.getElementById("resultatsCompetences");

    resultats.innerHTML="";

    competences.forEach(competence => {
        const ligne = document.createElement("tr")

        const celluleId = document.createElement("td");
        celluleId.textContent = competence.idCompetence;

        const celluleNom = document.createElement("td");
        celluleNom.textContent = competence.nom;
        
        const celluleCoutMana = document.createElement("td");
        celluleCoutMana.textContent = competence.coutMana;

        const celluleAction = document.createElement("td");
        const bouton = document.createElement("button");

        bouton.textContent = "Retirer";
        bouton.className = "btnSupprimer";

        bouton.addEventListener("click", () => {
            retirerMaCompetence(competence.idCompetence);
        });


        ligne.appendChild(celluleId)
        ligne.appendChild(celluleNom);
        ligne.appendChild(celluleCoutMana);
        ligne.appendChild(celluleAction)
        celluleAction.appendChild(bouton);

        resultats.appendChild(ligne);
    })
}

async function retirerMaCompetence(competenceId) {
    const message = document.getElementById("messageMesCompetences");

    message.textContent = "";
    message.className = "";

    if (!confirm("Voulez-vous vraiment retirer cette compétence ?")) {
        return;
    }

    try {
        const personnage = await apiRequest("/Personnage/me");
        const personnageId = personnage.idPersonnage;

        await apiRequest(`/Competence/${personnageId}/competences/${competenceId}`, {
            method: "DELETE"
        });

        await rechercherMesCompetences();

        message.textContent = "Compétence retirée avec succès !";
        message.className = "succes";
    }
    catch (error) {
        message.textContent = error.message;
        message.className = "erreur";
    }
}

