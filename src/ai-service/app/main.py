from fastapi import FastAPI
from pydantic import BaseModel

app = FastAPI(title="ClaimPilot AI Service", version="0.1.0")


class HealthResponse(BaseModel):
    status: str
    service: str


@app.get("/health", response_model=HealthResponse)
def health() -> HealthResponse:
    return HealthResponse(status="healthy", service="ai-service")


@app.get("/api/ai/ping")
def ping() -> dict[str, str]:
    return {"service": "ai-service", "status": "ok"}
