# Datadog Trace Visibility Troubleshooting Log

This document captures the end-to-end troubleshooting process we followed for:

- Logs visible in Datadog
- Traces not visible/linked from logs in Datadog APM

It includes all attempted approaches, runtime evidence, and the final fix.

## Initial Problem

- Logs were arriving in Datadog.
- APM traces were missing or not linked from logs (`Trace` tab showed `0`).
- Application logs initially used `HttpContext.TraceIdentifier` in log message text, which is not the OTel trace context.

## Baseline Architecture

- ASP.NET Core app -> OpenTelemetry Collector -> Datadog
- App exported logs/traces/metrics via OTLP to collector.
- Collector exported to Datadog.

## Debug Method Used

We used runtime-first debugging with:

- Collector runtime logs (`debug` exporter and collector telemetry logs)
- App runtime logs
- Reproduction loops after each config/code change

No fix was considered valid unless supported by runtime evidence.

## Approaches Tried

## 1) Verify whether traces were generated at all

### Change

- Added temporary instrumentation in app/controller startup and request flow.

### Evidence

- Collector logs showed `ResourceTraces` and `GET WeatherForecast <trace-id> <span-id>` entries.
- Trace export requests to Datadog endpoint were visible.

### Result

- **Confirmed** traces were being generated and exported from collector.

---

## 2) Fix incorrect app log TraceId usage

### Change

- Replaced `HttpContext.TraceIdentifier` usage in log text with OTel `Activity`-based values in log messages.

### Evidence

- Collector log records showed matching OTel `TraceId`/`SpanId` in emitted logs.

### Result

- **Improved log correctness**, but by itself did not fully solve Datadog linking.

---

## 3) Add/experiment with custom Datadog-style IDs in app logs

### Change

- Added calculated decimal IDs and custom fields (`DdTraceId`, `DdSpanId`, `dd_trace_id`, etc.) in logs.

### Evidence

- Some custom fields appeared depending on Datadog remapper behavior.
- In several cases source fields disappeared after remapping (expected remapper consume behavior).

### Result

- **Partially useful for diagnosis**, but not the core durable fix.

---

## 4) Remapper experiments in Datadog

### Change

- Tried Trace/Span remappers with multiple sources:
  - `TraceId` / `SpanId`
  - `otel.trace_id` / `otel.span_id`
  - `dd_trace_id` / `dd_span_id`
  - temporary remap copy fields

### Evidence

- Correlation sometimes worked either way.
- Remappers could hide source fields from final log view.

### Result

- **Not the root cause** by itself.
- Confirmed remapper behavior differences, but issue persisted until unified tagging/exporter path was stabilized.

---

## 5) Unified service tagging alignment

### Change

- Added collector `resource` processor to upsert:
  - `deployment.environment.name` from `DD_ENV`
- Applied it to logs/traces/metrics pipelines.
- Ensured `DD_ENV` was passed to collector through `docker-compose`.

### Evidence

- Collector runtime output showed telemetry resources carrying:
  - `service.name`
  - `service.version`
  - `deployment.environment.name=dev`

### Result

- **Important prerequisite fix**, aligned with Datadog correlation requirements.

---

## 6) Switch collector exporter to native Datadog exporter

### Change

- Replaced `otlphttp` Datadog export path with native `datadog` exporter:
  - `api.key`
  - `api.site` (`DD_SITE`)

### Evidence

- Traces and logs remained exported.
- Correlation behavior became stable with unified tags and standard OTel context.

### Result

- **Part of final stable solution**.

---

## What Finally Fixed It

The final working setup was the combination of:

1. **Unified service tagging properly set** on all signals:
   - `service.name`
   - `service.version`
   - `deployment.environment.name` (mapped to Datadog `env`)
2. **Collector using native `datadog` exporter** with correct `DD_SITE`
3. **Standard OTel trace context present in logs** (`otel.trace_id`, `otel.span_id`)
4. Optional Datadog remapper tuning based on preferred UI behavior

In this state, traces were visible in APM and logs attached to traces.

## Final Configuration Notes

- If remappers are disabled and correlation still works, it is fine to keep them disabled (simpler pipeline).
- If remappers are enabled, source fields may disappear in final log view.
- Numeric Datadog trace IDs in UI are expected and can still represent correctly correlated traces.

## Cleanup Performed

After success was confirmed:

- Removed all temporary debug instrumentation from app code.
- Removed temporary debug logger helper file.
- Removed collector debug exporter/verbosity settings.
- Kept only production-relevant telemetry configuration.

## Reference Docs

- [Correlate OpenTelemetry Data](https://docs.datadoghq.com/opentelemetry/correlate/)
- [Correlate OpenTelemetry Traces and Logs](https://docs.datadoghq.com/opentelemetry/correlate/logs_and_traces/)
