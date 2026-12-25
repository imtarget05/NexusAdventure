# NexusAdventure — Deployment Guide

## CI/CD
- `.github/workflows/nexus-core-checks.yml` runs on GitHub Actions using .NET 8 (no Unity license required).
- `.github/workflows/unity.yml` runs manually via `workflow_dispatch` with valid GameCI activation secrets.

## Standalone Build
Open in Unity `6000.3.10f1`, run `NexusAdventure > Generate Demo Scene`, and build via `File > Build Profiles` (or the Editor build hook).
