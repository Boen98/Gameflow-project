import "./gamesessie.css";
import { useState } from "react";
import { apiUrl } from "../account";

export default function GameSessieAanmakenPagina() {
    const [aantalRondes, setAantalRondes] = useState(5);
    const [gestart, setGestart] = useState(false);
    const [foutmelding, setFoutmelding] = useState("");
    const [sessie, setSessie] = useState(null);
    const [bezig, setBezig] = useState(false);
    const gamesessieId = sessie?.id;
    const wachtOpStart = gamesessieId != null && !gestart;

    async function maakGameSessie(event) {
        event.preventDefault();
        if (bezig || wachtOpStart) return;

        setFoutmelding("");
        setSessie(null);
        setGestart(false);
        setBezig(true);

        const formulier = new FormData(event.currentTarget);

        try {
            const startdatums = formulier
                .getAll("startdatum")
                .map(datum => new Date(datum).toISOString());

            const gegevens = {
                startSituatieTijdInMinuten: Number(
                    formulier.get("startSituatieTijd")
                ),
                aantalIngesteldeRondes: aantalRondes,
                tijdVoorRondesInMinuten: Number(
                    formulier.get("tijdVoorRondes")
                ),
                ingesteldeAantalTeams: Number(
                    formulier.get("aantalTeams")
                ),
                ingesteldeAantalSpelersPerTeam: Number(
                    formulier.get("aantalSpelers")
                ),
                startdatums,
                eventfactoren: formulier.getAll("eventfactor").map(Number)
            };

            const antwoord = await fetch(apiUrl + "/gamesessies", {
                method: "POST",
                credentials: "include",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(gegevens)
            });

            if (!antwoord.ok) {
                const fout = await antwoord.json().catch(() => null);

                setFoutmelding(
                    fout?.message ||
                    Object.values(fout?.errors ?? {}).flat().join(" ") ||
                    "De gamesessie kon niet worden aangemaakt."
                );

                return;
            }
            // Dezelfde sessie levert de teamcodes en het id voor de startactie.
            setSessie(await antwoord.json());
        } catch (fout) {
            if (fout instanceof RangeError) {
                setFoutmelding("Een van de startdatums is ongeldig.");
            } else {
                setFoutmelding("Verbinding met de server mislukt.");
            }
        } finally {
            setBezig(false);
        }
    }

    async function startGameSessie() {
        if (!wachtOpStart || bezig) return;
        setFoutmelding("");
        setBezig(true);

        try {
            const antwoord = await fetch(apiUrl + `/gamesessies/${gamesessieId}/start`, {
                method: "POST",
                credentials: "include"
            });

            if (!antwoord.ok) {
                const fout = await antwoord.json().catch(() => null);
                setFoutmelding(typeof fout === "string" ? fout : "De gamesessie kon niet worden gestart.");
                return;
            }
            setGestart(true);
        } catch {
            setFoutmelding("Verbinding met de server mislukt.");
        } finally {
            setBezig(false);
        }
    }

    return (
        <main className="gamesessie-pagina">
            <h1>Gamesessie aanmaken</h1>

            <form
                className="gamesessie-formulier"
                onSubmit={maakGameSessie}
            >
                <div>
                    <label htmlFor="startSituatieTijd">
                        Startsituatietijd (minuten)
                    </label>

                    <input
                        id="startSituatieTijd"
                        name="startSituatieTijd"
                        type="number"
                        min="0"
                        max="60"
                        defaultValue="10"
                        required
                    />
                </div>

                <div>
                    <label htmlFor="aantalRondes">
                        Aantal rondes
                    </label>

                    <select
                        id="aantalRondes"
                        value={aantalRondes}
                        onChange={event =>
                            setAantalRondes(Number(event.target.value))
                        }
                    >
                        <option value="1">1</option>
                        <option value="2">2</option>
                        <option value="3">3</option>
                        <option value="4">4</option>
                        <option value="5">5 (volledig spel)</option>
                    </select>
                    <p>Een sessie met minder dan vijf rondes is een oefensessie.</p>
                </div>

                <div>
                    <label htmlFor="tijdVoorRondes">
                        Tijd per ronde (minuten)
                    </label>

                    <input
                        id="tijdVoorRondes"
                        name="tijdVoorRondes"
                        type="number"
                        min="0"
                        max="60"
                        defaultValue="30"
                        required
                    />
                </div>

                <div>
                    <label htmlFor="aantalTeams">
                        Aantal teams
                    </label>

                    <input
                        id="aantalTeams"
                        name="aantalTeams"
                        type="number"
                        min="1"
                        defaultValue="2"
                        required
                    />
                </div>

                <div>
                    <label htmlFor="aantalSpelers">
                        Aantal spelers per team
                    </label>

                    <input
                        id="aantalSpelers"
                        name="aantalSpelers"
                        type="number"
                        min="1"
                        defaultValue="3"
                        required
                    />
                </div>

                <h2>Startmomenten per ronde</h2>

                {Array.from({ length: aantalRondes }, (_, index) => (
                    <div
                        key={index}
                        className="ronde-instellingen"
                    >
                        <label htmlFor={`ronde-${index + 1}`}>
                            Startmoment ronde {index + 1}
                        </label>

                        <input
                            id={`ronde-${index + 1}`}
                            name="startdatum"
                            type="datetime-local"
                            required
                        />
                        <label htmlFor={`eventfactor-${index + 1}`}>Marktevent</label>
                        <select id={`eventfactor-${index + 1}`} name="eventfactor" defaultValue="1">
                            <option value="1">Normale vraag</option>
                            <option value="1.1">Extra drukte (+10% vraag)</option>
                            <option value="0.9">Rustige markt (−10% vraag)</option>
                        </select>
                    </div>
                ))}

                <button type="submit" disabled={bezig || wachtOpStart}>
                    {bezig && !wachtOpStart ? "Gamesessie aanmaken…" : "Gamesessie aanmaken"}
                </button>

                {foutmelding && (
                    <p className="foutmelding" role="alert">
                        {foutmelding}
                    </p>
                )}

                {sessie && (
                    <section className="succesmelding" role="status">
                        <h2>Gamesessie {sessie.id}</h2>
                        <p>Deel het sessienummer en de bijbehorende teamcode met de spelers.</p>
                        <ul>
                            {sessie.teams.map(team => <li key={team.teamcode}>{team.naam} · <strong>{team.teamcode}</strong></li>)}
                        </ul>
                    </section>
                )}

                {/* Alleen de weergave wordt gesloten. De aangemaakte sessie blijft bestaan. */}
                {wachtOpStart && (
                    <button type="button" disabled={bezig} onClick={() => setSessie(null)}>
                        Terug naar aanmaken
                    </button>
                )}
            </form>

            {wachtOpStart && (
                <div className="GameSessie-start">
                    <p>Gamesessie voor de teams: <strong>{gamesessieId}</strong></p>
                    <button type="button" disabled={bezig} onClick={startGameSessie}>
                        {bezig ? "Gamesessie starten…" : "Gamesessie starten"}
                    </button>
                </div>
            )}
            {gestart && <p className="succesmelding-start" role="status">De gamesessie is gestart.</p>}
        </main>
    );
}
