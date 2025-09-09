# Platform Dual-Write POC

This repository is a proof of concept (POC) demonstrating a dual-write strategy: every write operation is applied to both the new Core system and an existing Legacy system. The goal is to validate patterns for safe coexistence and migration while minimizing risk to ongoing operations in the legacy stack.

## Why dual-write?

- Enable progressive migration to a new Core without a disruptive cut-over.
- Keep Legacy operational while building confidence in Core data/model fidelity.
- Provide a path for verification, reconciliation, and eventual decommissioning of Legacy.

## High-level architecture

- API layer exposes versioned endpoints for application features.
- Application layer orchestrates the write flow and safeguards consistency.
- Infrastructure layer connects to two independent data stores:
  - Core (new system of record)
  - Legacy (existing/old system)
- The write pipeline uses an operation identifier and a reservation/finalization pattern to reduce the risk of partial writes and improve idempotency.
- Reads typically come from Core; writes are applied to both Core and Legacy.

Note: This POC does not use a distributed transaction across databases. Instead, it leans on coordination, idempotency, and compensation strategies where appropriate.

## Getting started

### Prerequisites
- .NET SDK 9.0+
- Accessible data stores for both Core and Legacy (e.g., SQL Server instances or your chosen providers)
- Valid connection strings for both systems

### Configuration

Set the following connection strings via appsettings.json or environment variables:

- ConnectionStrings:Core
- ConnectionStrings:Legacy

Example appsettings.json snippet:
