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

export async function haalBestemmingOp() {
  const account = await haalAccountOp();

  if (account === null) {
    return "/";
  }

  const { isAdmin, isSpeler } = account;

  if (isAdmin && isSpeler) {
    throw new Error(
      "Dit account heeft zowel de rol Admin als Speler. Laat de rollen corrigeren."
    );
  }

  if (isAdmin) {
    return "/admin";
  }

  return isSpeler ? "/speler" : "/join";
}
export async function logUit() {
const antwoord = await fetch(apiUrl + "/auth/logout", {
method: "POST",
credentials: "include",
});

if (!antwoord.ok && antwoord.status !== 401) {
throw new Error("Uitloggen is mislukt. Probeer het opnieuw.");
}

sessionStorage.removeItem("gameChoices");
}// wat doet deze code 