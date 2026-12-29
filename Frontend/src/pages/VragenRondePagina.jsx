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
    const [gewijzigdeVragen, setGewijzigdeVragen] = useState([]);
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

                // Begin met een lege lijst.
                // Vragen zijn standaard onbeantwoord.
                const beginAntwoorden = {};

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

                // Vul alleen vragen in waarvoor een antwoord bestaat.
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

        setGewijzigdeVragen((vorigeVragen) =>
            vorigeVragen.includes(vraagId)
                ? vorigeVragen
                : [...vorigeVragen, vraagId]
        );

        setOpslagBericht("");
        setOpslagFoutmelding("");
    }

    // Verwijder een antwoord zodat de vraag weer onbeantwoord is.
    function verwijderAntwoord(vraagId) {
        setAntwoorden((vorigeAntwoorden) => {
            const nieuweAntwoorden = { ...vorigeAntwoorden };
            delete nieuweAntwoorden[vraagId];
            return nieuweAntwoorden;
        });

        setGewijzigdeVragen((vorigeVragen) =>
            vorigeVragen.includes(vraagId)
                ? vorigeVragen
                : [...vorigeVragen, vraagId]
        );

        setOpslagBericht("");
        setOpslagFoutmelding("");
    }

async function slaAntwoordenOp() {
        if (!teamId || !ronde?.rondeNummer || vragen.length === 0) {
            return true;
        }

        // Zoek alleen vragen die daadwerkelijk gewijzigd zijn.
        const gewijzigdeAntwoorden = vragen.filter((vraag) =>
            gewijzigdeVragen.includes(vraag.id)
        );

        // Niets gewijzigd? Dan hoeven we niets naar de API te sturen.
        if (gewijzigdeAntwoorden.length === 0) {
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
                        antwoorden: gewijzigdeAntwoorden.map((vraag) => ({
                            vraagId: vraag.id,
                            waarde:
                                antwoorden[vraag.id] === undefined
                                    ? null
                                    : Number(antwoorden[vraag.id]),
                        })),
                    }),
                }
            );

            if (!response.ok) {
                const melding = await response.text();

                throw new Error(
                    melding || "Antwoorden opslaan mislukt."
                );
            }

            // Verwijder alleen de succesvol opgeslagen wijzigingen.
            const opgeslagenVraagIds = gewijzigdeAntwoorden.map(
                (vraag) => vraag.id
            );

            setGewijzigdeVragen((vorigeVragen) =>
                vorigeVragen.filter(
                    (id) => !opgeslagenVraagIds.includes(id)
                )
            );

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

        // Sla eerst de ingevulde en lege antwoorden op.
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

    if (ronde?.status === "Afgesloten") {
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
                    Deze ronde is afgesloten door de Game Master.
                    Je kunt geen antwoorden meer aanpassen of indienen.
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
                Je hoeft niet iedere vraag te beantwoorden.
            </p>

            <div className="vragenformulier">
                {vragen.length === 0 ? (
                    <p>
                        Er zijn nog geen vragen beschikbaar voor deze ronde.
                    </p>
                ) : (
                    vragen.map((vraag, index) => {
                        const isMenuprijs =
                            vraag.beslissing === "Menuprijs";

                        const isPersoneel =
                            vraag.beslissing === "Personeel";

                        const isIngevuld =
                            antwoorden[vraag.id] !== undefined;

                        return (
                            <section className="vraagkaart" key={vraag.id}>
                                <h2>Vraag {index + 1}</h2>

                                <p className="vraag-categorie">
                                    {vraag.categorie}
                                </p>

                                <p>{vraag.tekst}</p>

                                {isMenuprijs ? (
                                    <>
                                        <label>Jouw keuze</label>

                                        {vraag.menuprijsOpties?.length > 0 ? (
                                            <div className="menuprijs-opties">
                                                {vraag.menuprijsOpties.map(
                                                    (prijs, prijsIndex) => (
                                                        <label
                                                            className={`menuprijs-optie ${
                                                                isIngevuld &&
                                                                Number(antwoorden[vraag.id]) ===
                                                                    Number(prijs)
                                                                    ? "menuprijs-optie-geselecteerd"
                                                                    : ""
                                                            }`}
                                                            key={prijsIndex}
                                                        >
                                                            <input
                                                                type="radio"
                                                                name={`vraag-${vraag.id}`}
                                                                value={prijs}
                                                                checked={
                                                                    isIngevuld &&
                                                                    Number(antwoorden[vraag.id]) ===
                                                                        Number(prijs)
                                                                }
                                                                onChange={() =>
                                                                    veranderAntwoord(
                                                                        vraag.id,
                                                                        Number(prijs)
                                                                    )
                                                                }
                                                                disabled={
                                                                    opslaanBezig ||
                                                                    afrondenBezig
                                                                }
                                                            />

                                                            <span>
                                                                {Number(
                                                                    prijs
                                                                ).toLocaleString(
                                                                    "nl-NL",
                                                                    {
                                                                        style: "currency",
                                                                        currency: "EUR",
                                                                    }
                                                                )}
                                                            </span>
                                                        </label>
                                                    )
                                                )}
                                            </div>
                                        ) : (
                                            <p>
                                                Menuprijsopties zijn niet beschikbaar.
                                            </p>
                                        )}

                                        {!isIngevuld && (
                                            <p className="vraag-onbeantwoord">
                                                Nog geen antwoord gekozen.
                                            </p>
                                        )}
                                    </>
                                ) : isIngevuld ? (
                                    <>
                                        <label htmlFor={`vraag-${vraag.id}`}>
                                            Jouw keuze
                                        </label>

                                        <strong className="gekozen-waarde">
                                            {Number(
                                                antwoorden[vraag.id]
                                            ).toLocaleString("nl-NL", {
                                                maximumFractionDigits: isPersoneel
                                                    ? 0
                                                    : 2,
                                            })}
                                        </strong>

                                        <input
                                            id={`vraag-${vraag.id}`}
                                            type="range"
                                            min={vraag.min}
                                            max={vraag.max}
                                            step={
                                                isPersoneel ? "1" : "0.01"
                                            }
                                            value={antwoorden[vraag.id]}
                                            onChange={(event) =>
                                                veranderAntwoord(
                                                    vraag.id,
                                                    Number(event.target.value)
                                                )
                                            }
                                            disabled={
                                                opslaanBezig || afrondenBezig
                                            }
                                        />

                                        <div className="slider-grenzen">
                                            <small>Min: {vraag.min}</small>
                                            <small>Max: {vraag.max}</small>
                                        </div>
                                    </>
                                ) : (
                                    <div className="vraag-onbeantwoord">
                                        <p>Nog geen antwoord gekozen.</p>

                                        <button
                                            type="button"
                                            className="doorgaan-knop"
                                            onClick={() =>
                                                veranderAntwoord(
                                                    vraag.id,
                                                    vraag.min
                                                )
                                            }
                                            disabled={
                                                opslaanBezig || afrondenBezig
                                            }
                                        >
                                            Vraag beantwoorden
                                        </button>
                                    </div>
                                )}

                                {isIngevuld && (
                                    <button
                                        type="button"
                                        className="antwoord-wissen-knop"
                                        onClick={() =>
                                            verwijderAntwoord(vraag.id)
                                        }
                                        disabled={
                                            opslaanBezig || afrondenBezig
                                        }
                                    >
                                        Antwoord wissen
                                    </button>
                                )}
                            </section>
                        );
                    })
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