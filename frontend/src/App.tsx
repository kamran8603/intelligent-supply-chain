import { useEffect, useState } from "react";
import { getHealth } from "./services/healthService";
import type { HealthResponse } from "./services/healthService";

function App() {
  const [health, setHealth] = useState<HealthResponse | null>(null);
  const [error, setError] = useState("");

  useEffect(() => {
    getHealth()
      .then(setHealth)
      .catch((err) => setError(err.message));
  }, []);

  return (
    <div style={{ padding: "40px" }}>
      <h1>Intelligent Supply Chain</h1>

      <h2>Backend Connection Status</h2>

      {error && <p style={{ color: "red" }}>{error}</p>}

      {!health && !error && <p>Connecting to backend...</p>}

      {health && (
        <div>
          <p style={{ color: "green" }}>
            Backend Connected Successfully
          </p>
          <p>Status: {health.status}</p>
          <p>Message: {health.message}</p>
          <p>Version: {health.version}</p>
        </div>
      )}
    </div>
  );
}

export default App;