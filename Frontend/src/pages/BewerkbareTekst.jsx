import { useState } from "react";

export default function BewerkbareTekst({ waarde, onOpslaan, maxLengte = 30 }) {
    const [bewerken, setBewerken] = useState(false);
    const [tekst, setTekst] = useState(waarde);

    function starten() {
        setTekst(waarde);
        setBewerken(true);
    }

    async function opslaan() {
        const schoon = tekst.trim();

        if (schoon === "" || schoon === waarde) {
            setBewerken(false);
            return;
        }

        const gelukt = await onOpslaan(schoon);
        if (gelukt) {
            setBewerken(false);
        }
    }

    function toetsIngedrukt(event) {
        if (event.key === "Enter") opslaan();
        if (event.key === "Escape") setBewerken(false);
    }

    if (!bewerken) {
        return (
            <span className="bewerkbaar" onClick={starten} title="Klik om te bewerken">
                {waarde}
            </span>
        );
    }

    return (
        <input
            className="bewerk-input"
            value={tekst}
            maxLength={maxLengte}
            autoFocus
            onChange={(e) => setTekst(e.target.value)}
            onKeyDown={toetsIngedrukt}
            onBlur={opslaan}
        />
    );
}