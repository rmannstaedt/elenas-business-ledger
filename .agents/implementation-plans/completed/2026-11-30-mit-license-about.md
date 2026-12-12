# MIT license and About dialog

Status: Completed
Created: 2026-11-30
Last updated: 2026-11-30
Owner/context: Ruben requested MIT licensing and a clickable About entry.

## Goal

Add the standard MIT text to the source repository and include it in published builds. Make the same text available offline from the existing Application menu's About command. Preserve the existing product name, assembly version display, installer identity, and application data.

The source and installer remain local until a separate publishing action. The MIT notice covers the Ledger's own software and documentation. Dependencies keep their respective licenses. The notice uses the maintainer's name from the project's author history.

## Related material

See AGENTS.md, the WPF and UI standards, the README, and the existing About launcher and installer build. Apply implementation-plan, plan-runner, UI review, and documentation refresh.

## Stages

1. **Notice and packaging.** Add a root LICENSE with the official MIT text and include it as both an embedded resource and a readable file in Windows publish output. Link the notice from the README and scope it to the Ledger.
2. **About surface and verification.** Keep the existing menu command and replace its simple information box with a dialog that shows the version and expandable MIT text. Check the real WPF control, compile the solution, run the Release tests, and build a test installer in a disposable copy to verify the notice enters the payload. Add the durable change to the project handoff and close the plan.

Both stages can continue once their verification passes. No blocking user action is required. If a candidate fails, keep the current release artifact and fix the source in place.

## Final user test

Launch the Ledger from Visual Studio. Open **Application > About Elena's Business Ledger**, expand **MIT License**, and confirm the text is selectable and can be scrolled. Collapse it again or close the dialog with **Close** or Escape. No test data or Google connection is needed.

## Completion log
- 2026-11-30. Added the MIT notice, linked it from the README, and validated the App resource and publish inputs. No blocking user action.
- 2026-11-30. Added the offline MIT disclosure and verified the expanded WPF control with a regression test. All 453 Release tests passed. A disposable installer compiled with the license file in its payload. The README documents the About path and installed filename. No blocking user action.
