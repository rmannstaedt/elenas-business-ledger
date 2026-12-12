# Implementation Plan: <short-topic>

Status: Active
Created: YYYY-MM-DD
Last updated: YYYY-MM-DD
Owner/context: <human/project/context>

## Related Docs And Standards

- `AGENTS.md`
- `.agents/project-profile.md`
- `.agents/standards/<relevant-standard>.md`

## Related Skills

- `implementation-plan` when this plan describes non-trivial feature/bug/migration work
- `refactor-planning` when this plan describes structural refactoring
- `plan-runner` to execute this plan stage by stage
- `code-review` when implementation is non-trivial or risk-bearing
- `documentation-refresh` when durable docs/context change
- `architecture-review` when ownership, topology, or dependency direction changes
- `ui-review` when UI behavior changes

## Goal

## Non-Goals

## Assumptions

## Current Problem / Current State

## Desired End State

## Behavior-Preserving Boundary

The following must remain unchanged unless this plan explicitly says otherwise:

- user-visible behavior:
- public APIs / CLI / UI contracts:
- durable file formats / artifacts / logs / reports:
- database schema / migrations / persistence behavior:
- security / trust boundaries:
- error handling / failure reporting:
- performance/resource characteristics:

## Intentional Behavior Changes

List approved behavior changes, if any.

## Affected Files, Projects, Commands, Docs, Schemas, Or Artifacts

## Risks And Mitigations

## Open Questions

- [ ] Question:
  - Recommended/default answer:
  - Alternatives:
  - Why it matters:
  - Exact answer needed:

## Staged Implementation Plan

### Stage 1: <name>

Type: implementation / test / verification / review / documentation / decision / cleanup
Status: Not started

Goal:

Affected files/classes/schemas/commands/UI surfaces:

Concrete steps:

Behavior that must remain unchanged:

Tests to add/update:

Verification commands/manual checks:

Risks:

Rollback point:

Stop/review criteria:

Documentation impact:

Follow-on actions:

Runner may continue automatically after this stage: yes / no. If no, blocking action required:

## Verification Strategy

List build, test, analyzer, migration, UI automation, manual scenario, and acceptance checks.

## Follow-On Review And Documentation

- Code review required: yes / no — reason:
- Architecture review required: yes / no — reason:
- UI review required: yes / no — reason:
- Documentation refresh required: yes / no — reason:

## Review Stop Points

## Final User Test Instructions

Post-completion user test: mandatory.

Prerequisites/setup:

Exact user actions or commands:

Expected successful result:

Expected failure/safety result, if relevant:

Where to inspect artifacts, reports, logs, database state, or UI state:

Cleanup/reset instructions:

## Completion Log

- YYYY-MM-DD:
  - Stage:
  - Files changed:
  - Summary:
  - Tests/verification run:
  - Results:
  - Deviations:
  - Risks/open questions:
