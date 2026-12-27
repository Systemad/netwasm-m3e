# Verification

Run locally from repo root (no `dotnet publish` required during dev):

```sh
# 1. Build registry JSON
dotnet nwui registry build src/Components artifacts/registry

# 2. Unit, manifest, logical-property & CLI install tests
dotnet run --project tests/NetWasmBlueprint.Tests/NetWasmBlueprint.Tests.csproj -c Release

# 3. Playwright live interaction + axe-core WCAG AA scan (light, dark, RTL)
dotnet run --project tests/NetWasmBlueprint.BrowserTests/NetWasmBlueprint.BrowserTests.csproj -c Release -- --treenode-filter "/*/*/AccessibilityTests/*"
```
