# NetWasmBlueprint

- Use the official NetWasm.UI.Kit extension registry format. Read [architecture](docs/architecture/README.md) and [upstream revisions](docs/upstream/README.md).
- For family work use [port-blueprint](.agents/skills/port-blueprint/SKILL.md) and the [guide](docs/porting-guidelines/README.md). Planning stops after step 3. Inventory entries never authorize implementation.
- Check Kit coverage first. Prefer official dependencies and NwUi.Primitives. Keep the upstream CLI, Tailwind pipeline and theme intact.
- Follow the [build](README.md#verify-tooling) and [verification matrix](docs/porting-guidelines/verification.md). Use TUnit and Playwright .NET for consumer tests. Report blocked checks. Never mark a family accepted without evidence.
- Keep generated output in artifacts/. Do not publish or start CI unless requested.
