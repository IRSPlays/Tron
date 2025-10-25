from fastapi import FastAPI, HTTPException
from pydantic import BaseModel
from typing import Any, Optional
import importlib.metadata as metadata

app = FastAPI(title="TRON Computer-Use Service", version="0.1.0")

class ActionRequest(BaseModel):
    name: str
    input: dict[str, Any]
    requestId: Optional[str] = None

class ActionResponse(BaseModel):
    status: str
    details: Optional[str] = None
    artifacts: Optional[dict[str, Any]] = None
    requestId: Optional[str] = None

@app.get("/healthz")
def healthz():
    try:
        wu_version = metadata.version("windows-use")
    except metadata.PackageNotFoundError:
        wu_version = None
    return {"status": "ok", "windows_use": wu_version}

@app.post("/action", response_model=ActionResponse)
def action(req: ActionRequest):
    # TODO: Map name/input to windows-use tools
    # For now, return a stub; the shell should gate permissions before calling here.
    supported = {
        "Click Tool", "Type Tool", "App Tool", "Shell Tool", "Shortcut Tool",
        "Scroll Tool", "Drag Tool", "Move Tool", "Wait Tool", "Scrape Tool",
        "Memory Tool", "Done Tool"
    }
    if req.name not in supported:
        raise HTTPException(status_code=400, detail=f"Unsupported action: {req.name}")
    # Placeholder
    return ActionResponse(status="ok", details=f"Stub executed: {req.name}", requestId=req.requestId)
