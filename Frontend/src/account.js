export const apiUrl = "http://localhost:5104";

export async function haalBestemmingOp() {
    const antwoord = await fetch(apiUrl + "/auth/me", {
        credentials: "include",
        cache: "no-store",
    });

    if (antwoord.status === 401) {
        return "/";
    }

    if (!antwoord.ok) {
        throw new Error("Accountgegevens ophalen mislukt.");
    }

    const { isAdmin, isSpeler, teamId } = await antwoord.json();

    // Admin krijgt altijd voorrang
    if (isAdmin) {
        return "/admin";
    }

    // Speler moet bij een team horen
    if (isSpeler && teamId !== null && teamId !== undefined) {
        return "/speler";
    }

    // Account zonder team
    return "/join";
}