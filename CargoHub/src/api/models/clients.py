import json

from models.base import Base

CLIENTS: list[dict[str, object]] = []


class Clients(Base):
    def __init__(self, root_path: str, is_debug: bool = False):
        self.data_path = root_path + "client.json"
        self.load(is_debug)

    def get_clients(self) -> list[dict[str, object]]:
        return self.data

    def get_client(self, client_id: int) -> dict[str, object] | None:
        for x in self.data:
            if x["id"] == client_id:
                return x
        return None

    def add_client(self, client: dict[str, object]) -> None:
        client["created_at"] = self.get_timestamp()
        client["updated_at"] = self.get_timestamp()
        self.data.append(client)

    def update_client(self, client_id: int, client: dict[str, object]) -> None:
        client["updated_at"] = self.get_timestamp()
        for i in range(len(self.data)):
            if self.data[i]["id"] == client_id:
                self.data[i] = client
                break

    def remove_client(self, client_id: int) -> None:
        for x in self.data:
            if x["id"] == client_id:
                self.data.remove(x)

    def load(self, is_debug: bool) -> None:
        if is_debug:
            self.data = CLIENTS
        else:
            f = open(self.data_path, "r")
            self.data = json.load(f)
            f.close()

    def save(self) -> None:
        f = open(self.data_path, "w")
        json.dump(self.data, f)
        f.close()
