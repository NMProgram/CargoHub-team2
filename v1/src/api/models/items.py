import json

from models.base import Base

ITEMS: list[dict[str, object]] = []


class Items(Base):
    def __init__(self, root_path: str, is_debug: bool = False):
        self.data_path = root_path + "item.json"
        self.load(is_debug)

    def get_items(self) -> list[dict[str, object]]:
        return self.data

    def get_item(self, item_id: int) -> dict[str, object] | None:
        for x in self.data:
            if x["id"] == item_id:
                return x
        return None

    def get_items_for_item_line(self, item_line_id: int) -> list[int]:
        result = []
        for x in self.data:
            if x["item_line_id"] == item_line_id:
                result.append(x["id"])
        return result

    def get_items_for_item_group(self, item_group_id: int) -> list[int]:
        result = []
        for x in self.data:
            if x["item_group_id"] == item_group_id:
                result.append(x["id"])
        return result

    def get_items_for_item_type(self, item_type_id: int) -> list[int]:
        result = []
        for x in self.data:
            if x["item_type_id"] == item_type_id:
                result.append(x["id"])
        return result

    def get_items_for_supplier(self, supplier_id: int) -> list[dict[str, object]]:
        result = []
        for x in self.data:
            if x["supplier_id"] == supplier_id:
                result.append(x)
        return result

    def add_item(self, item: dict[str, object]) -> None:
        item["created_at"] = self.get_timestamp()
        item["updated_at"] = self.get_timestamp()
        self.data.append(item)

    def update_item(self, item_id: int, item: dict[str, object]) -> None:
        item["updated_at"] = self.get_timestamp()
        for i in range(len(self.data)):
            if self.data[i]["id"] == item_id:
                self.data[i] = item
                break

    def remove_item(self, item_id: int) -> None:
        for x in self.data:
            if x["id"] == item_id:
                self.data.remove(x)

    def load(self, is_debug: bool) -> None:
        if is_debug:
            self.data = ITEMS
        else:
            f = open(self.data_path, "r")
            self.data = json.load(f)
            f.close()

    def save(self) -> None:
        f = open(self.data_path, "w")
        json.dump(self.data, f)
        f.close()
