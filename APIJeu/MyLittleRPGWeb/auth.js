//const AUTH_API_URL = "http://localhost:5143/api";
const AUTH_API_URL = "https://localhost:7156/api";

const authSection = document.getElementById("auth-section");
const gameSection = document.getElementById("game-section");
const authMessage = document.getElementById("auth-message");

function afficherJeu() {
    authSection.hidden = true;
    gameSection.hidden = false;
}

async function envoyerAuth(endpoint, donnees) {
    const response = await fetch(`${AUTH_API_URL}/auth/${endpoint}`, {
        method: "POST",
        credentials: "include",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(donnees)
    });

    if (!response.ok) {
        if (response.status === 401) {
            throw new Error("Courriel ou mot de passe incorrect.");
        }

        const contenu = await response.text();
        let erreur;

        try {
            erreur = JSON.parse(contenu);
        } catch {
            throw new Error(contenu || "Erreur d'authentification.");
        }

        if (erreur.errors) {
            throw new Error(
                Object.values(erreur.errors).flat().join("\n")
            );
        }

        throw new Error(
            erreur.message || erreur.title || "Erreur d'authentification."
        );
    }

    return response.json();
}

document.getElementById("login-form").addEventListener("submit",
    async (event) => {
        event.preventDefault();

        try {
            await envoyerAuth("login", {
                email: document.getElementById("login-email").value,
                motDePasse: document.getElementById("login-password").value
            });

            authMessage.textContent = "";
            afficherJeu();
            await loadWorldArea();

        } catch (erreur) {
            authMessage.textContent = erreur.message;
        }
    }
);

document.getElementById("register-form").addEventListener("submit",
    async (event) => {
        event.preventDefault();

        try {
            await envoyerAuth("register", {
                pseudo: document.getElementById("register-pseudo").value,
                email: document.getElementById("register-email").value,
                motDePasse: document.getElementById("register-password").value
            });

            authMessage.textContent =
                "Compte créé ! Tu peux maintenant te connecter.";

        } catch (erreur) {
            authMessage.textContent = erreur.message;
        }
    }
);


async function deconnecter() {
    const bouton = document.getElementById("logout-button");
    bouton.disabled = true;

    try {
        const response = await fetch(`${AUTH_API_URL}/auth/logout`, {
            method: "POST",
            credentials: "include"
        });

        if (!response.ok) {
            throw new Error("La déconnexion a échoué.");
        }

        // Masquer le jeu et afficher la connexion
        gameSection.hidden = true;
        authSection.hidden = false;

        // Effacer les informations de l'ancien personnage
        if (typeof personnage !== "undefined") {
            personnage = null;
        }

        if (typeof worldData !== "undefined") {
            worldData = [];
        }

        document.getElementById("login-form").reset();
        authMessage.textContent = "Vous êtes déconnecté.";

    } catch (erreur) {
        console.error("Erreur de déconnexion :", erreur);
        alert(erreur.message);
    } finally {
        bouton.disabled = false;
    }
}

document.addEventListener("DOMContentLoaded", () => {
    const bouton = document.getElementById("logout-button");

    if (!bouton) {
        console.error("Bouton de déconnexion introuvable !");
        return;
    }

    bouton.addEventListener("click", () => {
        console.log("Bouton de déconnexion cliqué !");
        deconnecter();
    });
});