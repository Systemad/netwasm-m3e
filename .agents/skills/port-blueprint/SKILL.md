---
name: port-blueprint
description: Evaluate Blueprint coverage in NetWasm.UI.Kit, plan registry extensions, or implement and verify an explicitly requested family.
---

Read the [guide](../../../docs/porting-guidelines/README.md), [architecture](../../../docs/architecture/README.md) and [ledger](../../../docs/upstream/README.md).

1. Inspect the pinned Kit catalog, source, primitives and tests first. Recommend direct use when sufficient.
2. Compare Blueprint API references and pinned implementation. Record missing behavior, async semantics, accessibility and evidence gaps in the [family record](../../../docs/components/template.md).
3. Plan the smallest extension with registry dependencies and a consumer test matrix. Stop for planning or review requests.
4. Only for explicit implementation requests, follow the Kit conventions and official registry builder. Verify installation, lifecycle and browser behavior against the [checks](../../../docs/porting-guidelines/verification.md).
5. Report revisions, supported behavior, differences, commands and skipped checks. Keep incomplete evidence pending. Never publish automatically.
