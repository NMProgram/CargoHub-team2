import json

from models.base import Base

WAREHOUSES: list[dict[str, object]] = []


class Warehouses(Base):
    def __init__(self, root_path: str, is_debug: bool = False):
        self.data_path = root_path + "warehouse.json"
        self.load(is_debug)

    def get_warehouses(self) -> list[dict[str, object]]:
        return self.data

    def get_warehouse(self, warehouse_id: int) -> dict[str, object] | None:
        for x in self.data:
            if x["id"] == warehouse_id:
                return x
        return None

    def add_warehouse(self, warehouse: dict[str, object]) -> None:
        warehouse["created_at"] = self.get_timestamp()
        warehouse["updated_at"] = self.get_timestamp()
        self.data.append(warehouse)

    def update_warehouse(self, warehouse_id: int, warehouse: dict[str, object]) -> None:
        warehouse["updated_at"] = self.get_timestamp()
        for i in range(len(self.data)):
            if self.data[i]["id"] == warehouse_id:
                self.data[i] = warehouse
                break

    def remove_warehouse(self, warehouse_id: int) -> None:
        for x in self.data:
            if x["id"] == warehouse_id:
                self.data.remove(x)

    def load(self, is_debug: bool) -> None:
        if is_debug:
            self.data = WAREHOUSES
        else:
            f = open(self.data_path, "r")
            self.data = json.load(f)
            f.close()

    def save(self) -> None:
        f = open(self.data_path, "w")
        json.dump(self.data, f)
        f.close()
