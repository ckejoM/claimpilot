# ADR-001: Polyglot Architecture and Service Boundaries

- **Status:** Accepted
- **Date:** 2026-12-27

## Context
ClaimPilot processes insurance claims end-to-end: managing financial state (policies, claims, payouts, audit logs) while running AI-native document analysis (hybrid RAG over policy clauses, multi-agent triage, guardrails). A single-language monolith would either force AI/LLM orchestration into a weaker ecosystem or put transactional financial state into a looser runtime.

## Decision
We split the backend into two services behind a single **YARP API Gateway (.NET)**:
1. **Core Domain Service (ASP.NET Core + PostgreSQL):** Owns policies, claims, state transitions, payouts, idempotency keys, and append-only audit logs.
2. **AI Service (Python FastAPI + LangGraph + Qdrant):** Owns policy document ingestion, hybrid RAG with citations/refusal, multi-agent triage, and evaluation harnesses.
3. **Async Communication (RabbitMQ):** Decouples fast HTTP claim submission from slow, failure-prone LLM processing (5–30s) using retries, Dead-Letter Queues, and idempotent consumers.
4. **Database Isolation:** The AI service never reads PostgreSQL directly; domain lookups go through a dedicated **MCP Server** talking to the Core API.

## Consequences
**Positive:**
- Each runtime plays to its strengths (.NET for transactional domain integrity, Python for AI/RAG/evals).
- Independent scaling and failure isolation: an LLM provider outage queues work in RabbitMQ instead of blocking claim submissions.
- Clean monorepo allows atomic contract changes between `.NET` publishers and `Python` consumers.

**Tradeoffs:**
- Higher operational complexity (two runtimes, message broker, distributed tracing required via OpenTelemetry).
- Eventual consistency between claim submission and AI analysis completion, handled explicitly via claim status transitions and live UI updates.