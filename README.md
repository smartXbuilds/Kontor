# Kontor

Blazor Server Template (.NET 10, MudBlazor 9).

## OpenTelemetry (lokale Auswertung)

Das Template ist mit OpenTelemetry instrumentiert (Traces, Metrics, Logs für
ASP.NET Core + HttpClient) und exportiert die Daten per **OTLP/gRPC**. Ohne
laufenden Collector läuft die App unverändert weiter — der Export schlägt
lediglich fehl und wird verworfen.

Konfiguriert wird der Endpoint über:

- `OpenTelemetry:OtlpEndpoint` in `appsettings.Development.json` (Default: `http://localhost:4317`)
- oder die Standard-Umgebungsvariable `OTEL_EXPORTER_OTLP_ENDPOINT`

### Lokal auswerten mit dem .NET Aspire Dashboard

Das [Aspire Dashboard](https://learn.microsoft.com/dotnet/aspire/fundamentals/dashboard/standalone)
ist ein eigenständiger OTLP-Collector mit Web-UI für Traces, Metrics und Logs —
kein Cloud-Backend nötig.

```bash
docker run --rm -it \
  -p 18888:18888 \
  -p 4317:18889 \
  -p 4318:18890 \
  --name aspire-dashboard \
  mcr.microsoft.com/dotnet/aspire-dashboard:latest
```

- **18888** → Dashboard-UI: http://localhost:18888 (Login-Token wird beim Start in der Konsole ausgegeben)
- **4317** → OTLP/gRPC-Endpoint (passt zum Default in `appsettings.Development.json`)
- **4318** → OTLP/HTTP-Endpoint (Alternative, falls gRPC nicht durchgeht)

Danach die App starten (`dotnet run`) und im Dashboard unter *Traces*,
*Metrics* bzw. *Structured Logs* die Daten live einsehen.

Zum Stoppen: `docker stop aspire-dashboard` (Container wird durch `--rm`
automatisch entfernt).
