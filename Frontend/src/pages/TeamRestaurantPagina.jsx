import { apiUrl } from "../account";
import { useEffect, useState, useRef } from "react";
import { useParams } from "react-router";
import BewerkbareTekst from "./BewerkbareTekst";
import "./TeamRestaurant.css";

export default function TeamRestaurantPagina() {
    const { id: teamId } = useParams();

    const [team, setTeam] = useState(null);
    const [naam, setNaam] = useState("");
    const [leden, setLeden] = useState([]);
    const [fout, setFout] = useState("");
    const [melding, setMelding] = useState("");
    const [bezig, setBezig] = useState(false);
    const heeftWijzigingen = team !== null && (naam !== team.teamnaam || JSON.stringify(leden) !== JSON.stringify(team.leden));
    const heeftWijzigingenRef = useRef(false); 
    
    heeftWijzigingenRef.current = heeftWijzigingen;

useEffect(() => {
    function laad() {
        fetch(`${apiUrl}/teams/${teamId}`, { credentials: "include" })
            .then((r) => {
                if (!r.ok) throw new Error("Het team kon niet worden geladen.");
                return r.json();
            })
            .then((data) => {
                if (heeftWijzigingenRef.current) return;
                setTeam(data);
                setNaam(data.teamnaam ?? data.naam ?? "");
                setLeden(data.leden);
            })
            .catch((e) => setFout(e.message));
    }

    laad();
    window.addEventListener("focus", laad);
    return () => window.removeEventListener("focus", laad);
}, [teamId]);

    function wijzigLid(id, nieuweNaam) {
        setLeden(leden.map((l) => (l.id === id ? { ...l, naam: nieuweNaam } : l)));
    }

    async function opslaan() {
        setBezig(true);
        setMelding("");

        try {
            const antwoord = await fetch(`${apiUrl}/teams/${teamId}/inrichten`, {
                method: "PUT",
                credentials: "include",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({
                    naam,
                    leden: leden.map((l) => ({ id: l.id, naam: l.naam })),
                }),
            });

            if (antwoord.ok) {
                setTeam({ ...team, teamnaam: naam, naam, leden });
                setMelding("Wijzigingen opgeslagen.");
            } else {
                setMelding((await antwoord.text()) || "Opslaan is niet gelukt.");
            }
        } catch {
            setMelding("Opslaan is niet gelukt.");
        } finally {
            setBezig(false);
        }
    }

    if (fout) return <p className="melding" role="alert">{fout}</p>;
    if (!team) return <p className="melding">Team laden...</p>;

    const gestart = team.gameStatus?.toLowerCase() === "gestart";

    return (
        <div className="restaurant-pagina">
            <main>
                <header id="Koptekst">
                    <div>
                        <h1>Mijn restaurant</h1>
                        <p>{gestart ? "De teamnaam staat vast, de ledennamen kun je nog aanpassen." :"Klik op een naam om deze aan te passen."}</p>
                    </div>
                </header>

                <section id="team-container" className="weinig-teams">
                    <article className="restaurant">
                        <div className="restaurant-header">
                            <div className="imageblok" />
                            <h3>{gestart ? naam : (<BewerkbareTekst waarde={naam} onOpslaan={async (nieuw) => { setNaam(nieuw); return true; }}/>)}</h3>
                        </div>

                        <div className="Teamnamen">
                            {leden.map((lid) => (
                                <div className="lid-rij" key={lid.id}>
                                    <BewerkbareTekst
                                        waarde={lid.naam}
                                        onOpslaan={async (nieuw) => { wijzigLid(lid.id, nieuw); return true; }}
                                    />
                                </div>
                            ))}
                        </div>

                        <button type="button" id="save-changes" className="opslaanbutton" onClick={opslaan} disabled={bezig}>
                            {bezig ? "Opslaan…" : "Save changes"}
                        </button>

                        {melding && <p className="melding">{melding}</p>}
                    </article>
                </section>
            </main>
        </div>
    );
}