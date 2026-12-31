import { useEffect, useState } from "react";
import { useParams } from "react-router";
import { apiUrl } from "../account";
import "./teambeheer.css";
import BewerkbareTekst from "./BewerkbareTekst";

export default function TeambeheerPagina() {
    const { id } = useParams(); // het sessie-id uit de URL

    const [teams, setTeams] = useState([]);
    const [bezig, setBezig] = useState(true);
    const [foutmelding, setFoutmelding] = useState("");

    useEffect(() => {
        let timer;
        async function haalTeamsOp() {
            try {
                // De API zoekt alle teams met dit sessie-id
                const antwoord = await fetch(apiUrl + `/teams?id=${id}`, {
                    credentials: "include",
                    cache: "no-store"
                });

                //toegevoegd om requests te verminderen als er iemand op de pagina komt zonder rechten
                if (antwoord.status === 401 || antwoord.status === 403) {
                    clearInterval(timer);
                    throw new Error("Je hebt geen toegang tot deze pagina.");
                }

                if (!antwoord.ok) {
                    throw new Error("De teams konden niet worden geladen.");
                }

                setTeams(await antwoord.json());
            } catch (error) {
                setFoutmelding(error.message);
            } finally {
                setBezig(false);
            }
        }

        haalTeamsOp();
         timer = setInterval(haalTeamsOp, 5000);

        return () => clearInterval(timer);

    }, [id]);

    const aantalLeden = teams.reduce(
        (totaal, team) => totaal + team.leden.length,
        0
    );

    async function verwijderTeam(teamId){

    try {
        const antwoord = await fetch(apiUrl + `/teams/${teamId}`, {
            method: "DELETE",
            credentials: "include",
        });

        if (!antwoord.ok) {
            throw new Error("Het team kon niet worden verwijderd.");
        }

        setTeams((huidige) => huidige.filter((team) => team.id !== teamId));

    } 
    catch (error) 
    {
    setFoutmelding(error.message);
    }
    }

    async function teamToevoegen(){

         try {
        const antwoord = await fetch(apiUrl + `/teams?id=${id}`, {
            method: "POST",
            credentials: "include",
        });

        if (!antwoord.ok) {
            throw new Error("Het team kon niet worden toegevoegd.");
        }

        const nieuwTeam = await antwoord.json();
        setTeams((huidige) => [...huidige, nieuwTeam]);
    } catch (error) {
        setFoutmelding(error.message);
    }
 }

 async function verwijderLid(teamId, lidId){

    try {
        const antwoord = await fetch(apiUrl + `/teams/${teamId}/leden/${lidId}`, {
            method: "DELETE",
            credentials: "include",
        });

        if (!antwoord.ok) {
            throw new Error("Het lid kon niet worden verwijderd.");
        }

        setTeams((huidige) =>
            huidige.map((team) =>
                team.id === teamId
                    ? { ...team, leden: team.leden.filter((lid) => lid.id !== lidId) }
                    : team
            )
        );
    } catch (error) {
        setFoutmelding(error.message);
    }
 }
 async function wijzigTeamnaam(teamId, nieuweNaam) {
    try {
        const antwoord = await fetch(apiUrl + `/teams/${teamId}`, {
            method: "PUT",
            credentials: "include",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ naam: nieuweNaam }),
        });

        if (!antwoord.ok) {
            throw new Error("De teamnaam kon niet worden gewijzigd.");
        }

        setTeams((huidige) =>
            huidige.map((team) =>
                team.id === teamId ? { ...team, teamnaam: nieuweNaam } : team
            )
        );
        return true;
    } catch (error) {
        setFoutmelding(error.message);
        return false;
    }
}

async function wijzigLidnaam(teamId, lidId, nieuweNaam) {
    try {
        const antwoord = await fetch(apiUrl + `/teams/${teamId}/leden/${lidId}`, {
            method: "PUT",
            credentials: "include",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ naam: nieuweNaam }),
        });

        if (!antwoord.ok) {
            throw new Error("De naam kon niet worden gewijzigd.");
        }

        setTeams((huidige) => huidige.map((team) => team.id === teamId? {...team, leden: team.leden.map((lid) => lid.id === lidId ? { ...lid, naam: nieuweNaam } : lid),} : team));

        return true;

    } catch (error) {
        setFoutmelding(error.message);
        return false;
    }
}

 async function LidToevoegen(teamId){
    try {
        const antwoord = await fetch(apiUrl +`/teams/${teamId}/leden`, {
            method: "POST",
            credentials: "include",
        });

        if (!antwoord.ok) {
        throw new Error(" lid kon niet worden toegevoegd.");
        }
         const nieuwLid = await antwoord.json();

        setTeams((huidige) => huidige.map((team) => team.id === teamId? { ...team, leden: [...team.leden, nieuwLid] }: team));
    }
    catch(error){
         setFoutmelding(error.message);
    }
 }

    return (
        <div className="teambeheer-pagina">
            <main>
                <header id="Koptekst">
                    <div>
                        <h1>Teambeheer</h1>
                        <p>Beheer de teams en voeg nieuwe leden toe.</p>
                    </div>

                    
                    <button id="TeamToevoegenKnop" type="button" onClick= { () =>{teamToevoegen()} }>+ team toevoegen</button>
                </header>

                <section id="TeamStats">
                    <div id="teamstat1">
                        <strong>{teams.length}</strong>
                        <h2>Restaurants</h2>
                    </div>

                    <div id="teamstat2">
                        <strong>{aantalLeden}</strong>
                        <h2>Medewerkers</h2>
                    </div>
                </section>

                <div id="balk"></div>

                {bezig && <p className="melding">Teams laden...</p>}

                {foutmelding && (
                    <p className="melding" role="alert">{foutmelding}</p>
                )}

            {!bezig && teams.length === 1 && (
                <p className="hint"> Een sessie moet minstens 1 team hebben, dus dit team kan niet worden verwijderd.</p>
            )}

                <section id="team-container" className={teams.length <= 2 ? "weinig-teams" : ""}>
                    {teams.map((team) => (
                        <article className="restaurant" key={team.id}>
                            <div className="restaurant-header">
                                <div className="imageblok">
                                    <img src={team.afbeelding} alt={team.alt} />
                                </div>

                            <h3>
                            <BewerkbareTekst waarde={team.teamnaam} onOpslaan={(nieuw) => wijzigTeamnaam(team.id, nieuw)} />
                            </h3>

                                
                                <button className="team-sluiten" type="button" aria-label={`Verwijder ${team.teamnaam}`} disabled={teams.length <= 1} onClick= {() => {verwijderTeam(team.id)}}>X</button>
                            </div>

                            <div className="Teamnamen">
                                <p className="teamcode">Code: {team.teamcode}</p>

            {team.leden.map((lid) => (
                <div className="lid-rij" key={lid.id}>

                    <BewerkbareTekst waarde={lid.naam} onOpslaan={(nieuw) => wijzigLidnaam(team.id, lid.id, nieuw)} />
                    <button className="lid-verwijderen"type="button" aria-label={`Verwijder ${lid.naam}`} disabled={team.leden.length <= 1} onClick = {() => verwijderLid(team.id, lid.id)}>X</button>

                </div>
                                ))}
                            </div>
                            <button className="lidtoevoegenbutton" onClick={() => {LidToevoegen(team.id)}}>+ Lid toevoegen</button>
                        </article>
                    ))}
                </section>
            </main>
        </div>
    );
}