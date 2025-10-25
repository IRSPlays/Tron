# TRON UI Components & Screens

Date: 2025-10-25

## System Tray
- Icon states: idle, listening (animated arc), speaking (pulsing ring), error (red highlight).
- Menu: Open Chat, Toggle Vision, Toggle Control, Settings, Quit.

## Chat Window
- Layout: left message stream, right compact context panel (recent actions, permissions, logs).
- Input area: text box + push-to-talk button; waveform visualization.
- Status bar: Mic, Vision, Control indicators (glowing when active), network status.

## Settings
- General: autostart on login, reduce motion/glow, sound effects.
- Audio: input/output device selection, VAD sensitivity, push-to-talk hotkey.
- Vision: webcam selection, screen capture options (on-demand vs low-FPS), privacy mask/blur.
- Control: permissions (whitelist), confirmation levels, timeouts.
- Integrations: Gemini keys, STT choice, repo service endpoint.
- About & Logs: version, audit log viewer, export diagnostics.

## Dialogs
- Confirmation: neon-outlined modal with clear action summary and preview/screenshot if applicable.
- Error/Warning: toast + details pane with copyable diagnostics.

## Visualizations
- Voice VU meter: cyan bars/rings.
- Action timeline: vertical line with glowing nodes per step (proposed → approved → executed → result).
