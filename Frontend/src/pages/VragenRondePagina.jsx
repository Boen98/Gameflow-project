import { useEffect, useState } from "react";
import { useNavigate } from "react-router";
import { apiUrl } from "../account";
import "./vragenronde.css";

export default function VragenRondePagina() {
    const navigate = useNavigate();

    const [ronde, setRonde] = useState(null);
    const [teamId, setTeamId] = useState(null);
    const [vragen, setVragen] = useState([]);
    const [antwoorden, setAntwoorden] = useState({});
    const [bezig, setBezig] = useState(true);
    const [opslaanBezig, setOpslaanBezig] = useState(false);
    const [afrondenBezig, setAfrondenBezig] = useState(false);
    const [foutmelding, setFoutmelding] = useState("");
    const [opslagFoutmelding, setOpslagFoutmelding] = useState("");
    const [opslagBericht, setOpslagBericht] = useState("");

    useEffect(() => {
        async function haalVragenOp() {
            try {
                const me = await fetch(apiUrl + "/auth/me", {
                    credentials: "include",
                });

                if (!me.ok) {
                    throw new Error("Accountgegevens ophalen mislukt.");
                }

                const account = await me.json();

                if (!account.teamId) {
                    throw new Error("Je zit nog niet in een team.");
                }

                setTeamId(account.teamId);

                const response = await fetch(
                    apiUrl + `/teams/${account.teamId}/ronde`,
                    {
                        credentials: "include",
                    }
                );

                if (!response.ok) {
                    const melding = await response.json().catch(() => null);

                    throw new Error(
                        typeof melding === "string"
                            ? melding
                            : "Vragen ophalen is mislukt."
                    );
                }

                const data = await response.json();

                setRonde(data);

                const vragenLijst = data.vragen ?? [];
                setVragen(vragenLijst);

                if (data.status !== "Open" || !data.rondeNummer) {
                    return;
                }

                // Begin met de minimumwaarde van iedere vraag.
                const beginAntwoorden = {};

                vragenLijst.forEach((vraag) => {
                    beginAntwoorden[vraag.id] = vraag.min;
                });

                // Haal eerder opgeslagen antwoorden op.
                const opgeslagenResponse = await fetch(
                    apiUrl +
                        `/teams/${account.teamId}/ronde/${data.rondeNummer}/antwoorden`,
                    {
                        credentials: "include",
                    }
                );

                if (!opgeslagenResponse.ok) {
                    throw new Error(
                        "Opgeslagen antwoorden ophalen mislukt."
                    );
                }

                const opgeslagenAntwoorden =
                    await opgeslagenResponse.json();

                // Vervang de beginwaarden door eerder opgeslagen waarden.
                opgeslagenAntwoorden.forEach((antwoord) => {
                    beginAntwoorden[antwoord.vraagId] = antwoord.waarde;
                });

                setAntwoorden(beginAntwoorden);
            } catch (error) {
                setFoutmelding(error.message);
            } finally {
                setBezig(false);
            }
        }

        haalVragenOp();
    }, []);

    function veranderAntwoord(vraagId, waarde) {
        setAntwoorden((vorigeAntwoorden) => ({
            ...vorigeAntwoorden,
            [vraagId]: waarde,
        }));

        setOpslagBericht("");
        setOpslagFoutmelding("");
    }

    async function slaAntwoordenOp() {
        if (!teamId || !ronde?.rondeNummer || vragen.length === 0) {
            return true;
        }

        setOpslaanBezig(true);
        setOpslagBericht("");
        setOpslagFoutmelding("");

        try {
            const response = await fetch(
                apiUrl +
                    `/teams/${teamId}/ronde/${ronde.rondeNummer}/antwoorden`,
                {
                    method: "POST",
                    credentials: "include",
                    headers: {
                        "Content-Type": "application/json",
                    },
                    body: JSON.stringify({
                        antwoorden: vragen.map((vraag) => ({
                            vraagId: vraag.id,
                            waarde: Number(
                                antwoorden[vraag.id] ?? vraag.min
                            ),
                        })),
                    }),
                }
            );

            if (!response.ok) {
                const melding = await response.json().catch(() => null);

                throw new Error(
                    typeof melding === "string"
                        ? melding
                        : "Antwoorden opslaan mislukt."
                );
            }

            setOpslagBericht("Je antwoorden zijn opgeslagen.");
            return true;
        } catch (error) {
            setOpslagFoutmelding(error.message);
            return false;
        } finally {
            setOpslaanBezig(false);
        }
    }

    async function terugNaarDashboard() {
        const opgeslagen = await slaAntwoordenOp();

        if (opgeslagen) {
            navigate("/speler");
        }
    }

    async function rondAf() {
        if (!teamId || !ronde?.rondeNummer) {
            return;
        }

        setAfrondenBezig(true);
        setOpslagBericht("");
        setOpslagFoutmelding("");

        // Sla eerst alle antwoorden op.
        const opgeslagen = await slaAntwoordenOp();

        if (!opgeslagen) {
            setAfrondenBezig(false);
            return;
        }

        try {
            const response = await fetch(
                apiUrl +
                    `/teams/${teamId}/ronde/${ronde.rondeNummer}/afronden`,
                {
                    method: "POST",
                    credentials: "include",
                }
            );

            if (!response.ok) {
                const melding = await response.text();
                let foutmelding = "Ronde afronden mislukt.";

                if (melding) {
                    try {
                        const data = JSON.parse(melding);

                        foutmelding =
                            typeof data === "string"
                                ? data
                                : data.detail || data.title || foutmelding;
                    } catch {
                        foutmelding = melding;
                    }
                }

                throw new Error(foutmelding);
            }

            navigate("/speler");
        } catch (error) {
            setOpslagFoutmelding(error.message);
        } finally {
            setAfrondenBezig(false);
        }
    }

    if (bezig) {
        return (
            <main className="vragenpagina">
                <button
                    type="button"
                    className="dashboard-terug-knop"
                    onClick={() => navigate("/speler")}
                >
                    ← Terug naar dashboard
                </button>

                <p>Vragen laden...</p>
            </main>
        );
    }

    if (foutmelding) {
        return (
            <main className="vragenpagina">
                <button
                    type="button"
                    className="dashboard-terug-knop"
                    onClick={() => navigate("/speler")}
                >
                    ← Terug naar dashboard
                </button>

                <p role="alert">{foutmelding}</p>
            </main>
        );
    }

    if (ronde?.status === "NogNietGestart") {
        return (
            <main className="vragenpagina">
                <button
                    type="button"
                    className="dashboard-terug-knop"
                    onClick={() => navigate("/speler")}
                >
                    ← Terug naar dashboard
                </button>

                <h1>Ronde {ronde.rondeNummer}</h1>

                <p>
                    Deze ronde start op{" "}
                    {new Date(ronde.startdatum).toLocaleString("nl-NL")}.
                </p>
            </main>
        );
    }

    if (ronde?.status === "Klaar") {
        return (
            <main className="vragenpagina">
                <button
                    type="button"
                    className="dashboard-terug-knop"
                    onClick={() => navigate("/speler")}
                >
                    ← Terug naar dashboard
                </button>

                <p>Alle rondes zijn gespeeld.</p>
            </main>
        );
    }

    return (
        <main className="vragenpagina">
            <button
                type="button"
                className="dashboard-terug-knop"
                onClick={terugNaarDashboard}
                disabled={opslaanBezig || afrondenBezig}
            >
                ← Terug naar dashboard
            </button>

            <h1>Ronde {ronde?.rondeNummer}</h1>

            <p className="vragen-omschrijving">
                Maak de keuzes voor jouw restaurant.
                Verplaats de sliders om jouw antwoorden in te stellen.
            </p>

            <div className="vragenformulier">
                {vragen.length === 0 ? (
                    <p>
                        Er zijn nog geen vragen beschikbaar voor deze ronde.
                    </p>
                ) : (
                    vragen.map((vraag, index) => (
                        <section className="vraagkaart" key={vraag.id}>
                            <h2>Vraag {index + 1}</h2>

                            <p className="vraag-categorie">
                                {vraag.categorie}
                            </p>

                            <p>{vraag.tekst}</p>

                            <label htmlFor={`vraag-${vraag.id}`}>
                                Jouw keuze
                            </label>

                            <strong className="gekozen-waarde">
                                {Number(
                                    antwoorden[vraag.id] ?? vraag.min
                                ).toLocaleString("nl-NL", {
                                    maximumFractionDigits: 2,
                                })}
                            </strong>

                            <input
                                id={`vraag-${vraag.id}`}
                                type="range"
                                min={vraag.min}
                                max={vraag.max}
                                step="0.01"
                                value={antwoorden[vraag.id] ?? vraag.min}
                                onChange={(event) =>
                                    veranderAntwoord(
                                        vraag.id,
                                        Number(event.target.value)
                                    )
                                }
                            />

                            <div className="slider-grenzen">
                                <small>Min: {vraag.min}</small>
                                <small>Max: {vraag.max}</small>
                            </div>
                        </section>
                    ))
                )}

                {opslagBericht && (
                    <p role="status">{opslagBericht}</p>
                )}

                {opslagFoutmelding && (
                    <p role="alert">{opslagFoutmelding}</p>
                )}

                {vragen.length > 0 && (
                    <>
                        <button
                            type="button"
                            className="doorgaan-knop"
                            onClick={slaAntwoordenOp}
                            disabled={opslaanBezig || afrondenBezig}
                        >
                            {opslaanBezig
                                ? "Antwoorden opslaan..."
                                : "Antwoorden opslaan"}
                        </button>

                        <button
                            type="button"
                            className="doorgaan-knop"
                            onClick={rondAf}
                            disabled={opslaanBezig || afrondenBezig}
                        >
                            {afrondenBezig
                                ? "Ronde afronden..."
                                : "Ronde afronden"}
                        </button>
                    </>
                )}
            </div>
        </main>
    );
}