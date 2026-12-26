# Registry baseline

.NET SDK 11.0.100 and local NwUi.Cli 0.2.0. Tool restore and catalog listing verified on Windows. The empty registry has no consumer build or performance measurements.

## Published Showcase

Measure a published Release consumer before and after installing the extension. Keep the fixture, machine and browser identical. Record workload and deviations separately from functional tests.

- Startup follows [NetWasm.UI runner](https://github.com/matengo/NetWasm.UI/blob/b030c0a2005465e232878db2b61e6a509ab483fb/benchmarks/Runner/Program.cs) and [startup marker](https://github.com/matengo/NetWasm.UI/blob/b030c0a2005465e232878db2b61e6a509ab483fb/benchmarks/NetWasmBench/app.mjs). Mark readiness after app.start(). Discard the first and last of ten fresh contexts and report the median of eight.
- Size uses the same runner. Record raw and Brotli SmallestSize response bodies for HTTP 200 through network idle. Separate Wasm and total bytes.
- For paint follow [Blaizio firstpaint](https://github.com/james-j-li/blaizio-netwasm/blob/c1e76b83d842b56bf7be1f57ae2a3c8f4e575b80/bench/firstpaint.mjs). Report median FCP and LCP across five cold runs per profile. Document the actual target and clock boundaries for any readiness metric. Do not infer input latency from DOM readiness.
