import { useNavigate } from "react-router";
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

export default function DashboardPagina() {
    const navigate = useNavigate();

    return (
        <main className="dashboard-pagina">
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

                <div className="dashboard-status">
                    <span>Spelstatus</span>
                    <strong>In opbouw</strong>
                </div>
            </header>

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
                        0 van 5 stappen afgerond
                    </span>
                </div>

                <div className="spelstappen">
                    <article className="spelstap spelstap-actief">
                        <div className="stap-nummer">1</div>

                        <div className="stap-inhoud">
                            <span className="stap-status">
                                Eerst uitvoeren
                            </span>

                            <h3>Startsituatie kiezen</h3>

                            <p>
                                Kies de doelen en strategieën waarmee
                                jouw team het restaurant gaat runnen.
                            </p>

                            <button
                                type="button"
                                className="stap-knop"
                                onClick={() => navigate("/startsituatie")}
                            >
                                Startsituatie openen
                                <span>→</span>
                            </button>
                        </div>
                    </article>

                    <article className="spelstap spelstap-vergrendeld">
                        <div className="stap-nummer">2</div>

                        <div className="stap-inhoud">
                            <span className="stap-status">
                                Na de startsituatie
                            </span>

                            <h3>Vragenronde 1</h3>

                            <p>
                                Maak de eerste keuzes voor jouw restaurant.
                            </p>
                        </div>

                        <span className="slot-icoon">Vergrendeld</span>
                    </article>

                    <article className="spelstap spelstap-vergrendeld">
                        <div className="stap-nummer">3</div>

                        <div className="stap-inhoud">
                            <span className="stap-status">
                                Na vragenronde 1
                            </span>

                            <h3>Vragenronde 2</h3>

                            <p>
                                Ga verder met de volgende beslissingen
                                voor jouw restaurant.
                            </p>
                        </div>

                        <span className="slot-icoon">Vergrendeld</span>
                    </article>

                    <article className="spelstap spelstap-vergrendeld">
                        <div className="stap-nummer">4</div>

                        <div className="stap-inhoud">
                            <span className="stap-status">
                                Na vragenronde 2
                            </span>

                            <h3>Vragenronde 3</h3>

                            <p>
                                Vervolg de simulatie met een nieuwe ronde.
                            </p>
                        </div>

                        <span className="slot-icoon">Vergrendeld</span>
                    </article>

                    <article className="spelstap spelstap-vergrendeld">
                        <div className="stap-nummer">5</div>

                        <div className="stap-inhoud">
                            <span className="stap-status">
                                Na vragenronde 3
                            </span>

                            <h3>Vragenronde 4</h3>

                            <p>
                                Rond de restaurantsimulatie af.
                            </p>
                        </div>

                        <span className="slot-icoon">Vergrendeld</span>
                    </article>
                </div>
            </section>
        </main>
    );
}
