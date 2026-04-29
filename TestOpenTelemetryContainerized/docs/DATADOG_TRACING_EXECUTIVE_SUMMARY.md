# Datadog Tracing Issue - Executive Summary

## Objective

Resolve the issue where:

- logs were visible in Datadog,
- but traces were not visible in APM, and
- logs were not reliably attached to traces.

## Impact

- Limited end-to-end observability.
- Inability to pivot from error logs to trace context during incident analysis.

## What We Tested

1. **Trace generation verification**
   - Confirmed the app and collector were generating/exporting traces.
2. **Log context correction**
   - Replaced request identifier usage with OpenTelemetry activity trace/span context in logs.
3. **Custom trace/span fields**
   - Tested Datadog-style ID fields and scoped log fields for correlation.
4. **Datadog remapper configurations**
   - Tested Trace/Span remappers with `otel.trace_id`/`otel.span_id` and related fields.
5. **Unified service tagging**
   - Ensured `service.name`, `service.version`, and environment tagging were present across signals.
6. **Exporter change**
   - Switched from generic OTLP HTTP export path to the native OpenTelemetry Collector `datadog` exporter.

## Final Root Cause and Fix

The issue was primarily resolved by enforcing **Datadog correlation prerequisites** and using a **Datadog-native export path**:

- Unified service tagging was consistently present for logs and traces (`env`, `service`, `version` via OTel resource attributes).
- Collector exporter was changed to native `datadog` with correct site and API key configuration.

After these changes, traces became visible in APM and logs attached correctly to traces.

## Current Operational Recommendation

- Keep the current unified tagging and native `datadog` exporter configuration.
- Remappers are optional if correlation already works.
  - With remappers disabled, Datadog may display numeric trace IDs (expected).
  - With remappers enabled, source OTel fields may be consumed/hidden (also expected).

## Outcome

- Trace visibility in Datadog APM: **restored**
- Log-to-trace correlation: **working**
- Temporary debug instrumentation: **cleaned up**

## Detailed Record

For full chronology, evidence, and all attempted approaches, see:

- `TestOpenTelemetryContainerized/DATADOG_TRACING_TROUBLESHOOTING.md`
