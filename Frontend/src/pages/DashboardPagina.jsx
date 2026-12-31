import { useNavigate } from "react-router";
import { useEffect, useState } from "react";
import { apiUrl } from "../account";
import "./dashboard.css";

const kpis = [
    { naam: "Cash / Saldo", omschrijving: "Financiële positie" },
    { naam: "Bezoekers", omschrijving: "Aantal restaurantbezoekers" },
    { naam: "Klanttevredenheid", omschrijving: "Tevredenheid van klanten" },
    { naam: "Hygiënescore", omschrijving: "Hygiëne in het restaurant" },
    { naam: "Stressscore", omschrijving: "Werkdruk binnen het team" },
    { naam: "Menu-balans", omschrijving: "Balans van het menu" },
    { naam: "Strategische samenhang", omschrijving: "Samenhang van de keuzes" },
    { naam: "Voedselverspilling", omschrijving: "Verspilling in het restaurant" },
];

async function leesFoutmelding(response, standaardMelding) {
    const tekst = await response.text();

    if (!tekst) {
        return standaardMelding;
    }

    try {
        const data = JSON.parse(tekst);

        if (typeof data === "string") {
            return data;
        }

        return data.message || data.detail || data.title || standaardMelding;
    } catch {
        return tekst;
    }
}

export default function DashboardPagina() {
    const navigate = useNavigate();

    const [teamId, setTeamId] = useState(null);
    const [teamData, setTeamData] = useState(null);
    const [rondeData, setRondeData] = useState(null);

    const [bezig, setBezig] = useState(true);
    const [actieBezig, setActieBezig] = useState(false);
    const [foutmelding, setFoutmelding] = useState("");

    // Teamgegevens en voortgang ophalen.
    useEffect(() => {
        async function haalDashboardOp() {
            try {
                const accountResponse = await fetch(apiUrl + "/auth/me", {
                    credentials: "include",
                    cache: "no-store",
                });

                if (!accountResponse.ok) {
                    throw new Error("Accountgegevens ophalen mislukt.");
                }

                const account = await accountResponse.json();

                if (!account.teamId) {
                    throw new Error("Je zit momenteel niet in een team.");
                }

                setTeamId(account.teamId);

                // Haal de gegevens van het team op.
                const teamResponse = await fetch(
                    `${apiUrl}/teams/${account.teamId}`,
                    {
                        credentials: "include",
                        cache: "no-store",
                    }
                );

                if (!teamResponse.ok) {
                    throw new Error(
                        await leesFoutmelding(
                            teamResponse,
                            "Teamgegevens ophalen mislukt."
                        )
                    );
                }

                const team = await teamResponse.json();
                setTeamData(team);

                const gamesessieGestart =
                    String(team.gameStatus).toLowerCase() === "gestart";

                const startsituatieAfgerond =
                    team.restauranttypeId !== null &&
                    team.restauranttypeId !== undefined;

                // Zolang de gamesessie of startsituatie niet klaar is,
                // hoeven we de huidige ronde nog niet op te halen.
                if (!gamesessieGestart || !startsituatieAfgerond) {
                    return;
                }

                // Haal de huidige ronde en teamvoortgang op.
                const rondeResponse = await fetch(
                    `${apiUrl}/teams/${account.teamId}/ronde`,
                    {
                        credentials: "include",
                        cache: "no-store",
                    }
                );

                if (!rondeResponse.ok) {
                    throw new Error(
                        await leesFoutmelding(
                            rondeResponse,
                            "Voortgang ophalen mislukt."
                        )
                    );
                }

                const ronde = await rondeResponse.json();
                setRondeData(ronde);
            } catch (error) {
                setFoutmelding(error.message);
            } finally {
                setBezig(false);
            }
        }

        haalDashboardOp();
    }, []);

    // Uitloggen.
    async function uitloggen() {
        setActieBezig(true);
        setFoutmelding("");

        try {
            const response = await fetch(apiUrl + "/auth/logout", {
                method: "POST",
                credentials: "include",
            });

            if (!response.ok) {
                throw new Error("Uitloggen is mislukt.");
            }

            navigate("/", { replace: true });
        } catch (error) {
            setFoutmelding(error.message);
        } finally {
            setActieBezig(false);
        }
    }

    // Gamesessie verlaten.
    async function gamesessieVerlaten() {
        if (teamId === null || teamId === undefined) {
            setFoutmelding("Je zit momenteel niet in een team.");
            return;
        }

        const bevestiging = window.confirm(
            "Weet je zeker dat je deze gamesessie wilt verlaten?"
        );

        if (!bevestiging) {
            return;
        }

        setActieBezig(true);
        setFoutmelding("");

        try {
            const response = await fetch(
                `${apiUrl}/teams/${teamId}/leave`,
                {
                    method: "POST",
                    credentials: "include",
                }
            );

            if (!response.ok) {
                const bericht = await response.text();

                throw new Error(
                    bericht || "Gamesessie verlaten mislukt."
                );
            }

            navigate("/join", { replace: true });
        } catch (error) {
            setFoutmelding(error.message);
        } finally {
            setActieBezig(false);
        }
    }

    const aantalIngesteldeRondes = Number(
        teamData?.aantalIngesteldeRondes ?? 0
    );

    const aantalRondes = Number.isFinite(aantalIngesteldeRondes)
        ? Math.max(0, Math.min(4, aantalIngesteldeRondes))
        : 0;

    const gamesessieGestart =
        String(teamData?.gameStatus).toLowerCase() === "gestart";

    const startsituatieAfgerond =
        teamData?.restauranttypeId !== null &&
        teamData?.restauranttypeId !== undefined;

    const huidigeRondeNummer = Number(rondeData?.rondeNummer ?? 0);

    const alleRondesAfgerond = rondeData?.status === "Klaar";

    // Bereken hoeveel stappen het team heeft afgerond.
    let afgerondeRondes = 0;

    if (startsituatieAfgerond && gamesessieGestart) {
        if (alleRondesAfgerond) {
            afgerondeRondes = aantalRondes;
        } else if (huidigeRondeNummer > 0) {
            afgerondeRondes = Math.min(
                aantalRondes,
                huidigeRondeNummer - 1
            );
        }
    }

    const afgerondeStappen =
        (startsituatieAfgerond ? 1 : 0) + afgerondeRondes;

    const totaalAantalStappen = 1 + aantalRondes;

    // Bepaal de status bovenaan het dashboard.
    let dashboardStatus = "Gegevens laden...";

    if (!bezig && teamData) {
        if (!gamesessieGestart) {
            dashboardStatus = "Wacht op start";
        } else if (!startsituatieAfgerond) {
            dashboardStatus = "Startsituatie nodig";
        } else if (alleRondesAfgerond) {
            dashboardStatus = "Simulatie afgerond";
        } else if (rondeData?.status === "NogNietGestart") {
            dashboardStatus = `Wacht op ronde ${huidigeRondeNummer}`;
        } else if (rondeData?.status === "Open") {
            dashboardStatus = `Ronde ${huidigeRondeNummer} actief`;
        }
    }

    // Bepaal de status van een afzonderlijke ronde.
    function bepaalRondeStatus(rondeNummer) {
        if (!gamesessieGestart || !startsituatieAfgerond || !rondeData) {
            return "vergrendeld";
        }

        if (alleRondesAfgerond) {
            return "afgerond";
        }

        if (rondeNummer < huidigeRondeNummer) {
            return "afgerond";
        }

        if (rondeNummer > huidigeRondeNummer) {
            return "vergrendeld";
        }

        if (rondeData.status === "Open") {
            return "actief";
        }

        if (rondeData.status === "NogNietGestart") {
            return "gepland";
        }

        return "vergrendeld";
    }

    function startdatumWeergeven() {
        if (!rondeData?.startdatum) {
            return "";
        }

        return new Date(rondeData.startdatum).toLocaleString("nl-NL");
    }

    return (
        <main className="dashboard-pagina">
             <button type="button" className="dashboard-actie"onClick={() => navigate(`/speler/team/${teamId}`)} disabled={actieBezig || bezig || !teamId}> Restaurant inrichten</button>
            <header className="dashboard-header">
                <div>
                    <p className="dashboard-boventitel">
                        PANDA RESTAURANT SIMULATOR
                    </p>

                    <h1>Restaurant dashboard</h1>

                    <p className="dashboard-omschrijving">
                        Bekijk de status van jouw restaurant en doorloop
                        de verschillende stappen van de simulatie.
                    </p>
                </div>

                <div className="dashboard-rechts">
                    <div className="dashboard-status">
                        <span>Spelstatus</span>
                        <strong>{dashboardStatus}</strong>
                    </div>

                    <div className="dashboard-acties">
                        <button
                            type="button"
                            className="dashboard-actie dashboard-actie--verlaten"
                            onClick={gamesessieVerlaten}
                            disabled={actieBezig || bezig}
                        >
                            Gamesessie verlaten
                        </button>

                        <button
                            type="button"
                            className="dashboard-actie dashboard-actie--uitloggen"
                            onClick={uitloggen}
                            disabled={actieBezig}
                        >
                            Uitloggen
                        </button>
                    </div>
                </div>
            </header>

            {foutmelding && (
                <p className="dashboard-foutmelding" role="alert">
                    {foutmelding}
                </p>
            )}

            <section className="dashboard-sectie">
                <div className="dashboard-sectie-kop">
                    <div>
                        <h2>Restaurant KPI's</h2>

                        <p>
                            Houd de belangrijkste prestaties van jouw
                            restaurant in de gaten.
                        </p>
                    </div>
                </div>

                <div className="kpi-grid">
                    {kpis.map((kpi) => (
                        <article className="kpi-kaart" key={kpi.naam}>
                            <span className="kpi-indicator"></span>

                            <h3>{kpi.naam}</h3>

                            <strong className="kpi-waarde">—</strong>

                            <p>{kpi.omschrijving}</p>

                            <small>Nog geen gegevens beschikbaar</small>
                        </article>
                    ))}
                </div>
            </section>

            <section className="dashboard-sectie voortgang-sectie">
                <div className="dashboard-sectie-kop">
                    <div>
                        <h2>Voortgang van het spel</h2>

                        <p>
                            Doorloop de onderstaande stappen om het spel
                            te spelen.
                        </p>
                    </div>

                    <span className="voortgang-label">
                        {bezig
                            ? "Voortgang laden..."
                            : `${afgerondeStappen} van ${totaalAantalStappen} stappen afgerond`}
                    </span>
                </div>

                {bezig ? (
                    <p>De voortgang wordt opgehaald...</p>
                ) : (
                    <div className="spelstappen">
                        {/* Startsituatie */}
                        <article
                            className={`spelstap ${
                                startsituatieAfgerond
                                    ? "spelstap-afgerond"
                                    : gamesessieGestart
                                    ? "spelstap-actief"
                                    : "spelstap-vergrendeld"
                            }`}
                        >
                            <div className="stap-nummer">1</div>

                            <div className="stap-inhoud">
                                <span className="stap-status">
                                    {!gamesessieGestart &&
                                    !startsituatieAfgerond
                                        ? "Wacht op gamesessie"
                                        : startsituatieAfgerond
                                        ? "Afgerond"
                                        : "Eerst uitvoeren"}
                                </span>

                                <h3>Startsituatie kiezen</h3>

                                <p>
                                    Kies de doelen en strategieën waarmee
                                    jouw team het restaurant gaat runnen.
                                </p>

                                {!startsituatieAfgerond &&
                                    gamesessieGestart && (
                                        <button
                                            type="button"
                                            className="stap-knop"
                                            onClick={() =>
                                                navigate("/startsituatie")
                                            }
                                        >
                                            Startsituatie openen
                                            <span>→</span>
                                        </button>
                                    )}
                            </div>

                            {startsituatieAfgerond ? (
                                <span className="slot-icoon">
                                    Afgerond
                                </span>
                            ) : (
                                <span className="slot-icoon">
                                    {gamesessieGestart
                                        ? "Te doen"
                                        : "Vergrendeld"}
                                </span>
                            )}
                        </article>

                        {/* Vragenrondes */}
                        {Array.from(
                            { length: aantalRondes },
                            (_, index) => {
                                const rondeNummer = index + 1;
                                const status = bepaalRondeStatus(rondeNummer);

                                const klasse =
                                    status === "afgerond"
                                        ? "spelstap-afgerond"
                                        : status === "actief" ||
                                          status === "gepland"
                                        ? "spelstap-actief"
                                        : "spelstap-vergrendeld";

                                let statusTekst = "Vergrendeld";

                                if (status === "afgerond") {
                                    statusTekst = "Afgerond";
                                } else if (status === "actief") {
                                    statusTekst = "Nu beschikbaar";
                                } else if (status === "gepland") {
                                    statusTekst = "Gepland";
                                } else if (!gamesessieGestart) {
                                    statusTekst = "Wacht op gamesessie";
                                } else if (!startsituatieAfgerond) {
                                    statusTekst = "Na startsituatie";
                                } else if (huidigeRondeNummer > 0) {
                                    statusTekst = `Na ronde ${huidigeRondeNummer}`;
                                }

                                return (
                                    <article
                                        className={`spelstap ${klasse}`}
                                        key={rondeNummer}
                                    >
                                        <div className="stap-nummer">
                                            {rondeNummer + 1}
                                        </div>

                                        <div className="stap-inhoud">
                                            <span className="stap-status">
                                                {statusTekst}
                                            </span>

                                            <h3>
                                                Vragenronde {rondeNummer}
                                            </h3>

                                            <p>
                                                {status === "afgerond"
                                                    ? "Deze vragenronde is afgerond."
                                                    : `Maak de beslissingen voor jouw restaurant in ronde ${rondeNummer}.`}
                                            </p>

                                            {status === "actief" && (
                                                <button
                                                    type="button"
                                                    className="stap-knop"
                                                    onClick={() =>
                                                        navigate("/game")
                                                    }
                                                >
                                                    Vragenronde openen
                                                    <span>→</span>
                                                </button>
                                            )}

                                            {status === "gepland" && (
                                                <>
                                                    <p>
                                                        Deze ronde start op{" "}
                                                        {startdatumWeergeven()}.
                                                    </p>

                                                    <button
                                                        type="button"
                                                        className="stap-knop"
                                                        onClick={() =>
                                                            navigate("/game")
                                                        }
                                                    >
                                                        Bekijk startmoment
                                                        <span>→</span>
                                                    </button>
                                                </>
                                            )}
                                        </div>

                                        {status === "afgerond" ? (
                                            <span className="slot-icoon">
                                                Afgerond
                                            </span>
                                        ) : status === "actief" ? (
                                            <span className="slot-icoon">
                                                Beschikbaar
                                            </span>
                                        ) : status === "gepland" ? (
                                            <span className="slot-icoon">
                                                Gepland
                                            </span>
                                        ) : (
                                            <span className="slot-icoon">
                                                Vergrendeld
                                            </span>
                                        )}
                                    </article>
                                );
                            }
                        )}

                        {aantalRondes === 0 && (
                            <p>
                                Er zijn nog geen rondes ingesteld voor deze
                                gamesessie.
                            </p>
                        )}
                    </div>
                )}
            </section>
        </main>
    );
}