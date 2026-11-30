import os

from models.warehouses import Warehouses
from models.locations import Locations
from models.transfers import Transfers
from models.transfer_items import TransferItems
from models.items import Items
from models.item_lines import ItemLines
from models.item_groups import ItemGroups
from models.item_types import ItemTypes
from models.inventories import Inventories
from models.suppliers import Suppliers
from models.orders import Orders
from models.order_items import OrderItems
from models.clients import Clients
from models.shipments import Shipments
from models.shipment_items import ShipmentItems

DEBUG: bool = False

_ROOT: str = os.path.abspath(
    os.path.join(os.path.dirname(__file__), "..", "..", "data")
)

ROOT_PATH: str = _ROOT + os.sep


def fetch_warehouse_pool() -> Warehouses:
    return Warehouses(ROOT_PATH, DEBUG)


def fetch_location_pool() -> Locations:
    return Locations(ROOT_PATH, DEBUG)


def fetch_transfer_pool() -> Transfers:
    return Transfers(ROOT_PATH, DEBUG)


def fetch_transfer_item_pool() -> TransferItems:
    return TransferItems(ROOT_PATH, DEBUG)


def fetch_item_pool() -> Items:
    return Items(ROOT_PATH, DEBUG)


def fetch_item_line_pool() -> ItemLines:
    return ItemLines(ROOT_PATH, DEBUG)


def fetch_item_group_pool() -> ItemGroups:
    return ItemGroups(ROOT_PATH, DEBUG)


def fetch_item_type_pool() -> ItemTypes:
    return ItemTypes(ROOT_PATH, DEBUG)


def fetch_inventory_pool() -> Inventories:
    return Inventories(ROOT_PATH, DEBUG)


def fetch_supplier_pool() -> Suppliers:
    return Suppliers(ROOT_PATH, DEBUG)


def fetch_order_pool() -> Orders:
    return Orders(ROOT_PATH, DEBUG)


def fetch_order_item_pool() -> OrderItems:
    return OrderItems(ROOT_PATH, DEBUG)


def fetch_client_pool() -> Clients:
    return Clients(ROOT_PATH, DEBUG)


def fetch_shipment_pool() -> Shipments:
    return Shipments(ROOT_PATH, DEBUG)


def fetch_shipment_item_pool() -> ShipmentItems:
    return ShipmentItems(ROOT_PATH, DEBUG)
