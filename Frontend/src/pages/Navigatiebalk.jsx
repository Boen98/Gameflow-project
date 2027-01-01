import { useState } from "react";
import { NavLink, useNavigate } from "react-router";
import { logUit } from "../account";
import "./navigatiebalk.css";

const adminLinks = [
    { naar: "/admin", tekst: "Spelers aanmaken", exact: true },
    { naar: "/admin/gamesessies", tekst: "Gamesessie aanmaken", exact: true },
    { naar: "/admin/gamesessies/overzicht", tekst: "Teambeheer", exact: true },
    { naar: "/admin/ranglijst", tekst: "Ranglijst", exact: true },
];

export default function Navigatiebalk({ isAdmin, teamId }) {
    const spelerLinks = [
        { naar: "/speler", tekst: "Dashboard", exact: true },
        { naar: `/speler/team/${teamId}`, tekst: "Mijn restaurant", exact: true },
        { naar: "/startsituatie", tekst: "Startsituatie", exact: true },
        { naar: "/game", tekst: "Vragenronde", exact: true },
        { naar: "/speler/ranglijst", tekst: "Ranglijst", exact: true },
    ];

    const links = isAdmin ? adminLinks : spelerLinks;

    const navigate = useNavigate();
const [uitloggenBezig, setUitloggenBezig] = useState(false);
const [uitlogfout, setUitlogfout] = useState("");

async function uitloggen() {
    setUitloggenBezig(true);
    setUitlogfout("");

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
            {links.map(({ naar, tekst, exact }) => (
                <NavLink key={naar} to={naar} end={exact}>
                    {tekst}
                </NavLink>
            ))}
            <button type="button"  className="gameflow-uitlogknop"  onClick={uitloggen}disabled={uitloggenBezig}
            > {uitloggenBezig ? "Uitloggen…" : "Uitloggen"}
            </button>

            {uitlogfout && <p role="alert">{uitlogfout}</p>}
        </nav>
    );
}