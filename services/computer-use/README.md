# TRON Computer-Use Service (Windows-Use Wrapper)

This service wraps the `windows-use` library and exposes minimal endpoints for the TRON shell.

## Endpoints
- GET /healthz — returns status and upstream version
- POST /action — { name: string, input: object, requestId?: string }

## Local setup

1) Create a virtual environment

```powershell
python -m venv .venv
. .\.venv\Scripts\Activate.ps1
```

2) Install dependencies

```powershell
pip install -r requirements.txt
```

3) Set env for Gemini (if using LLM via Windows-Use)

```powershell
# Optional: for Windows-Use LLM calls; TRON shell may call LLM/TTS directly instead
# setx GOOGLE_API_KEY "YOUR_KEY_HERE"  # Prefer setting in user-level env, not PowerShell session only
```

4) Run the server

```powershell
uvicorn server:app --host 127.0.0.1 --port 8765
```

Notes:
- TRON shell will call /healthz on startup, then /action for approved OS-control requests.
- Keep risky actions behind confirmation in the shell. This service should not bypass safety.
