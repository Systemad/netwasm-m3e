# Registry architecture

## Authority

1. NetWasm and NetWasm.UI define runtime, lifecycle and AOT constraints. Use [native composition](https://github.com/matengo/NetWasm.UI/blob/b030c0a2005465e232878db2b61e6a509ab483fb/docs/components.md) and NwUi.Primitives.
2. Kit v0.2.0 defines [component conventions](https://github.com/matengo/NetWasm.UI.Kit/blob/v0.2.0/docs/components.md), [themes](https://github.com/matengo/NetWasm.UI.Kit/blob/v0.2.0/docs/theming.md), [Tailwind](https://github.com/matengo/NetWasm.UI.Kit/blob/v0.2.0/docs/tailwind.md) and [distribution](https://github.com/matengo/NetWasm.UI.Kit/blob/v0.2.0/docs/registry.md).
3. [Blueprint](../upstream/blueprint-api.md) defines requested behavior. Record differences in names, defaults, binding, async completion, cancellation and accessibility.
4. [Blaizio](../upstream/README.md) provides historical evidence for specific issues.

## Distribution

- Keep registry metadata in [registry.json](../../src/Components/registry.json). Each extension owns one PascalCase folder with a component.json and its .nwui or .cs sources. Use the NetWasmBlueprint source namespace. The CLI rewrites it under the consumer namespace.
- Reference Kit dependencies as `@nwui/<name>` in registryDependencies. Use local names within this registry. Dependencies on a third registry are unsupported. Verify installed sources in a fresh consumer.
- Prefer composition over copying upstream. Document any deliberate replacement with a distinct name and coexistence test. Never patch the bundled catalog or depend on unpublished shared projects.
- No component JavaScript. External registries install C# and template sources. Flag requirements for extra assets or unsupported browser behavior during planning.

## Implementation conventions

- Use .nwui for markup and C# for bindings or state. Use Slot, Prop<T>, Signal<T>, DefaultValue and OnValueChange following the closest Kit example. Use Field<T> where applicable. Keep user requests distinct from external updates. Dispose effects and handlers with their owner.
- Prefer native elements. Forward attributes last. For C# classes use Class plus Splat with the base classes. Expose data-slot and primitive state. Use Kit string variants with fallback defaults, literal Tailwind utilities, semantic tokens and logical directions. Avoid a separate theme, prefix or global radius API.
- Reuse Kit dialogs, focus behavior and placement. Test nested overlays, exit cleanup, touch and keyboard fallbacks. Evaluate Kit charts and accessible tables before extending chart types.
- Include XML summaries, examples and verification evidence alongside the [family record](../components/template.md). Kit repository site-generation steps apply only to changes made upstream.
