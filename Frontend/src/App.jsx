import { useEffect, useState } from "react";
import { Link, Navigate, Route, Routes, useNavigate } from "react-router";
import { haalBestemmingOp, logUit } from "./account";

import JoinTeamPagina from "./pages/JoinTeamPagina";
import LoginPagina from "./pages/LoginPagina";
import RegistratiePagina from "./pages/RegistratiePagina";
import Testpagina from "./pages/testpagina";
import GameSessieAanmakenPagina from "./pages/GameSessieAanmakenPagina";
import StartSituatiePagina from "./pages/StartSituatiePagina";
import VragenRondePagina from "./pages/VragenRondePagina";

function UitlogKnop() {
  const navigate = useNavigate();
  const [bezig, setBezig] = useState(false);
  const [fout, setFout] = useState("");

  async function uitloggen() {
    setFout("");
    setBezig(true);

    try {
      await logUit();
      navigate("/", { replace: true });
    } catch (error) {
      setFout(error.message);
    } finally {
      setBezig(false);
    }
  }

  return (
    <div>
      <button type="button" onClick={uitloggen} disabled={bezig}>
        {bezig ? "Uitloggen…" : "Uitloggen"}
      </button>
      {fout && <p role="alert">{fout}</p>}
    </div>
  );
}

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

  return (
  <>
    {pad === "/speler" && <UitlogKnop />}
    {children}
  </>
);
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
        path="/test" element={
          <BeschermdePagina key="test" pad="/speler">
              <Testpagina />
          </BeschermdePagina>
      } />

      <Route
        path="/test"
        element={<Navigate to="/speler" replace />}
      />
    </Routes>
  );
}