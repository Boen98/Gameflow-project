export const apiUrl = "http://localhost:5104";

export async function haalAccountOp() {
    const antwoord = await fetch(apiUrl + "/auth/me", {
        credentials: "include",
        cache: "no-store",
    });

    if (antwoord.status === 401) {
        return null;
    }

    if (!antwoord.ok) {
        throw new Error("Accountgegevens ophalen mislukt.");
    }

    return antwoord.json();
}

export function bepaalBestemming(account) {
    if (account === null) {
        return "/";
    }

    if (account.isAdmin) {
        return "/admin";
    }

    if (account.isSpeler && account.teamId != null) {
        return "/speler";
    }

    return "/join";
}

export async function haalBestemmingOp() {
    const account = await haalAccountOp();
    return bepaalBestemming(account);
}

export async function logUit() {
    const response = await fetch(apiUrl + "/auth/logout", {
        method: "POST",
        credentials: "include",
    });

    if (!response.ok) {
        throw new Error("Uitloggen is mislukt.");
    }
}