import { useEffect, useState } from "react";
import { useNavigate } from "react-router";
import { apiUrl } from "../account";
import "./vragenronde.css";

export default function VragenRondePagina() {
    const navigate = useNavigate();

    const [ronde, setRonde] = useState(null); // nieuw
    const [vragen, setVragen] = useState([]);
    const [antwoorden, setAntwoorden] = useState({});
    const [bezig, setBezig] = useState(true);
    const [foutmelding, setFoutmelding] = useState("");

    useEffect(() => {
        async function haalVragenOp() {
            try {
                //welke team
                const me = await fetch(apiUrl + "/auth/me", {
                    credentials: "include",
                });
                const { teamId } = await me.json();

                if (!teamId) {
                    throw new Error("Je zit nog niet in een team.");
                }

                // 
                const response = await fetch(
                    apiUrl + `/teams/${teamId}/ronde`,
                    {
                        credentials: "include",
                    }
                );

                if (!response.ok) {
                    // foutmelding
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

                const beginAntwoorden = {};

                vragenLijst.forEach((vraag) => {
                    beginAntwoorden[vraag.id] = vraag.min;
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
        setAntwoorden({
            ...antwoorden,
            [vraagId]: waarde,
        });
    }

    if (bezig) {
        return (
            <main className="vragenpagina">
                <p>Vragen laden...</p>
            </main>
        );
    }

    if (foutmelding) {
        return (
            <main className="vragenpagina">
                <p role="alert">{foutmelding}</p>
            </main>
        );
    }

    //ronde niet begonnen
    if (ronde?.status === "NogNietGestart") {
        return (
            <main className="vragenpagina">
                <h1>Ronde {ronde.rondeNummer}</h1>
                <p>
                    Deze ronde start op{" "}
                    {new Date(ronde.startdatum).toLocaleString("nl-NL")}.
                </p>
            </main>
        );
    }

    // alle ronde statusen isafgesloten op 1?
    if (ronde?.status === "Klaar") {
        return (
            <main className="vragenpagina">
                <p>Alle rondes zijn gespeeld.</p>
            </main>
        );
    }

    return (
        <main className="vragenpagina">
            <h1>Ronde {ronde?.rondeNummer}</h1>

            <p className="vragen-omschrijving">
                Maak de keuzes voor jouw restaurant.
                Verplaats de sliders om jouw antwoorden in te stellen.
            </p>

            <div className="vragenformulier">
                {vragen.map((vraag, index) => (
                    <section className="vraagkaart" key={vraag.id}>
                        <h2>Vraag {index + 1}</h2>

                        <p>{vraag.tekst}</p>

                        <label htmlFor={`vraag-${vraag.id}`}>
                            Jouw keuze
                        </label>

                        <strong className="gekozen-waarde">
                            {Number(antwoorden[vraag.id]).toFixed(2)}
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
                            <small>
                                Min: {vraag.min}
                            </small>

                            <small>
                                Max: {vraag.max}
                            </small>
                        </div>
                    </section>
                ))}

                <button
                    type="button"
                    className="doorgaan-knop"
                    onClick={() => navigate("/test")}
                >
                    Doorgaan
                </button>
            </div>
        </main>
    );
}