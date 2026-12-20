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



async function rechercherMesQuetes() 
{
    const message = document.getElementById("messageQuetes")
    message.textContent = "";
    message.className = "";
    try{
        
        const quetes = await apiRequest(`/Quete/me/quetes`);
        
        afficherMesQuetes(quetes);
        if (quetes.length === 0) {
            message.textContent = "Vous ne possédez aucune quête.";
            return;
        }
        message.textContent = "Quete affichés avec succès !";
        message.className = "succes";
    }
    catch (error){
        message.textContent=error.message;
        message.className = "erreur";
    }
    
}

document.getElementById("btnMesQuetes").addEventListener("click", rechercherMesQuetes);


function afficherMesQuetes(quetes){
    const resultats = document.getElementById("resultatsQuetes");

    resultats.innerHTML="";

    quetes.forEach(quete => {
        const ligne = document.createElement("tr")

        const celluleId = document.createElement("td");
        celluleId.textContent = quete.idQuete;

        const celluleNom = document.createElement("td");
        celluleNom.textContent = quete.nom;
        
        const celluleDescription = document.createElement("td");
        celluleDescription.textContent = quete.description;

        const celluleExperienceRecompense = document.createElement("td");
        celluleExperienceRecompense.textContent = quete.experienceRecompense;

        const celluleNiveauMinimum = document.createElement("td");
        celluleNiveauMinimum.textContent = quete.niveauMinimum;

        const celluleAction = document.createElement("td");
        const bouton = document.createElement("button");

        bouton.textContent = "Retirer";
        bouton.className = "btnSupprimer";

        bouton.addEventListener("click", () => {
            retirerMaQuete(quete.idQuete);
        });


        ligne.appendChild(celluleId)
        ligne.appendChild(celluleNom);
        ligne.appendChild(celluleDescription);
        ligne.appendChild(celluleExperienceRecompense)
        ligne.appendChild(celluleNiveauMinimum)
        ligne.appendChild(celluleAction);
        celluleAction.appendChild(bouton);

        resultats.appendChild(ligne);
    })
}

async function creerQuete(event) {
    event.preventDefault();

    const message= document.getElementById("messageCreation")
    message.textContent = "";
    message.className = "";

    try {
        const quete = {
            nom: document.getElementById("nom").value,
            description: document.getElementById("description").value,
            experienceRecompense: Number(document.getElementById("experienceRecompense").value),
            niveauMinimum: Number(document.getElementById("niveauMinimum").value)
        };

        const resultat = await apiRequest("/Quete", {

            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(quete)
        });
        message.textContent = "Quête créée avec succès !";
        message.className = "succes";
        document.getElementById("formQuete").reset();
        console.log(resultat)
    }
    catch(error){
        message.textContent = error.message;
        message.className = "erreur";
    }
    
}

document.getElementById("formQuete").addEventListener("submit", creerQuete);


async function retirerMaQuete(queteId) {
    const message = document.getElementById("messageQuetes");

    message.textContent = "";
    message.className = "";

    if (!confirm("Voulez-vous vraiment retirer cette quête ?")) {
        return;
    }

    try {
        const personnage = await apiRequest("/Personnage/me");
        const personnageId = personnage.idPersonnage;

        await apiRequest(`/Quete/${queteId}/quetes/${personnageId}`, {
            method: "DELETE"
        });

        await rechercherMesQuetes();

        message.textContent = "Quête retirée avec succès !";
        message.className = "succes";
    }
    catch (error) {
        message.textContent = error.message;
        message.className = "erreur";
    }
}

