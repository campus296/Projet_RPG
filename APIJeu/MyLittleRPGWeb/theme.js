const boutonTheme = document.getElementById("changer-theme");
const themeSauvegarde = localStorage.getItem("theme");

appliquerTheme(themeSauvegarde === "dark" ? "dark" : "light");

function appliquerTheme(theme) {
    document.body.dataset.theme = theme;

    boutonTheme.textContent = theme === "dark"
        ? "☀️ Mode clair"
        : "🌙 Mode sombre";

    localStorage.setItem("theme", theme);
}

boutonTheme.addEventListener("click", () => {
    const themeActuel = document.body.dataset.theme;

    const nouveauTheme = themeActuel === "dark"
        ? "light"
        : "dark";

    appliquerTheme(nouveauTheme);
});