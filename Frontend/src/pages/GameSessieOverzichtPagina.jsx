import { useEffect, useState } from "react";
import { Link } from "react-router";
import { apiUrl } from "../account";
import "./gamesessieoverzicht.css";

export default function GameSessieOverzichtPagina() {
    const [sessies, setSessies] = useState([]);
    const [bezig, setBezig] = useState(true);
    const [foutmelding, setFoutmelding] = useState("");

    useEffect(() => {
        async function haalSessiesOp() {
            try {
                const antwoord = await fetch(apiUrl + "/gamesessies", {
                    credentials: "include",
                });

                if (!antwoord.ok) {
                    throw new Error("De gamesessies konden niet worden geladen.");
                }

                setSessies(await antwoord.json());
            } catch (error) {
                setFoutmelding(error.message);
            } finally {
                setBezig(false);
            }
        }

        haalSessiesOp();
    }, []);

    return (
        <main className="gamesessie-overzicht">
            <h1>Gamesessies</h1>

            {bezig && <p>Gamesessies laden...</p>}
            {foutmelding && <p role="alert">{foutmelding}</p>}
            {!bezig && !foutmelding && sessies.length === 0 && (
                <p>Er zijn nog geen gamesessies.</p>
            )}

            {sessies.map((sessie) => (
                <article className="sessie-kaart" key={sessie.id}>
                    <div className="sessie-stats">
                        <h2>Gamesessie {sessie.id}</h2>
                        <p>Status: {sessie.status || "niet gestart"}</p>
                        <p>Rondes: {sessie.aantalRondes}</p>
                    </div>

                    <Link
                        className="sessie-knop"
                        to={`/admin/gamesessies/${sessie.id}/teams`}
                    >
                        Teambeheer
                    </Link>
                </article>
            ))}
        </main>
    );
}