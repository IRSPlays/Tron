# TRON UI Style Guide

Date: 2025-10-25

This guide defines the TRON visual language for the app, balancing the film aesthetic with accessibility and performance.

## Core Aesthetic
- Background: deep black (#0A0A0A to #0D0F12). Optional subtle grid pattern at 2-4% opacity.
- Primary neon: cyan "TRON blue" (#00E5FF base), with glow variants (#39F3FF outer, #A2FBFF faint).
- Secondary neon: electric blue (#3B82F6) and teal accents (#14B8A6) used sparingly.
- Error: neon red (#FF4D4D) glow; Warning: amber (#FFC857) glow; Success: mint (#34F5C5).
- Text: near-white (#E6F6FF primary, #A7C7D9 secondary). Avoid pure white to reduce glare.

## Effects
- Glow: outer glow on keylines and focus rings (2-4px soft, 8-16px outer bloom on hover/active).
- Keylines: 1-2px cyan outlines for cards/panels, with inner glow for active elements.
- Motion: restrained pulses and sweep lines; durations 120–220ms, easing cubic-bezier(0.2, 0.8, 0.2, 1).
- Depth: minimal shadows; use subtle neon glows instead of heavy drop shadows.
- Reduced effects: provide a setting to disable glows/animations for performance/accessibility.

## Typography
- Preferred: Exo 2, Eurostile, Agency FB, or Orbitron (ensure licensing). Fallback: Segoe UI, Segoe UI Variable.
- Weights: 400/600 for body/headers. Track slightly wider for sci-fi feel; avoid excessive letter-spacing for readability.
- Numerals: tabular for telemetry and logs.

## Components
- Tray Icon: circular ring with cyan rim and subtle rotating arc when listening; muted when idle.
- Chat Window:
  - Header: TRON keyline; status pills for Mic, Vision, Control.
  - Message bubbles: dark slabs with cyan edges; assistant replies may include faint vertical scan lines.
  - Input: push-to-talk button with ripple; waveform visualization in cyan.
- Settings Panel:
  - Tabs with neon underlines; toggles with glowing state.
  - Dangerous options marked with amber/red neon outlines.
- Notifications/Toasts: slim bars with animated edge sweep; color-coded by severity.

## Color Tokens
- --tron-bg: #0B0D10
- --tron-fg: #E6F6FF
- --tron-muted: #A7C7D9
- --tron-primary: #00E5FF
- --tron-primary-600: #00C2DF
- --tron-primary-glow: #39F3FF
- --tron-success: #34F5C5
- --tron-warning: #FFC857
- --tron-danger: #FF4D4D

## Accessibility
- Contrast: maintain WCAG AA for text vs background (≥ 4.5:1 for body, 3:1 for large text).
- Focus: thick neon focus ring; keyboard navigable; test with High Contrast mode.
- Motion/Glare: provide "Reduce Motion" and "Reduce Glow" toggles; avoid pure-white flashes.

## Audio UI (optional)
- Soft synth pulses for start/stop listening; distinct confirmation tone for approved actions.
- Toggle in Settings; keep levels subtle and duck when TTS is playing.

## Implementation Notes
- WinUI 3: central ResourceDictionary for colors and styles; custom Acrylic/Mica not required—prefer opaque dark surfaces.
- WPF: use a theme ResourceDictionary and attached properties for glow shadows; consider shaders sparingly.
- Animations: prefer GPU-friendly transitions; limit continuous animations to keep CPU/GPU usage low.
