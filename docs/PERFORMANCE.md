# Transfer performance plan

DeskTwin's security model is not the speed bottleneck: measured on the
current stack (single-process uvicorn + FastAPI, pinned TLS), HTTPS bulk
download matches HTTP and HTTPS range streaming costs only ~9%. The caps
are in the transfer mechanics. This plan raises throughput toward the
network's real ceiling **without weakening any security control** — same
TLS 1.3 with certificate pinning, same per-device token, same shared-folder
scoping on every request, including every parallel segment.

## Targets

- Saturate wired gigabit Ethernet (~940 Mbps after overhead) and Wi-Fi 6
  links for large file downloads.
- After this plan, the binding constraint should be the disk, the NIC, or
  the air — never the app.

## Known caps in the current design

1. Downloads and streaming used a **single connection** per file. A single
   TCP flow over Wi-Fi is throttled by loss and RTT jitter far below the
   link rate; parallel range requests are the standard fix.
2. The plain download path (`GET /files/{id}/content` without `stream=1`)
   ignored `Range`, so clients could not parallelize or resume downloads.
3. The phone-files WebSocket path still has a Base64-in-JSON mode
   (+33% bytes, CPU on both ends) and a per-chunk request/response pattern
   whose ceiling is `chunk_size / RTT`.
4. Full downloads read in 1 MiB chunks.

## Phases

### Phase 1 — ranged parallel downloads (server side, this change)

- `GET /files/{id}/content` honors `Range` for downloads too, served by
  the same range responder as video streaming, with 4 MiB chunks.
  Download notifications/activity are logged once per file (first
  segment), not once per segment.
- `TransferFileResponse` chunk size raised from 1 MiB to 4 MiB.
- New authenticated endpoint `GET /diagnostics/speedtest?mb=N` (1–1024)
  streams in-memory bytes over the real TLS path so the app and users can
  measure the network+stack ceiling with no disk involved.

Benchmark under a per-flow cap model (25 Mbps/flow, the shape Wi-Fi loss
imposes on one TCP flow): a 200 MB file took 64.0 s on one connection and
16.2 s across 4 parallel range connections (~3.9x).

### Phase 1b — Android parallel download client (same change, per the paired-update rule)

Networking changes always ship on both sides together: this phase is part
of the same pull request as Phase 1, not a follow-up.

- `DownloadManager` probes with a 1-byte range request; when the server
  answers 206 and the file is at least 16 MiB, it downloads 4 parallel
  range segments (same pinned OkHttp stack, same token) into a staging
  file via `RandomAccessFile`, verifies each segment's length and the
  total size, then publishes to MediaStore/Downloads as before.
- Any other answer (older server without Range support, small file,
  probe failure) falls back to the original single-connection download,
  so new/old app-server combinations keep working.
- The by-path content endpoint (`/files/content_by_path`) honors `Range`
  the same way, so just-browsed (not yet indexed) files parallelize too.

### Phase 2 — phone-files path

- Binary-only WebSocket frames (drop the Base64 mode) and a send window
  instead of per-chunk request/response.

### Phase 3 — engine headroom

- Evaluate a Rust ASGI server (e.g. Granian) as a drop-in uvicorn
  replacement, and zero-copy file sending, if Phase 1 measurements still
  show the Python stack below line rate on fast networks.
