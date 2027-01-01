import { useEffect, useState } from "react";
import { Navigate, Route, Routes } from "react-router";
import { bepaalBestemming, haalAccountOp } from "./account";

import Navigatiebalk from "./pages/Navigatiebalk";
import LoginPagina from "./pages/LoginPagina";
import JoinTeamPagina from "./pages/JoinTeamPagina";
import RegistratiePagina from "./pages/RegistratiePagina";
import GameSessieAanmakenPagina from "./pages/GameSessieAanmakenPagina";
import GameSessieOverzichtPagina from "./pages/GameSessieOverzichtPagina";
import TeambeheerPagina from "./pages/TeambeheerPagina";
import DashboardPagina from "./pages/DashboardPagina";
import TeamRestaurantPagina from "./pages/TeamRestaurantPagina";
import StartSituatiePagina from "./pages/StartSituatiePagina";
import VragenRondePagina from "./pages/VragenRondePagina";
import RanglijstPagina from "./pages/RanglijstPagina";
import Testpagina from "./pages/testpagina";

function BeschermdePagina({ pad, children }) {
    const [account, setAccount] = useState(undefined);
    const [fout, setFout] = useState(false);

    useEffect(() => {
        let actief = true;

        haalAccountOp()
            .then((gegevens) => {
                if (actief) {
                    setAccount(gegevens);
                }
            })
            .catch(() => {
                if (actief) {
                    setFout(true);
                }
            });

        return () => {
            actief = false;
        };
    }, []);

    if (fout) {
        return (
            <p role="alert">
                Aanmelding controleren lukt niet.
                Vernieuw de pagina om het opnieuw te proberen.
            </p>
        );
    }

    if (account === undefined) {
        return <p role="status">Aanmelding controleren…</p>;
    }

    const bestemming = bepaalBestemming(account);

    if (bestemming !== pad) {
        return <Navigate to={bestemming} replace />;
    }

    if (pad === "/join") {
        return children;
    }

    return (
        <div className="gameflow-layout">
            <Navigatiebalk
                isAdmin={pad === "/admin"}
                teamId={account.teamId}
            />

            <div className="gameflow-inhoud">{children}</div>
        </div>
    );
}

export default function App() {
    return (
        <Routes>
            <Route path="/" element={<LoginPagina />} />

            <Route
                path="/join"
                element={
                    <BeschermdePagina key="join" pad="/join">
                        <JoinTeamPagina />
                    </BeschermdePagina>
                }
            />

            <Route
                path="/admin"
                element={
                    <BeschermdePagina key="admin" pad="/admin">
                        <RegistratiePagina />
                    </BeschermdePagina>
                }
            />

            <Route
                path="/admin/gamesessies"
                element={
                    <BeschermdePagina key="gamesessie-aanmaken" pad="/admin">
                        <GameSessieAanmakenPagina />
                    </BeschermdePagina>
                }
            />

            <Route
                path="/admin/gamesessies/overzicht"
                element={
                    <BeschermdePagina key="gamesessie-overzicht" pad="/admin">
                        <GameSessieOverzichtPagina />
                    </BeschermdePagina>
                }
            />

            <Route
                path="/admin/gamesessies/:id/teams"
                element={
                    <BeschermdePagina key="teambeheer" pad="/admin">
                        <TeambeheerPagina />
                    </BeschermdePagina>
                }
            />

            <Route
                path="/admin/ranglijst"
                element={
                    <BeschermdePagina key="admin-ranglijst" pad="/admin">
                        <RanglijstPagina />
                    </BeschermdePagina>
                }
            />

            <Route
                path="/speler"
                element={
                    <BeschermdePagina key="speler" pad="/speler">
                        <DashboardPagina />
                    </BeschermdePagina>
                }
            />

            <Route
                path="/speler/team/:id"
                element={
                    <BeschermdePagina key="teamrestaurant" pad="/speler">
                        <TeamRestaurantPagina />
                    </BeschermdePagina>
                }
            />

            <Route
                path="/startsituatie"
                element={
                    <BeschermdePagina key="startsituatie" pad="/speler">
                        <StartSituatiePagina />
                    </BeschermdePagina>
                }
            />

            <Route
                path="/game"
                element={
                    <BeschermdePagina key="game" pad="/speler">
                        <VragenRondePagina />
                    </BeschermdePagina>
                }
            />

            <Route
                path="/speler/ranglijst"
                element={
                    <BeschermdePagina key="speler-ranglijst" pad="/speler">
                        <RanglijstPagina />
                    </BeschermdePagina>
                }
            />

            <Route
                path="/test"
                element={
                    <BeschermdePagina key="test" pad="/speler">
                        <Testpagina />
                    </BeschermdePagina>
                }
            />

            <Route path="*" element={<Navigate to="/" replace />} />
        </Routes>
    );
}