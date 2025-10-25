# Requirements & Constraints

Date: 2025-10-25

## Summary
- Program name: TRON
- Platform: Windows native desktop app that starts automatically when the user signs in.
- Brand/UI: TRON movie-inspired aesthetic (neon cyan/blue glow on deep black, subtle grid, high-contrast). Dark by default with accessible contrast.
- Core capabilities: voice conversation, vision (webcam + screen), safe OS control ("computer use" repository), chat UI.
- Models: Gemini 2.5 Flash (text + TTS preview). STT TBD.
- Privacy & safety: explicit permission gates and confirmations for sensitive actions; local logs; opt-in continuous capture.

## Decisions (confirmed)
- UI framework: C# (.NET) WinUI 3 for native shell.
- Auto-start: StartupTask (MSIX) or Registry/Task Scheduler fallback with user-toggle in Settings.
- "Computer Use" repo: CursorTouch/Windows-Use (https://github.com/CursorTouch/Windows-Use); integrate as a local Python microservice.
- STT: Whisper local (with VAD); pluggable interface to allow future engines.
- Interaction: Push-to-talk by default; wake-word optional later.
- Credentials: Gemini 2.5 Flash TTS preview; store keys via DPAPI/Credential Locker. For dev, use env var GOOGLE_API_KEY.
- Branding: TRON visuals throughout UI (colors, glow, typography, motion). Provide style guide and component patterns.

## Must-haves
- Low-latency voice loop (<~1.5-2.0 s for short utterances).
- On-demand vision capture (webcam + screen); user can pause/disable at any time.
- Permissioned OS control with confirmation and audit trail (timestamped, minimal screenshots).
- Clear UI: tray presence, compact chat window, status indicators (mic, vision, control).
 - TRON-styled UI with accessible contrast and optional reduced-effects mode.
 - Do not store or echo API keys in logs; read from secure storage or env only.

## Nice-to-haves
- Wake word with noise suppression and VAD.
- Offline STT fallback; offline TTS fallback if Gemini TTS is unavailable.
- Pluggable skills (calendar, email) behind explicit user consent.
- Telemetry: disabled by default; opt-in anonymous metrics.
 - TRON sound cues (subtle) and motion design (neon pulses) with toggle to disable.

## Open Questions
1) Confirm Gemini 2.5 Flash TTS preview API access (keys provided by user; recommend rotating due to exposure).
2) Any enterprise constraints (proxy, offline mode, logging policies)?
3) Any specific TRON-era references to emphasize (colors, grid, motion, SFX), or brand restrictions to avoid?
