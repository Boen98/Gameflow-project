import "./ranglijst.css";

export default function RanglijstPagina() {
    return (
        <main className="ranglijst-pagina">
            <h1>Ranglijst</h1>

            <div className="ranglijst-tabelvak">
                <table className="ranglijst-tabel" aria-label="Ranglijst van teams">
                    <thead>
                        <tr>
                            <th scope="col">Positie</th>
                            <th scope="col">Team</th>
                            <th scope="col">Totaalpunten</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr>
                            <td colSpan={3}>
                                Er zijn nog geen rondescores beschikbaar.
                            </td>
                        </tr>
                    </tbody>
                </table>
            </div>
        </main>
    );
}