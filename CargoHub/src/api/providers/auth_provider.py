import json
import os

_ROOT: str = os.path.abspath(
    os.path.join(os.path.dirname(__file__), "..", "..", "data")
)

ROOT_PATH: str = _ROOT + os.sep


def _load_users() -> list[dict[str, object]]:
    with open(ROOT_PATH + "user.json", "r") as f:
        return json.load(f)


def get_user(api_key: str) -> dict[str, object] | None:
    users = _load_users()
    for x in users:
        if x["api_key"] == api_key:
            return x
    return None


def has_access(user: dict[str, object], paths: list[str], method: str) -> bool:
    access = user["endpoint_access"]
    # The resource name is always the first segment (e.g. ["warehouses", "3"]).
    resource = paths[0]
    if resource not in access:
        return False
    perms = access[resource]
    return perms.get(method, False)
