# Ledger Plan and Solution Guidance

## Applicability

Use this guidance when running plans in Elena’s Business Ledger. Use the repository’s
[planning conventions](../../../../AGENTS.md#persistent-implementation-plans)
and [project profile](../../../project-profile.md) for applicable verification commands and project constraints.

## Visual Studio plan entries

[ElenasBusinessLedger.sln](../../../../ElenasBusinessLedger.sln) lists plans under **Project Guidance > .agents > implementation-plans**.
When adding a plan or moving an indexed plan, put its solution item in the folder that matches its on-disk status.
Update both sides of the solution item’s path mapping. Verify the destination exists, the obsolete path is gone,
and the entry appears only once in the appropriate solution folder.
