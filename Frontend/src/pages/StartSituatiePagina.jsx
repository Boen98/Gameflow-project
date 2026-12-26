import "./startsituatie.css";
import { useEffect, useState } from "react";
import { useNavigate } from "react-router";
import { apiUrl } from "../account";

const aantalStartMedewerkers = 3;
const maximumAantalDoelen = 3;

const doelen = [
  {
    waarde: "customer-satisfaction",
    titel: "Klanttevredenheid verhogen",
    uitleg: "Haal meer dan 90% klanttevredenheid.",
  },
  {
    waarde: "profit",
    titel: "Winst maken",
    uitleg: "Maak minimaal € 5.000 winst.",
  },
  {
    waarde: "meals",
    titel: "Veel maaltijden verkopen",
    uitleg: "Verkoop in totaal 500 maaltijden.",
  },
  {
    waarde: "debt",
    titel: "Schulden afbetalen",
    uitleg: "Betaal alle openstaande schulden af.",
  },
  {
    waarde: "staff",
    titel: "Personeel tevreden houden",
    uitleg: "Zorg voor tevreden medewerkers in je restaurant.",
  },
  {
    waarde: "reputation",
    titel: "Bekend restaurant worden",
    uitleg: "Bouw een sterke reputatie op en word bekend in de stad.",
  },
];

const strategieen = [
  {
    naam: "price",
    titel: "1. Prijsniveau",
    uitleg: "Bepaal hoeveel klanten gemiddeld voor een maaltijd betalen.",
    opties: [
      {
        waarde: "budget",
        titel: "Budget",
        uitleg: "€ 18 · Meer vraag, lagere marge.",
      },
      {
        waarde: "normal",
        titel: "Normaal",
        uitleg: "€ 24 · Balans tussen vraag en marge.",
      },
      {
        waarde: "premium",
        titel: "Premium",
        uitleg: "€ 30 · Minder vraag, hogere marge.",
      },
    ],
  },
  {
    naam: "marketing",
    titel: "2. Marketingbudget",
    uitleg: "Bepaal hoeveel geld je uitgeeft om je restaurant bekend te maken.",
    opties: [
      {
        waarde: "low",
        titel: "Laag budget",
        uitleg: "Weinig promotie en lagere kosten.",
      },
      {
        waarde: "medium",
        titel: "Gemiddeld budget",
        uitleg: "Regelmatige promotie voor je restaurant.",
      },
      {
        waarde: "high",
        titel: "Hoog budget",
        uitleg: "Veel promotie en een groter bereik.",
      },
    ],
  },
  {
    naam: "staff",
    titel: "3. Personeel",
    uitleg: "Kies hoeveel personeel je wilt inzetten in je restaurant.",
    opties: [
      {
        waarde: "few",
        titel: "Weinig personeel",
        uitleg: "Lagere loonkosten, minder capaciteit.",
      },
      {
        waarde: "normal",
        titel: "Gemiddeld personeel",
        uitleg: "Een normale bezetting en capaciteit.",
      },
      {
        waarde: "many",
        titel: "Veel personeel",
        uitleg: "Meer capaciteit, maar hogere loonkosten.",
      },
    ],
  },
  {
    naam: "quality",
    titel: "4. Kwaliteit",
    uitleg: "Bepaal de kwaliteit van de ingrediënten en de maaltijden.",
    opties: [
      {
        waarde: "budget",
        titel: "Budget",
        uitleg: "Goedkopere ingrediënten en lagere kosten.",
      },
      {
        waarde: "standard",
        titel: "Standard",
        uitleg: "Normale kwaliteit en gemiddelde kosten.",
      },
      {
        waarde: "premium",
        titel: "Premium",
        uitleg: "Betere kwaliteit en hogere kosten.",
      },
    ],
  },
  {
    naam: "investment",
    titel: "5. Investeringen",
    uitleg:
      "Kies een investering die je restaurant op langere termijn kan helpen.",
    opties: [
      {
        waarde: "kitchen",
        titel: "Kitchen Upgrade",
        uitleg: "Meer capaciteit in de keuken.",
      },
      {
        waarde: "interior",
        titel: "Interior Renovation",
        uitleg: "Een beter interieur en hogere klanttevredenheid.",
      },
      {
        waarde: "energy",
        titel: "Energy Efficient Equipment",
        uitleg: "Lagere energiekosten op langere termijn.",
      },
    ],
  },
];

function kiesWillekeurig(lijst) {
  return lijst[Math.floor(Math.random() * lijst.length)];
}

function vulDoelenAan(gekozenDoelen) {
  const overigeDoelen = doelen
    .map((doel) => doel.waarde)
    .filter((waarde) => !gekozenDoelen.includes(waarde))
    .sort(() => Math.random() - 0.5);

  const aantalNodig = maximumAantalDoelen - gekozenDoelen.length;

  return [...gekozenDoelen, ...overigeDoelen.slice(0, aantalNodig)];
}

function vulStrategieAan(gekozenStrategie) {
  const nieuweStrategie = { ...gekozenStrategie };

  for (const strategie of strategieen) {
    if (!nieuweStrategie[strategie.naam]) {
      nieuweStrategie[strategie.naam] = kiesWillekeurig(strategie.opties).waarde;
    }
  }

  return nieuweStrategie;
}

async function haalTeamOp() {
  const me = await fetch(apiUrl + "/auth/me", { credentials: "include" });
  const { teamId } = await me.json();

  if (!teamId) {
    return null;
  }

  const antwoord = await fetch(apiUrl + `/teams/${teamId}`, {
    credentials: "include",
  });

  if (!antwoord.ok) {
    return null;
  }

  return await antwoord.json();
}

function Aftelklok({ deadline, resterendeSeconden, tijdIsOm }) {
  if (tijdIsOm) {
    return (
      <p className="klok" role="status">
        De tijd is om. Er is automatisch een restaurant voor jullie gekozen.
      </p>
    );
  }

  if (!deadline || resterendeSeconden === null) {
    return null;
  }

  const minuten = Math.floor(resterendeSeconden / 60);
  const seconden = String(resterendeSeconden % 60).padStart(2, "0");

  return (
    <p className="timer" role="timer">
      {minuten}:{seconden}
    </p>
  );
}
const euro = new Intl.NumberFormat("nl-NL", {
  style: "currency",
  currency: "EUR",
  maximumFractionDigits: 0,
});

function StartSituatie({ gekozenType }) {
  if (!gekozenType) {
    return (
      <p className="description">
        Kies een restauranttype om je startsituatie te zien.
      </p>
    );
  }

  const capaciteit = gekozenType.capaciteit * aantalStartMedewerkers;

  return (
    <div className="stats">
      <div className="stat">
        <p>Startbudget</p>
        <strong>{euro.format(gekozenType.startbudget)}</strong>
      </div>
      <div className="stat">
        <p>Locatie</p>
        <strong>Delft</strong>
      </div>
      <div className="stat">
        <p>Verwachte klanten per ronde</p>
        <strong>{gekozenType.vraag}</strong>
      </div>
      <div className="stat">
        <p>Prijs per maaltijd</p>
        <strong>{euro.format(gekozenType.prijs)}</strong>
      </div>
      <div className="stat">
        <p>Inkoop per maaltijd</p>
        <strong>{euro.format(gekozenType.inkoopprijs)}</strong>
      </div>
      <div className="stat">
        <p>Capaciteit ({aantalStartMedewerkers} medewerkers)</p>
        <strong>{capaciteit} maaltijden</strong>
      </div>
      <div className="stat">
        <p>Vaste kosten per ronde</p>
        <strong>{euro.format(gekozenType.vasteKosten)}</strong>
      </div>
      <div className="stat">
        <p>Klanttevredenheid</p>
        <strong>{gekozenType.startTevredenheid} / 100</strong>
      </div>
      <div className="stat">
        <p>Duurzaamheid</p>
        <strong>{gekozenType.startDuurzaamheid} / 100</strong>
      </div>
    </div>
  );
}

export default function StartSituatiePagina() {
  const navigate = useNavigate();

  const [restauranttypes, setRestauranttypes] = useState([]);
  const [laden, setLaden] = useState(true);
  const [laadFout, setLaadFout] = useState("");
  const [gekozenTypeId, setGekozenTypeId] = useState(null);
  const [gekozenDoelen, setGekozenDoelen] = useState([]);
  const [gekozenStrategie, setGekozenStrategie] = useState({});
  const [foutmelding, setFoutmelding] = useState("");
  const [deadline, setDeadline] = useState(null);
  const [resterendeSeconden, setResterendeSeconden] = useState(null);
  const [tijdIsOm, setTijdIsOm] = useState(false);

  useEffect(() => {
    haalTeamOp().then((team) => {
      if (team) {
        setDeadline(team.startsituatieDeadline);
      }
    });
  }, []);

  useEffect(() => {
    if (!deadline) {
      return;
    }

    const interval = setInterval(async () => {
      const seconden = Math.max(
        0,
        Math.ceil((Date.parse(deadline) - Date.now()) / 1000),
      );
      setResterendeSeconden(seconden);

      if (seconden === 0) {
        clearInterval(interval);

        const team = await haalTeamOp();

        if (team && team.restauranttypeId) {
          setGekozenTypeId(team.restauranttypeId);
          setGekozenDoelen((huidigeDoelen) => vulDoelenAan(huidigeDoelen));
          setGekozenStrategie((huidigeStrategie) => vulStrategieAan(huidigeStrategie));
          setTijdIsOm(true);
        }
      }
    }, 1000);

    return () => clearInterval(interval);
  }, [deadline]);

  useEffect(() => {
    let actief = true;

    async function haalRestauranttypesOp() {
      try {
        const antwoord = await fetch(apiUrl + "/restauranttypes", {
          credentials: "include",
        });

        if (antwoord.status === 401) {
          navigate("/", { replace: true });
          return;
        }

        if (!antwoord.ok) {
          throw new Error();
        }

        const types = await antwoord.json();

        if (actief) {
          setRestauranttypes(types);
        }
      } catch {
        if (actief) {
          setLaadFout("De restauranttypes konden niet worden geladen.");
        }
      } finally {
        if (actief) {
          setLaden(false);
        }
      }
    }

    haalRestauranttypesOp();

    return () => {
      actief = false;
    };
  }, [navigate]);

  const gekozenType = restauranttypes.find(
    (restauranttype) => restauranttype.id === gekozenTypeId,
  );

  const maximumBereikt = gekozenDoelen.length >= maximumAantalDoelen;

  function wisselDoel(waarde) {
    if (gekozenDoelen.includes(waarde)) {
      setGekozenDoelen(gekozenDoelen.filter((doel) => doel !== waarde));
    } else if (!maximumBereikt) {
      setGekozenDoelen([...gekozenDoelen, waarde]);
    }
  }

  function kiesStrategie(naam, waarde) {
    setGekozenStrategie({ ...gekozenStrategie, [naam]: waarde });
  }

  async function startSimulatie() {
    if (!gekozenType) {
      setFoutmelding("Kies eerst een restauranttype.");
      return;
    }

    if (gekozenDoelen.length !== maximumAantalDoelen) {
      setFoutmelding("Kies eerst precies 3 doelen.");
      return;
    }

    const alleStrategieenGekozen = strategieen.every(
      (strategie) => gekozenStrategie[strategie.naam],
    );

    if (!alleStrategieenGekozen) {
      setFoutmelding("Maak eerst een keuze bij alle 5 strategieën.");
      return;
    }

    setFoutmelding("");

    //checken wie het is
    const me = await fetch(apiUrl + "/auth/me", { credentials: "include" });
    const { teamId } = await me.json();

    if (!teamId) {
      setFoutmelding("Je zit nog niet in een team.");
      return;
    }

    if (!tijdIsOm) {
      const antwoord = await fetch(apiUrl + `/teams/${teamId}/startsituatie`, {
        method: "POST",
        credentials: "include",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ restauranttypeId: gekozenType.id }),
      });

      if (!antwoord.ok) {
        const fout = await antwoord.json().catch(() => null);

        let melding = "De startsituatie kon niet worden opgeslagen.";

        if (typeof fout === "string") {
          melding = fout;
        }

        setFoutmelding(melding);
        return;
      }
    }

    const gameChoices = {
      restauranttypeId: gekozenType.id,
      goals: gekozenDoelen,
      ...gekozenStrategie,
    };

    sessionStorage.setItem("gameChoices", JSON.stringify(gameChoices));
    navigate("/game");
  }

  return (
    <div className="startsituatie-pagina">
      <header>
        <div className="logo">PANDA RESTAURANT</div>
      </header>

      <Aftelklok
        deadline={deadline}
        resterendeSeconden={resterendeSeconden}
        tijdIsOm={tijdIsOm}
      />

      <main className="container">
        <section className="intro">
          <small>Restaurant simulatie</small>
          <h1>Start jouw eigen restaurant</h1>
          <p>
            In deze simulatie ben jij de eigenaar van een restaurant. Maak
            keuzes, houd je geld in de gaten en probeer jouw restaurant zo
            succesvol mogelijk te maken.
          </p>
        </section>

        <section className="panel">
          <h2>Jouw startsituatie</h2>
          <StartSituatie gekozenType={gekozenType} />
        </section>

        <section className="panel">
          <h2>Restaurant type</h2>
          <p className="description">
            Kies één type. Je startsituatie hangt af van het type dat je kiest.
          </p>

          {laden && (
            <p className="note" role="status">
              Restauranttypes laden…
            </p>
          )}

          {laadFout && (
            <p className="error" role="alert">
              {laadFout}
            </p>
          )}

          <div className="restaurantsoorten">
            {restauranttypes.map((restauranttype) => (
              <label className="restauranttype" key={restauranttype.id}>
                <input
                type="radio"
                name="restauranttype"
                value={restauranttype.id}
                checked={gekozenTypeId === restauranttype.id}
                disabled={tijdIsOm}
                onChange={() => setGekozenTypeId(restauranttype.id)}
                />
                <div>
                  <strong>{restauranttype.naam}</strong>
                  <span>{restauranttype.beschrijving}</span>
                </div>
              </label>
            ))}
          </div>
        </section>

        <section className="panel">
          <h2>Kies jouw doelen</h2>
          <p className="description">
            Kies 3 doelen die je tijdens het spel wilt behalen.
          </p>

          <div className="goal-list">
            {doelen.map((doel) => {
              const gekozen = gekozenDoelen.includes(doel.waarde);

              return (
                <label className="goal" key={doel.waarde}>
                  <input
                    type="checkbox"
                    name="goals"
                    value={doel.waarde}
                    checked={gekozen}
                    disabled={tijdIsOm || (!gekozen && maximumBereikt)}
                    onChange={() => wisselDoel(doel.waarde)}
                  />
                  <div>
                    <strong>{doel.titel}</strong>
                    <span>{doel.uitleg}</span>
                  </div>
                </label>
              );
            })}
          </div>

          <p className="note">
            {gekozenDoelen.length} van de 3 doelen gekozen.
          </p>
        </section>

        <section className="panel">
          <h2>Kies jouw strategie</h2>
          <p className="description">
            Kies per onderdeel één optie. Je keuzes bepalen hoe je restaurant
            wordt gerund.
          </p>

          <div className="strategy-list">
            {strategieen.map((strategie) => (
              <div className="strategy" key={strategie.naam}>
                <h3>{strategie.titel}</h3>
                <p className="strategy-description">{strategie.uitleg}</p>

                <div className="choices">
                  {strategie.opties.map((optie) => (
                    <label className="choice" key={optie.waarde}>
                      <input
                        type="radio"
                        name={strategie.naam}
                        value={optie.waarde}
                        checked={
                          gekozenStrategie[strategie.naam] === optie.waarde
                        }
                        disabled={tijdIsOm}
                        onChange={() =>
                          kiesStrategie(strategie.naam, optie.waarde)
                        }
                      />
                      <div>
                        <strong>{optie.titel}</strong>
                        <span>{optie.uitleg}</span>
                      </div>
                    </label>
                  ))}
                </div>
              </div>
            ))}
          </div>

          <p className="note">Per strategie kun je één keuze aanvinken.</p>
        </section>

        <section className="panel">
          <h2>Klaar om te beginnen?</h2>
          <p className="description">
            Controleer je doelen en strategie voordat je de simulatie start.
          </p>
          <button className="button" type="button" onClick={startSimulatie}>
            Start simulatie
          </button>
          <p className="error" aria-live="polite">
            {foutmelding}
          </p>
        </section>
      </main>

      <footer>Panda Restaurant Sim · Leer ondernemen door te simuleren</footer>
    </div>
  );
}
