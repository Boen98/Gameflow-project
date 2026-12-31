import { useEffect, useState } from "react";
import { Link, Navigate, Route, Routes } from "react-router";
import { haalBestemmingOp } from "./account";

import JoinTeamPagina from "./pages/JoinTeamPagina";
import LoginPagina from "./pages/LoginPagina";
import RegistratiePagina from "./pages/RegistratiePagina";
import Testpagina from "./pages/testpagina";
import GameSessieAanmakenPagina from "./pages/GameSessieAanmakenPagina";
import StartSituatiePagina from "./pages/StartSituatiePagina";
import VragenRondePagina from "./pages/VragenRondePagina";
import TeambeheerPagina from "./pages/TeambeheerPagina";
import DashboardPagina from "./pages/DashboardPagina";
import GameSessieOverzichtPagina from "./pages/GameSessieOverzichtPagina";
import TeamRestaurantPagina from "./pages/TeamRestaurantPagina";

function BeschermdePagina({ pad, children }) {
    const [bestemming, setBestemming] = useState(null);
    const [fout, setFout] = useState(false);

    useEffect(() => {
        let actief = true;

        haalBestemmingOp()
            .then((route) => {
                if (actief) {
                    setBestemming(route);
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

    if (bestemming === null) {
        return <p role="status">Aanmelding controleren…</p>;
    }

    if (bestemming !== pad) {
        return <Navigate to={bestemming} replace />;
    }

    return children;
}

export default function App() {
    return (
        <Routes>
            <Route
                path="/"
                element={<LoginPagina />}
            />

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
                        <>
                            <Link to="/admin/gamesessies">
                                Gamesessie aanmaken
                            </Link>
                            <Link to="/admin/gamesessies/overzicht">Alle gamesessies</Link>

                            <RegistratiePagina />
                        </>
                    </BeschermdePagina>
                }
            />

            <Route
                path="/admin/gamesessies"
                element={
                    <BeschermdePagina key="gamesessies" pad="/admin">
                        <GameSessieAanmakenPagina />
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
                path="/test"
                element={
                    <BeschermdePagina key="test" pad="/speler">
                        <Testpagina />
                    </BeschermdePagina>
                }
            />

            <Route
                path="*"
                element={<Navigate to="/" replace />}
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
    path="/admin/gamesessies/overzicht"
    element={
        <BeschermdePagina key="gamesessie-overzicht" pad="/admin">
            <GameSessieOverzichtPagina />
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
        </Routes>

        
    );
}