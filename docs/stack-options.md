# Stack Options & Recommendation

Date: 2025-10-25

## Option A: C#/.NET Native (WinUI 3 or WPF) + Python microservice
- Pros: First-class Windows UX, easy autostart/installer, access to Windows APIs (UIAutomation, WASAPI), mature audio stack.
- Cons: If the "computer use" repo is Python, adds IPC complexity.
- Integration: .NET shell calls local Python service (gRPC/WebSocket) for vision/automation.

## Option B: Python + Electron
- Pros: Fast prototyping, rich Python ecosystem (OpenCV, Whisper, etc.).
- Cons: Heavier packaging; less native feel; autostart/installer slightly more work.

## Models & Media
- LLM + TTS: Gemini 2.5 Flash TTS preview (requires API access).
- STT: Whisper local (fast+private) or Google STT (cloud). Start with Whisper local for MVP.
- Audio I/O: NAudio/.NET (C#) or sounddevice/PortAudio (Python).
- Vision: screen/webcam via repo; otherwise OpenCV for capture and preprocessing.

## IPC Choices (if Python service)
- gRPC: strong contracts, codegen for C# <-> Python.
- WebSocket/HTTP: simpler to start; JSON payloads; stream audio via WebSocket.

## Recommendation
- Selected: Option A
- Decision: C# (.NET) WinUI 3 front-end + Python microservice wrapping `windows-use`.
- STT: Whisper local for MVP.
- LLM/TTS: Gemini 2.5 Flash (text + TTS preview) from the shell.

## Decisions Awaiting Confirmation
- None for MVP; see `docs/requirements.md` for confirmed choices.
