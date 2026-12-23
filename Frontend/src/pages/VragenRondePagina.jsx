import { useEffect, useState } from "react";
import { useNavigate } from "react-router";
import { apiUrl } from "../account";
import "./vragenronde.css";

export default function VragenRondePagina() {
    const navigate = useNavigate();

    const [vragen, setVragen] = useState([]);
    const [antwoorden, setAntwoorden] = useState({});
    const [bezig, setBezig] = useState(true);
    const [foutmelding, setFoutmelding] = useState("");

    useEffect(() => {
        async function haalVragenOp() {
            try {
                const response = await fetch(
                    apiUrl + "/vragen/ronde/1",
                    {
                        credentials: "include",
                    }
                );

                if (!response.ok) {
                    throw new Error("Vragen ophalen is mislukt.");
                }

                const data = await response.json();

                setVragen(data);

                const beginAntwoorden = {};

                data.forEach((vraag) => {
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

    return (
        <main className="vragenpagina">
            <h1>Ronde 1</h1>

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
