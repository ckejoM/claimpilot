# ClaimPilot

AI-native, polyglot insurance claims processing platform built to demonstrate production-grade system design. An ASP.NET Core domain service owns policies, claims, payouts, and append-only audit logs, while a Python FastAPI + LangGraph service handles hybrid RAG over policy documents (with citations and refusal), multi-agent triage, and guardrails—connected via RabbitMQ with retry, Dead-Letter Queue, and idempotency.

## Architecture

```mermaid
flowchart LR
    UI["Angular UI\n(Submit + HITL Review)"] --> GW["YARP API Gateway\n(.NET)"]
    GW --> CORE[".NET Core Domain Service\n(Claims, Policies, Payouts, Audit)"]
    CORE --> PG[("PostgreSQL\n(ACID, Idempotency)")]
    CORE --> REDIS[("Redis\n(Cache, Locks, Live Status)")]
    CORE -- "ClaimSubmitted" --> RMQ[["RabbitMQ\n(Retry + DLQ)"]]
    RMQ --> AI["Python FastAPI AI Service\n(LangGraph Agents + Guardrails)"]
    AI -- "ClaimAnalyzed" --> RMQ
    AI --> QDRANT[("Qdrant\n(Hybrid RAG: Dense + BM25)")]
    AI --> MCP["Custom MCP Server\n(Policy & Fraud Tools)"]
    MCP --> CORE
    GW -. "OTel Traces" .-> OBS["OpenTelemetry + Langfuse"]
    CORE -. "OTel Traces" .-> OBS
    AI -. "LLM & OTel Traces" .-> OBS
```

## Status

**Milestone 1 in progress:** monorepo scaffolding, local infrastructure (`docker-compose`), service skeletons, and CI pipeline.