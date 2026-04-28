# TestOpenTelemetryContainerized with OpenTelemetry Collector

This sample runs a containerized .NET Web API together with an OpenTelemetry Collector.
The app sends telemetry to the collector over OTLP, and the collector forwards it to Datadog.

## Architecture

- `app` service: ASP.NET Core API (`TestOpenTelemetryContainerized`)
- `otel-collector` service: OpenTelemetry Collector Contrib
- telemetry flow: `app -> otel-collector -> Datadog`

## Prerequisites

- Docker Desktop with Compose v2
- Datadog API key

## Configuration

1. Copy `.env.example` to `.env`.
2. Set your Datadog API key in `.env`.

Example:

```env
DD_API_KEY=your_real_datadog_api_key
DD_OTLP_ENDPOINT=https://otlp.datadoghq.com
```

## Build and Run

From `TestOpenTelemetryContainerized` directory:

```bash
docker compose up --build
```

API endpoint:

- `http://localhost:8080/weatherforecast`

Stop and clean up:

```bash
docker compose down
```

## Verify Telemetry

1. Call the API endpoint a few times.
2. Check collector logs:

```bash
docker compose logs -f otel-collector
```

3. In Datadog, confirm telemetry for service `testopentelemetry-containerized-api`:
   - APM traces from incoming API requests
   - Logs exported through OTLP

## Troubleshooting

- If collector fails at startup, verify `DD_API_KEY` is set in `.env`.
- If telemetry is missing, ensure app has `OTEL_EXPORTER_OTLP_ENDPOINT=http://otel-collector:4317`.
- If using a different Datadog region, update `DD_OTLP_ENDPOINT` accordingly.
- Use `docker compose logs -f app` and `docker compose logs -f otel-collector` to inspect failures.
