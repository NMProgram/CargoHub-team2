import json

from models.base import Base

SUPPLIERS: list[dict[str, object]] = []


class Suppliers(Base):
    def __init__(self, root_path: str, is_debug: bool = False):
        self.data_path = root_path + "supplier.json"
        self.load(is_debug)

    def get_suppliers(self) -> list[dict[str, object]]:
        return self.data

    def get_supplier(self, supplier_id: int) -> dict[str, object] | None:
        for x in self.data:
            if x["id"] == supplier_id:
                return x
        return None

    def add_supplier(self, supplier: dict[str, object]) -> None:
        supplier["created_at"] = self.get_timestamp()
        supplier["updated_at"] = self.get_timestamp()
        self.data.append(supplier)

    def update_supplier(self, supplier_id: int, supplier: dict[str, object]) -> None:
        supplier["updated_at"] = self.get_timestamp()
        for i in range(len(self.data)):
            if self.data[i]["id"] == supplier_id:
                self.data[i] = supplier
                break

    def remove_supplier(self, supplier_id: int) -> None:
        for x in self.data:
            if x["id"] == supplier_id:
                self.data.remove(x)

    def load(self, is_debug: bool) -> None:
        if is_debug:
            self.data = SUPPLIERS
        else:
            f = open(self.data_path, "r")
            self.data = json.load(f)
            f.close()

    def save(self) -> None:
        f = open(self.data_path, "w")
        json.dump(self.data, f)
        f.close()
