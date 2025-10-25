# Integration: Windows-Use Service

Date: 2025-10-25

This document describes how TRON integrates the CursorTouch/Windows-Use project as a local service.

## Upstream Summary
- Repo: https://github.com/CursorTouch/Windows-Use
- Platform: Windows 7–11; Python 3.12+
- Install: `pip install windows-use` (or `uv add windows-use`)
- Capabilities (selected):
  - Tools: Click, Type, App (launch/resize/switch), Shell, Shortcut, Scroll, Drag, Move, Wait, Scrape, Memory, Done
  - Agent prompt and desktop state model for robust step-by-step GUI control
  - LLM adapters incl. Google Gemini (example shows `gemini-2.5-flash` via env `GOOGLE_API_KEY`)

## TRON Integration Pattern
- Process model: Run `windows-use` within a Python process under `services/computer-use`.
- IPC: Expose endpoints over gRPC or WebSocket to the WinUI 3 shell.
- Health: `/healthz` returns {status, version}; include upstream version.
- Actions API: map one-to-one to upstream tools using JSON schemas derived from upstream Pydantic models.

### Example Endpoints (JSON over WebSocket or HTTP)
- POST /action
  - Body: { name: "Click Tool", input: { loc: [x,y], button: "left", clicks: 1 }, requestId }
  - Returns: { status: "ok"|"fail", details, artifacts?: { screenshot? }, requestId }
- GET /state/screenshot
  - Returns: latest screenshot (PNG) or base64
- GET /healthz
  - Returns: { status: "ok", version: "windows-use@x.y.z" }

## Safety & Permissioning
- Gate all incoming action requests in the C# shell:
  - Whitelist allowed tools and arguments
  - Require user confirmation for risky actions (shell, file ops)
  - Rate-limit and timeouts
  - Maintain audit entries with timestamps and optional small screenshots

## Local Dev Setup
1. Create venv in `services/computer-use`.
2. Install `windows-use` and server wrapper dependencies.
3. Run service with a console banner and health check.
4. Shell (WinUI) pings `/healthz` on startup; backoff and surface status in tray.

## Notes
- Use env var `GOOGLE_API_KEY` for Gemini in the Python process if you route LLM calls through Windows-Use; otherwise, the C# shell calls Gemini directly and only uses Windows-Use for OS control.
- Prefer directing LLM/TTS from the C# shell (lower IPC coupling), and use Windows-Use strictly for desktop control to keep responsibilities clean.
