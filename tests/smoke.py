"""HTTP smoke checks for a running development API."""
import json
import os
from urllib.error import HTTPError
from urllib.request import Request, urlopen


def call(method, path="", payload=None, authenticated=True):
    headers = {"Content-Type": "application/json"}
    if authenticated:
        headers["Authorization"] = f"Bearer {os.environ['UserApi__Token']}"
    req = Request("http://127.0.0.1:5080/api/users" + path, method=method, headers=headers,
                  data=json.dumps(payload).encode() if payload is not None else None)
    try:
        with urlopen(req, timeout=5) as response:
            raw = response.read()
            return response.status, json.loads(raw) if raw else None
    except HTTPError as exc:
        return exc.code, None


assert call("GET", authenticated=False)[0] == 401
assert call("POST", payload={"name": "", "email": "invalid"})[0] == 400
status, created = call("POST", payload={"name": "Demo User", "email": "demo@example.com"})
assert status == 201
identifier = created["id"]
assert call("GET", f"/{identifier}")[1]["name"] == "Demo User"
assert call("PUT", f"/{identifier}", {"name": "Updated", "email": "demo@example.com"})[0] == 204
assert call("GET", f"/{identifier}")[1]["name"] == "Updated"
assert call("DELETE", f"/{identifier}")[0] == 204
assert call("GET", f"/{identifier}")[0] == 404
status, second = call("POST", payload={"name": "Second", "email": "second@example.com"})
assert status == 201 and second["id"] > identifier
print("CRUD and authentication smoke checks passed")
