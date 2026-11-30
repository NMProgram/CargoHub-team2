import json

from models.base import Base

LOCATIONS: list[dict[str, object]] = []


class Locations(Base):
    def __init__(self, root_path: str, is_debug: bool = False):
        self.data_path = root_path + "location.json"
        self.load(is_debug)

    def get_locations(self) -> list[dict[str, object]]:
        return self.data

    def get_location(self, location_id: int) -> dict[str, object] | None:
        for x in self.data:
            if x["id"] == location_id:
                return x
        return None

    def get_locations_in_warehouse(self, warehouse_id: int) -> list[dict[str, object]]:
        result = []
        for x in self.data:
            if x["warehouse_id"] == warehouse_id:
                result.append(x)
        return result

    def add_location(self, location: dict[str, object]) -> None:
        location["created_at"] = self.get_timestamp()
        location["updated_at"] = self.get_timestamp()
        self.data.append(location)

    def update_location(self, location_id: int, location: dict[str, object]) -> None:
        location["updated_at"] = self.get_timestamp()
        for i in range(len(self.data)):
            if self.data[i]["id"] == location_id:
                self.data[i] = location
                break

    def remove_location(self, location_id: int) -> None:
        for x in self.data:
            if x["id"] == location_id:
                self.data.remove(x)

    def load(self, is_debug: bool) -> None:
        if is_debug:
            self.data = LOCATIONS
        else:
            f = open(self.data_path, "r")
            self.data = json.load(f)
            f.close()

    def save(self) -> None:
        f = open(self.data_path, "w")
        json.dump(self.data, f)
        f.close()
