import json

from models.base import Base


class ShipmentItems(Base):
    def __init__(self, root_path: str, is_debug: bool = False):
        self.data_path = root_path + "shipment_item.json"
        self.load(is_debug)

    def get_items_for_shipment(self, shipment_id: int) -> list[dict[str, object]]:
        result = []
        for x in self.data:
            if x["shipment_id"] == shipment_id:
                result.append(x)
        return result

    def set_items_for_shipment(self, shipment_id: int, items: list[dict[str, object]]) -> None:
        self.remove_items_for_shipment(shipment_id)
        next_id = self._next_id()
        for item in items:
            next_id += 1
            self.data.append({
                "id": next_id,
                "shipment_id": shipment_id,
                "item_id": item["item_id"],
                "amount": item["amount"],
            })

    def remove_items_for_shipment(self, shipment_id: int) -> None:
        self.data = [x for x in self.data if x["shipment_id"] != shipment_id]

    def _next_id(self) -> int:
        return max((x["id"] for x in self.data), default=0)

    def load(self, is_debug: bool) -> None:
        if is_debug:
            self.data = []
        else:
            with open(self.data_path, "r") as f:
                self.data = json.load(f)

    def save(self) -> None:
        with open(self.data_path, "w") as f:
            json.dump(self.data, f)
