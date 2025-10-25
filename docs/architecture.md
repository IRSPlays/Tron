# Architecture & Data Flow

Date: 2025-10-25

## Overview
A native Windows shell (C#/.NET) orchestrates a local voice/vision/control assistant. If the chosen "computer use" repository is Python-based, it runs as a local microservice with IPC.

## Components
- UI Shell (WinUI 3): tray app, chat window, settings, status indicators, notifications.
- Voice Loop: mic capture → VAD → STT (Whisper local) → LLM (Gemini) → TTS (Gemini 2.5 Flash) → audio playback.
- Vision Providers:
  - Webcam Capture (user-controlled)
  - Screen Capture (on-demand and low-FPS optional sampling)
- Computer Use Service (Windows-Use): wrap the `windows-use` Python package to perform window enumeration, OCR/screen reads, and actions (click, type, focus, shell, shortcut, scroll, drag, move, wait, memory, app).
- Safety Layer: permissions, confirmations, rate limits, audit log.
- IPC: gRPC or WebSocket between .NET shell and Python service.
- Secure Storage: DPAPI/Credential Locker for API keys.

## Data Contracts (sketch)
- Transcription: { text, start_ts, end_ts, confidence }
- Prompt Context: { text, frames?: [image/png], observations?: { windows: [...], ocr: [...] } }
- Action Request (to Windows-Use): { name: 'Click Tool'|'Type Tool'|..., input: { ... }, requestId }
- Action Result: { status: "ok"|"fail"|"denied", details, artifacts?: { screenshot, logs }, requestId }
- Audit Entry: { ts, user, request, action, result, notes }

## Sequence (typical roundtrip)
1. User holds push-to-talk (or wake word triggers VAD).
2. Audio frames buffered; VAD segments speech; STT produces transcript.
3. Shell assembles context (recent transcript, optional recent screenshot/webcam frame summaries).
4. Send to Gemini (text + optional image inputs or captions) → get response.
5. If response proposes action(s):
   - Shell runs Safety Layer → requests confirmation if needed.
  - On approve, dispatch to Computer Use Service via IPC (WebSocket/HTTP JSON for MVP).
   - Collect results/screenshots → append to context + audit log.
6. Speak response via Gemini TTS; render in UI.

## Error Modes & Handling
- STT/Network fail: retry with backoff; degrade to offline/fallback.
- TTS fail: text-only response; optionally fallback TTS.
- Repo action fail: rollback if possible; show error; include diagnostics.
- Rate limits: adaptive batching, context truncation, and user-visible status.

## Safety & Privacy Boundaries
- No continuous capture by default; user must opt-in.
- Redact sensitive text (API keys, passwords) from logs.
- High-risk actions (file delete, shell commands, sending messages) require explicit confirmation.

## Startup
- Autostart via Startup Task/Registry entry with a user setting to enable/disable. Service restarts on failure.

## Global Shortcuts (default)
- F9: Push-to-talk (hold to speak)
- Ctrl+Alt+T: Open chat (bring to front)
- Ctrl+Alt+V: Toggle Vision (webcam/screen)
- Ctrl+Alt+C: Toggle Control (OS actions)

## Windows-Use integration
- Installable via `pip install windows-use` (Python 3.12+, Windows 7–11 per upstream docs).
- Expose a minimal service with endpoints mapping to tools: Click, Type, App, Shell, Shortcut, Scroll, Drag, Move, Wait, Scrape, Memory, Done.
- Provide a Health endpoint and version.
- Apply a permission gate in the .NET shell; only forward approved actions and attach a confirmation token.
