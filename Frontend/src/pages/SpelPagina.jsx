import { useEffect, useState } from "react";
import { Link } from "react-router";
import { apiUrl } from "../account";
import "./spel.css";

const geld = new Intl.NumberFormat("nl-NL", { style: "currency", currency: "EUR" });
const getal = new Intl.NumberFormat("nl-NL", { maximumFractionDigits: 1 });
const percentage = new Intl.NumberFormat("nl-NL", { style: "percent", maximumFractionDigits: 1 });
const datumtijd = new Intl.DateTimeFormat("nl-NL", { dateStyle: "long", timeStyle: "short" });

async function spelVerzoek(pad, { gegevens, signal } = {}) {
    const antwoord = await fetch(apiUrl + "/spel" + pad, {
        credentials: "include",
        cache: "no-store",
        signal,
        ...(gegevens && {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(gegevens),
        }),
    });
    if (antwoord.status === 204) return null;

    const inhoud = await antwoord.json().catch(() => null);
    if (!antwoord.ok) {
        const fout = new Error(inhoud?.message || Object.values(inhoud?.errors ?? {}).flat().join(" ") ||
            "Het spelverzoek is mislukt.");
        fout.status = antwoord.status;
        throw fout;
    }
    return inhoud;
}

export default function SpelPagina() {
    const [opties, setOpties] = useState(null);
    const [teamId, setTeamId] = useState("");
    const [fout, setFout] = useState("");

    useEffect(() => {
        const controller = new AbortController();
        spelVerzoek("", { signal: controller.signal }).then(gegevens => {
            setOpties(gegevens);
            setTeamId(String(gegevens.teams[0]?.id ?? ""));
        }).catch(error => {
            if (error.name !== "AbortError") setFout(error.message);
        });
        return () => controller.abort();
    }, []);

    return (
        <main className="spel-pagina">
            <header className="spel-kop">
                <h1>Panda Restaurant Sim</h1>
                <Link to="/join">Deelnemen aan een sessie</Link>
            </header>
            {fout && <p role="alert">{fout}</p>}
            {!opties && !fout && <p role="status">Teams laden…</p>}
            {opties && !teamId && <p role="status">Je zit nog niet in een team.</p>}
            {opties?.teams.length > 1 && (
                <label className="spel-teamkeuze">Team
                    <select value={teamId} onChange={event => setTeamId(event.target.value)}>
                        {opties.teams.map(team => (
                            <option key={team.id} value={team.id}>{team.teamnaam} · sessie {team.gameSessieId}</option>
                        ))}
                    </select>
                </label>
            )}
            {teamId && <TeamSpel key={teamId} teamId={teamId} opties={opties} />}
        </main>
    );
}

function TeamSpel({ teamId, opties }) {
    const [spel, setSpel] = useState(null);
    const [fout, setFout] = useState("");
    const [versie, setVersie] = useState(0);
    const ververs = () => setVersie(huidig => huidig + 1);

    useEffect(() => {
        const controller = new AbortController();
        spelVerzoek(`/${teamId}`, { signal: controller.signal }).then(gegevens => {
            setSpel(gegevens);
            setFout("");
        }).catch(error => {
            if (error.name !== "AbortError") setFout(error.message);
        });
        return () => controller.abort();
    }, [teamId, versie]);

    if (!spel) return fout ? <p role="alert">{fout}</p> : <p role="status">Spel laden…</p>;

    const laatste = spel.resultaten.at(-1);
    return (
        <>
            <div className="spel-kop">
                <h2>{spel.team.teamnaam} · sessie {spel.team.gameSessieId}</h2>
                <button type="button" className="spel-secundair" onClick={ververs}>Verversen</button>
            </div>
            {fout && <p role="alert">{fout}</p>}
            {!spel.restaurant ? (
                <Startsituatie teamId={teamId} opties={opties} opGeslagen={ververs} />
            ) : (
                <section className="spel-kaart" aria-label="Restaurantprofiel">
                    <h2>{spel.restaurant.naam}</h2>
                    <p>Strategie: {spel.strategie.naam}</p>
                    <p>Beschikbare kas: <strong>{geld.format(spel.stand.kas)}</strong></p>
                    {spel.stand.kas < 0 && <p role="status">Je kas is negatief. Gebruik de minimale uitgaven om verder te spelen.</p>}
                </section>
            )}
            {spel.doelvoortgang && <DoelVoortgang
                naam={opties.doelen.find(doel => doel.doel === spel.hoofddoel)?.naam}
                voortgang={spel.doelvoortgang} rondes={spel.resultaten.length}
                aantalRondes={spel.aantalRondes} definitief={Boolean(spel.eindscore)} />}
            {spel.restaurant && spel.volgendeRonde && (
                spel.volgendeRonde.isOpen ? (
                    <RondeFormulier key={spel.volgendeRonde.nummer} teamId={teamId} spel={spel} opGeslagen={ververs} />
                ) : (
                    <section className="spel-kaart">
                        <h2>Ronde {spel.volgendeRonde.nummer}</h2>
                        <p>Geplande start: {datumtijd.format(new Date(spel.volgendeRonde.startmoment))}.</p>
                    </section>
                )
            )}
            {spel.restaurant && !spel.volgendeRonde && !spel.eindscore && (
                <p className="spel-kaart">Oefensessie afgerond. De gewogen eindscore geldt voor het volledige spel van vijf rondes.</p>
            )}
            {spel.eindscore && (
                <section className="spel-kaart">
                    <h2>Eindscore <strong>{getal.format(spel.eindscore.totaal)} / 100</strong></h2>
                    <p>Gemiddelde rondescore: {getal.format(spel.eindscore.gemiddeldeRondescore)} (70%) ·
                        Doelrealisatie: {percentage.format(spel.eindscore.doelrealisatie)} (30%)</p>
                </section>
            )}
            {spel.resultaten.map((ronde, index) => (
                <RondeResultaat key={ronde.nummer} ronde={ronde} vorige={spel.resultaten[index - 1]}
                    strategie={spel.strategie} open={ronde === laatste} />
            ))}
            {spel.ranglijst.length > 0 && <Ranglijst regels={spel.ranglijst} definitief={Boolean(spel.eindscore)} />}
        </>
    );
}

function DoelVoortgang({ naam, voortgang, rondes, aantalRondes, definitief }) {
    const formaten = { euro: geld, percentage, score: getal, rondes: getal };
    const realisatie = voortgang.realisatie ?? (definitief ? 0 : null);
    return (
        <section className="spel-kaart" aria-label="Doelvoortgang" aria-live="polite">
            <h2>Doelvoortgang</h2>
            <p><strong>{naam}</strong> · {definitief ? "Definitief" : `Voorlopig na ${rondes} van ${aantalRondes} rondes`}</p>
            {realisatie === null ? (
                <p>Nog niet meetbaar. Dit doel heeft meer rondegegevens nodig.</p>
            ) : (
                <p>Doelrealisatie: <strong>{percentage.format(realisatie)}</strong></p>
            )}
            <dl className="spel-doelmetingen">
                {voortgang.metingen.map(meting => {
                    const formaat = formaten[meting.eenheid];
                    return (
                        <div key={meting.naam}>
                            <dt>{meting.naam}</dt>
                            <dd>
                                {meting.waarde == null ? "Nog niet meetbaar" : formaat.format(meting.waarde)}
                                {" · Streefwaarde: "}{meting.lagerIsBeter ? "maximaal " : "minstens "}
                                {formaat.format(meting.norm)}
                            </dd>
                        </div>
                    );
                })}
            </dl>
        </section>
    );
}

function Startsituatie({ teamId, opties, opGeslagen }) {
    const [restaurant, setRestaurant] = useState("");
    const [bezig, setBezig] = useState(false);
    const [fout, setFout] = useState("");
    const profiel = opties.restaurants.find(type => String(type.type) === restaurant);

    async function opslaan(event) {
        event.preventDefault();
        const formulier = new FormData(event.currentTarget);
        setFout("");
        setBezig(true);
        try {
            await spelVerzoek(`/${teamId}/startsituatie`, { gegevens: {
                restauranttype: Number(restaurant),
                hoofddoel: Number(formulier.get("hoofddoel")),
                strategie: Number(formulier.get("strategie")),
            } });
            opGeslagen();
        } catch (error) {
            setFout(error.message);
        } finally {
            setBezig(false);
        }
    }

    return (
        <form className="spel-kaart" onSubmit={opslaan}>
            <h2>Startsituatie kiezen</h2>
            <p>Elk team begint met {geld.format(2000)} en 70/100 voor klanttevredenheid, personeelstevredenheid en reputatie.</p>
            <fieldset disabled={bezig}>
                <legend>Restaurant, doel en strategie</legend>
                <label>Restauranttype
                    <select required value={restaurant} onChange={event => setRestaurant(event.target.value)}>
                        <option value="">Kies een restaurant</option>
                        {opties.restaurants.map(type => <option key={type.type} value={type.type}>{type.naam}</option>)}
                    </select>
                </label>
                {profiel && <p>Basisvraag: {profiel.basisvraag} · Normale prijs: {geld.format(profiel.prijs)} ·
                    Capaciteit per medewerker: {profiel.capaciteitPerMedewerker}</p>}
                <label>Hoofddoel
                    <select name="hoofddoel" required defaultValue="">
                        <option value="">Kies een hoofddoel</option>
                        {opties.doelen.map(doel => <option key={doel.doel} value={doel.doel}>{doel.naam}</option>)}
                    </select>
                </label>
                <label>Strategie
                    <select name="strategie" required defaultValue="">
                        <option value="">Kies een strategie</option>
                        {opties.strategieen.map(strategie => (
                            <option key={strategie.strategie} value={strategie.strategie}>{strategie.naam}</option>
                        ))}
                    </select>
                </label>
            </fieldset>
            {fout && <p role="alert">{fout}</p>}
            <button type="submit" disabled={bezig}>Startsituatie opslaan</button>
        </form>
    );
}

const rondeVelden = [
    { naam: "prijs", label: "Menuprijs", opties: [[80, "80% van normaal"], [100, "Normale prijs"], [120, "120% van normaal"]] },
    { naam: "medewerkers", label: "Medewerkers", opties: [2, 3, 4, 5].map(aantal => [aantal, aantal]) },
    { naam: "marketing", label: "Marketingbudget", opties: [0, 100, 200].map(bedrag => [bedrag, geld.format(bedrag)]) },
    { naam: "kanaal", label: "Marketingkanaal", opties: [[0, "Lokaal"], [1, "Online"], [2, "Combinatie"]] },
    { naam: "training", label: "Training", opties: [0, 50, 100].map(bedrag => [bedrag, geld.format(bedrag)]) },
    { naam: "kwaliteit", label: "Kwaliteit", opties: [0, 50, 100].map(bedrag => [bedrag, geld.format(bedrag)]) },
];

function RondeFormulier({ teamId, spel, opGeslagen }) {
    const [keuzes, setKeuzes] = useState({
        prijs: 100, medewerkers: 3, voorraad: spel.restaurant.basisvraag,
        marketing: 0, kanaal: 0, training: 0, kwaliteit: 0,
    });
    const [prognose, setPrognose] = useState(null);
    const [fout, setFout] = useState("");
    const [bezig, setBezig] = useState(false);
    const pad = `/${teamId}/rondes/${spel.volgendeRonde.nummer}`;

    function pasKeuzeAan(event) {
        const { name, value } = event.target;
        setKeuzes(huidig => ({ ...huidig, [name]: value === "" ? "" : Number(value) }));
        // De prognose moet bij de keuzes horen die worden ingediend.
        setPrognose(null);
    }

    async function verwerken(event) {
        event.preventDefault();
        const indienen = event.nativeEvent.submitter?.value === "indienen";
        setFout("");
        setBezig(true);
        try {
            if (indienen) {
                await spelVerzoek(pad, { gegevens: keuzes });
                setPrognose(null);
                opGeslagen();
            } else {
                setPrognose(await spelVerzoek(pad + "/prognose", { gegevens: keuzes }));
            }
        } catch (error) {
            setFout(error.message);
            if (error.status === 409) opGeslagen();
        } finally {
            setBezig(false);
        }
    }

    return (
        <form className="spel-kaart" onSubmit={verwerken}>
            <h2>Ronde {spel.volgendeRonde.nummer} van {spel.aantalRondes}</h2>
            <p>Marktevent: {spel.volgendeRonde.eventfactor === 1 ? "normale vraag" :
                `${percentage.format(spel.volgendeRonde.eventfactor - 1)} vraag`}</p>
            <fieldset className="spel-keuzes" disabled={bezig}>
                <legend>Beslissingen</legend>
                {rondeVelden.map(veld => (
                    <label key={veld.naam}>{veld.label}
                        <select name={veld.naam} value={keuzes[veld.naam]} onChange={pasKeuzeAan}>
                            {veld.opties.map(([waarde, label]) => <option key={waarde} value={waarde}>{label}</option>)}
                        </select>
                    </label>
                ))}
                <label>Voorraad (maaltijden)
                    <input name="voorraad" type="number" min="40" max="150" step="1" required
                        value={keuzes.voorraad} onChange={pasKeuzeAan} />
                </label>
            </fieldset>
            {prognose && (
                <div className="spel-prognose" aria-live="polite">
                    <h3>Prognose</h3>
                    <p>Vraag: {prognose.vraag} · Capaciteit: {prognose.capaciteit} · Verwachte verkoop: {prognose.verkoop}</p>
                    <p>Verwachte uitgaven: {geld.format(prognose.kosten)} · Verwachte omzet: {geld.format(prognose.omzet)}</p>
                    <StrategieControles strategie={spel.strategie} controles={prognose.strategie} />
                    {!prognose.betaalbaar && (
                        <p role="status">{prognose.minimaleUitgavenToegestaan
                            ? "Je kunt met deze minimale uitgaven doorspelen. Het tekort blijft zichtbaar in de kas."
                            : "Te weinig kasgeld. Verlaag je uitgaven en bereken de prognose opnieuw."}</p>
                    )}
                </div>
            )}
            {fout && <p role="alert">{fout}</p>}
            <div className="spel-acties">
                <button value="prognose" type="submit" disabled={bezig}>Prognose berekenen</button>
                <button value="indienen" type="submit"
                    disabled={bezig || !(prognose?.betaalbaar || prognose?.minimaleUitgavenToegestaan)}>Ronde indienen</button>
            </div>
        </form>
    );
}

function StrategieControles({ strategie, controles }) {
    return (
        <ul className="spel-controles">
            <li>{strategie.controleA} · <strong>{controles.controleA ? "Behaald (+7,5)" : "Niet behaald"}</strong></li>
            <li>{strategie.controleB} · <strong>{controles.controleB ? "Behaald (+7,5)" : "Niet behaald"}</strong></li>
        </ul>
    );
}

function RondeResultaat({ ronde, vorige, strategie, open }) {
    const huidig = ronde.resultaat;
    const eerder = vorige?.resultaat;
    const kpis = [
        ["omzet", "Omzet", huidig.omzet, eerder?.omzet, geld],
        ["kosten", "Totale kosten", huidig.kosten, eerder?.kosten, geld],
        ["winst", "Winst", huidig.winst, eerder?.winst, geld],
        ["klant", "Klanttevredenheid", huidig.klanttevredenheid, eerder?.klanttevredenheid ?? 70, getal],
        ["personeel", "Personeelstevredenheid", huidig.personeelstevredenheid, eerder?.personeelstevredenheid ?? 70, getal],
        ["groei", "Omzetgroei", ronde.omzetgroei, vorige?.omzetgroei, percentage],
        ["marketing", "Marketingbereik", huidig.marketingbereik, eerder?.marketingbereik, getal],
        ["reputatie", "Reputatie", huidig.reputatie, eerder?.reputatie ?? 70, getal],
    ];
    const redenen = Object.fromEntries(ronde.toelichting.perKpi.map(item => [item.kpi, item.reden]));
    const toon = (waarde, formaat) => waarde == null ? "–" : formaat.format(waarde);

    return (
        <details className="spel-kaart" open={open}>
            <summary>Ronde {ronde.nummer} · {getal.format(ronde.score.totaal)} / 100</summary>
            <p>{ronde.verkoop} van {ronde.vraag} gevraagde maaltijden verkocht. De capaciteit was {ronde.capaciteit} maaltijden.</p>
            <h3>Drie belangrijkste oorzaken</h3>
            <ul className="spel-oorzaken">
                {ronde.toelichting.belangrijkste.map(item => (
                    <li key={item.kpi}><strong>{item.naam}</strong> · {item.reden}</li>
                ))}
            </ul>
            <div className="spel-tabel">
                <table>
                    <thead><tr><th scope="col">KPI</th><th scope="col">Vorige waarde</th><th scope="col">Nieuwe waarde</th>
                        <th scope="col">Verandering</th><th scope="col">Oorzaak</th></tr></thead>
                    <tbody>{kpis.map(([id, naam, waarde, vorig, formaat]) => (
                        <tr key={id}><th scope="row">{naam}</th><td>{toon(vorig, formaat)}</td><td>{toon(waarde, formaat)}</td>
                            <td>{toon(waarde == null || vorig == null ? null : waarde - vorig, formaat)}</td>
                            <td>{redenen[id]}</td></tr>
                    ))}</tbody>
                </table>
            </div>
            <p>Resultaatpunten: {getal.format(ronde.score.resultaatpunten)} / 85 ·
                Strategiepunten: {getal.format(ronde.score.strategie)} / 15</p>
            <StrategieControles strategie={strategie} controles={{
                controleA: huidig.strategieControleA, controleB: huidig.strategieControleB,
            }} />
        </details>
    );
}

function Ranglijst({ regels, definitief }) {
    return (
        <section className="spel-kaart">
            <h2>{definitief ? "Eindranglijst van teams die klaar zijn" : "Tussenstand"}</h2>
            <div className="spel-tabel">
                <table>
                    <thead><tr><th scope="col">Plaats</th><th scope="col">Team</th><th scope="col">Rondes</th>
                        <th scope="col">Score</th><th scope="col">Totale winst</th></tr></thead>
                    <tbody>{regels.map(regel => (
                        <tr key={regel.teamnaam}><td>{regel.plaats}</td><th scope="row">{regel.teamnaam}</th>
                            <td>{regel.rondes}</td><td>{getal.format(regel.score)}</td>
                            <td>{geld.format(regel.totaleWinst)}</td></tr>
                    ))}</tbody>
                </table>
            </div>
        </section>
    );
}
