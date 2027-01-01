import { useState } from "react";
import { NavLink, useNavigate } from "react-router";
import { logUit } from "../account";
import "./navigatiebalk.css";

const adminLinks = [
    { naar: "/admin", tekst: "Spelers aanmaken" },
    { naar: "/admin/gamesessies", tekst: "Gamesessie aanmaken" },
    { naar: "/admin/gamesessies/overzicht", tekst: "Teambeheer" },
    { naar: "/admin/ranglijst", tekst: "Ranglijst" },
];

export default function Navigatiebalk({ isAdmin, teamId }) {
    const navigate = useNavigate();
    const [uitloggenBezig, setUitloggenBezig] = useState(false);
    const [uitlogfout, setUitlogfout] = useState("");

    const spelerLinks = [
        { naar: "/speler", tekst: "Mijn Restaurant" },
        { naar: `/speler/team/${teamId}`, tekst: "Mijn team" },
        { naar: "/startsituatie", tekst: "Startsituatie" },
        { naar: "/game", tekst: "Vragenronde" },
        { naar: "/speler/ranglijst", tekst: "Ranglijst" },
    ];

    const links = isAdmin ? adminLinks : spelerLinks;

    async function uitloggen() {
        setUitlogfout("");
        setUitloggenBezig(true);

        try {
            await logUit();
            navigate("/", { replace: true });
        } catch (error) {
            setUitlogfout(error.message);
        } finally {
            setUitloggenBezig(false);
        }
    }

    return (
        <nav
            className="gameflow-zijbalk"
            aria-label={isAdmin ? "Adminnavigatie" : "Spelernavigatie"}
        >
            {links.map(({ naar, tekst }) => (
                <NavLink key={naar} to={naar} end>
                    {tekst}
                </NavLink>
            ))}

            <div className="gameflow-zijbalk__onderaan">
                {uitlogfout && <p role="alert">{uitlogfout}</p>}

                <button
                    type="button"
                    className="gameflow-uitlogknop"
                    onClick={uitloggen}
                    disabled={uitloggenBezig}
                >
                    {uitloggenBezig ? "Uitloggen…" : "Uitloggen"}
                </button>
            </div>
        </nav>
    );
}