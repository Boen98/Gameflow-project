import "./startscherm.css";
import { useState } from "react";
import { apiUrl, haalBestemmingOp } from "../account";
import { useNavigate } from "react-router";

export default function JoinTeamPagina() {
  const [gamesessie, setGamesessie] = useState("");
  const [teamcode, setTeamcode] = useState("");
  const [foutmelding, setFoutmelding] = useState("");
  const navigate = useNavigate();

  async function joinTeam(event) {
    // Voorkomt dat het versturen van het formulier de pagina herlaadt.
    event.preventDefault();

    if (
      !Number.isInteger(Number(gamesessie)) || Number(gamesessie) <= 0 ||
      teamcode.length !== 4
    ) {
      return;
    }

    try {
      setFoutmelding("");
      const response = await fetch(apiUrl + "/teams/join", {
        method: "POST",
        credentials: "include",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ teamcode: teamcode.toUpperCase(), gamecode: Number(gamesessie) }),
      });

      if (!response.ok) {
        const antwoord = await response.json().catch(() => null);
        setFoutmelding(typeof antwoord === "string" ? antwoord : "Je kon niet aan dit team worden toegevoegd.");
        return;
      }

      const bestemming = await haalBestemmingOp();
      if (bestemming === "/join") {
        setFoutmelding("Je spelersrol is nog niet zichtbaar. Log opnieuw in.");
        return;
      }

      navigate(bestemming, { replace: true });
    } catch (error) {
      setFoutmelding(error.message);
    }
  }

  async function uitloggen() {
    try {
      setFoutmelding("");
      const response = await fetch(apiUrl + "/auth/logout", {
        method: "POST",
        credentials: "include",
      });

      if (!response.ok) {
        const data = await response.text();
        setFoutmelding(data || "Uitloggen is mislukt.");
        return;
      }

      navigate("/", { replace: true });
    } catch (error) {
      setFoutmelding(error.message);
    }
  }

  return (
    <div className="vakje">
      <div className="logo">
        <h1 className="gamenaam">
          Panda
          <br />
          <span className="titeldeel">Restaurant Sim</span>
        </h1>
      </div>

      <form onSubmit={joinTeam}>
        <div className="buttons">
          <div className="invoercontainer">
            <input
              type="text"
              className="invoer"
              placeholder="gamesessie"
              value={gamesessie}
              onChange={(event) => setGamesessie(event.target.value)}
              maxLength={5}
            />

            <input
              type="text"
              className="invoer"
              placeholder="teamcode"
              value={teamcode}
              onChange={(event) => setTeamcode(event.target.value.toUpperCase())}
              maxLength={4}
            />

            {foutmelding && (
              <p
                style={{
                  color: "#ff4d4d",
                  fontSize: "13px",
                  textAlign: "center",
                  margin: 0,
                }}
              >
                {foutmelding}
              </p>
            )}
          </div>

          <div className="verderbutton">
            <button type="submit">Join</button>
            <button type="button" onClick={uitloggen}>Uitloggen</button>
          </div>
        </div>
      </form>
    </div>
  );
}
