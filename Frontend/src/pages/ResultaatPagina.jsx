import { useEffect, useState } from "react";
import { Link, useParams } from "react-router";
import { apiUrl } from "../account";
import "./resultaat.css";

function toonEuro(waarde) {
    return waarde.toLocaleString("nl-NL", {
        style: "currency",
        currency: "EUR",
    });
}

function toonGetal(waarde) {
    return waarde.toLocaleString("nl-NL", { maximumFractionDigits: 1 });
}

// Per onderdeel: de naam in het antwoord van de API, de tekst en de weergave.
const onderdelen = [
    { veld: "cash", naam: "Cash", toon: toonEuro },
    { veld: "klanttevredenheid", naam: "Klanttevredenheid", toon: toonGetal },
    { veld: "duurzaamheid", naam: "Duurzaamheid", toon: toonGetal },
    { veld: "omzet", naam: "Omzet", toon: toonEuro },
    { veld: "kosten", naam: "Kosten", toon: toonEuro },
    { veld: "winst", naam: "Winst", toon: toonEuro },
    { veld: "aantalKlanten", naam: "Aantal klanten", toon: toonGetal },
];

export default function ResultaatPagina() {
    const { teamId, rondeId } = useParams();
    const [resultaat, setResultaat] = useState(null);
    const [foutmelding, setFoutmelding] = useState("");

    useEffect(() => {
        async function haalResultaatOp() {
            try {
                const response = await fetch(
                    `${apiUrl}/teams/${teamId}/rondes/${rondeId}/resultaat`,
                    { credentials: "include", cache: "no-store" }
                );

                if (response.status === 403) {
                    throw new Error("Je kunt alleen het resultaat van je eigen team bekijken.");
                }

                // De API stuurt bij een fout een tekst mee, bijvoorbeeld als de ronde nog open is.
                const data = await response.json().catch(() => null);

                if (!response.ok || data === null) {
                    throw new Error(
                        typeof data === "string" ? data : "Resultaat ophalen mislukt."
                    );
                }

                setResultaat(data);
            } catch (error) {
                setFoutmelding(error.message);
            }
        }

        haalResultaatOp();
    }, [teamId, rondeId]);

    if (foutmelding) {
        return (
            <main className="resultaat-pagina">
                <h1>Resultaat</h1>
                <p role="alert">{foutmelding}</p>
                <Link to="/game">Terug naar de vragenronde</Link>
            </main>
        );
    }

    if (resultaat === null) {
        return (
            <main className="resultaat-pagina">
                <p role="status">Resultaat laden…</p>
            </main>
        );
    }

    return (
        <main className="resultaat-pagina">
            <h1>Resultaat ronde {resultaat.rondeNummer}</h1>

            <dl className="resultaat-punten">
                <div>
                    <dt>Punten deze ronde</dt>
                    <dd>{toonGetal(resultaat.score)}</dd>
                </div>
                <div>
                    <dt>Totaal</dt>
                    <dd>{toonGetal(resultaat.totaalScore)}</dd>
                </div>
            </dl>

            <table className="resultaat-tabel">
                <thead>
                    <tr>
                        <th scope="col">Onderdeel</th>
                        <th scope="col">
                            {resultaat.rondeNummer === 1 ? "Start" : "Vorige ronde"}
                        </th>
                        <th scope="col">Deze ronde</th>
                    </tr>
                </thead>
                <tbody>
                    {onderdelen.map(({ veld, naam, toon }) => {
                        const oud = resultaat.vorig?.[veld] ?? null;

                        return (
                            <tr key={veld}>
                                <th scope="row">{naam}</th>
                                <td>{oud === null ? "–" : toon(oud)}</td>
                                <td>
                                    {oud !== null && <span aria-hidden="true">→ </span>}
                                    <strong>{toon(resultaat.huidig[veld])}</strong>
                                </td>
                            </tr>
                        );
                    })}
                </tbody>
            </table>

            <Link to="/game">Terug naar de vragenronde</Link>
        </main>
    );
}