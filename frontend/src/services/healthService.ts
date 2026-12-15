const API_BASE_URL = import.meta.env.VITE_API_BASE_URL;

export interface HealthResponse {
  status: string;
  message: string;
  version: string;
}

export async function getHealth(): Promise<HealthResponse> {
  const response = await fetch(`${API_BASE_URL}/api/health`);

  if (!response.ok) {
    throw new Error("Backend connection failed");
  }

  return response.json();
}