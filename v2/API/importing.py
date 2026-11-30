import sqlite3
import json
from datetime import datetime, timezone

conn = sqlite3.connect('cargohub.db')

BASE_DIR = "../../v1/src/data"

def insert_address(address):
    conn.execute(
        """INSERT OR IGNORE INTO Addresses (id, streetAddress, city, zipcode, province, country, createdAt, updatedAt)
           VALUES (:id, :streetAddress, :city, :zipcode, :province, :country, :createdAt, :updatedAt)""",
        address,
    )
    return conn.execute(
        """SELECT id FROM Addresses
           WHERE streetAddress = :streetAddress AND city = :city AND zipcode = :zipcode
           AND province = :province AND country = :country""",
        address,
    ).fetchone()[0]


def insert_contact(contact):
    conn.execute(
        """INSERT OR IGNORE INTO Contacts (id, name, phonenumber, email, createdAt, updatedAt)
           VALUES (:id, :name, :phonenumber, :email, :createdAt, :updatedAt)""",
        contact,
    )
    return conn.execute(
        """SELECT id FROM Contacts
           WHERE name = :name AND phonenumber = :phonenumber AND email IS :email""",
        contact,
    ).fetchone()[0]


# --------------
# ADDRESS IMPORT (Clients, Suppliers, Warehouses)
conn.execute("DROP TABLE IF EXISTS Clients")
conn.execute("CREATE TABLE Clients (id int PRIMARY KEY, addressID int REFERENCES Addresses(id), contactID int REFERENCES Contacts(id), name text, createdAt, updatedAt, UNIQUE(name));")

conn.execute("DROP TABLE IF EXISTS Suppliers")
conn.execute("CREATE TABLE Suppliers (id int PRIMARY KEY, addressID int REFERENCES Addresses(id), contactID int REFERENCES Contacts(id), name text, reference text, createdAt, updatedAt, UNIQUE(name, reference));")

conn.execute("DROP TABLE IF EXISTS Warehouses")
conn.execute("CREATE TABLE Warehouses (id int PRIMARY KEY, addressID int REFERENCES Addresses(id), contactID int REFERENCES Contacts(id), code text, name text, createdAt, updatedAt, UNIQUE(code, name));")

conn.execute("DROP TABLE IF EXISTS Addresses")
conn.execute("CREATE TABLE Addresses (id int PRIMARY KEY, streetAddress text, city text, zipcode text, province text, country text, createdAt, updatedAt, UNIQUE(streetAddress, city, zipcode, province, country));")

conn.execute("DROP TABLE IF EXISTS Contacts")
conn.execute("CREATE TABLE Contacts (id int PRIMARY KEY, name text, phonenumber text, email text, createdAt, updatedAt, UNIQUE(name, phonenumber, email));")

with open(f'{BASE_DIR}/client.json', 'r') as json_file:
    data = json.load(json_file)

id = 0

for item in data:
    id = id + 1

    address = {
        "id": id,
        "streetAddress": item["address"],
        "city": item["city"],
        "zipcode": item["zip_code"],
        "province": item["province"],
        "country": item["country"],
        "createdAt": item["created_at"],
        "updatedAt": item["updated_at"],
    }

    contact = {
        "id": id,
        "name": item["contact_name"],
        "phonenumber": item["contact_phone"],
        "email": item["contact_email"],
        "createdAt": item["created_at"],
        "updatedAt": item["updated_at"],
    }

    client = {
        "id": item["id"],
        "addressID": insert_address(address),
        "contactID": insert_contact(contact),
        "name": item["name"],
        "createdAt": item["created_at"],
        "updatedAt": item["updated_at"],
    }

    # Clients
    conn.execute(
        """INSERT INTO Clients (id, addressID, contactID, name, createdAt, updatedAt)
           VALUES (:id, :addressID, :contactID, :name, :createdAt, :updatedAt)""",
        client,
    )

with open(f'{BASE_DIR}/supplier.json', 'r') as json_file:
    data = json.load(json_file)

for item in data:
    id = id + 1

    address = {
        "id": id,
        "streetAddress": item["address"],
        "city": item["city"],
        "zipcode": item["zip_code"],
        "province": item["province"],
        "country": item["country"],
        "createdAt": item["created_at"],
        "updatedAt": item["updated_at"],
    }

    contact = {
        "id": id,
        "name": item["contact_name"],
        "phonenumber": item["phone_number"],
        "email": None,
        "createdAt": item["created_at"],
        "updatedAt": item["updated_at"],
    }

    supplier = {
        "id": item["id"],
        "addressID": insert_address(address),
        "contactID": insert_contact(contact),
        "name": item["name"],
        "reference": item["reference"],
        "createdAt": item["created_at"],
        "updatedAt": item["updated_at"],
    }

    # Suppliers
    conn.execute(
        """INSERT INTO Suppliers (id, addressID, contactID, name, reference, createdAt, updatedAt)
           VALUES (:id, :addressID, :contactID, :name, :reference, :createdAt, :updatedAt)""",
        supplier,
    )

with open(f'{BASE_DIR}/warehouse.json', 'r') as json_file:
    data = json.load(json_file)

for item in data:
    id = id + 1

    address = {
        "id": id,
        "streetAddress": item["address"],
        "city": item["city"],
        "zipcode": item["zip_code"],
        "province": item["province"],
        "country": item["country"],
        "createdAt": item["created_at"],
        "updatedAt": item["updated_at"],
    }

    contact = {
        "id": id,
        "name": item["contact_name"],
        "phonenumber": item["contact_phone"],
        "email": item["contact_email"],
        "createdAt": item["created_at"],
        "updatedAt": item["updated_at"],
    }

    warehouse = {
        "id": item["id"],
        "addressID": insert_address(address),
        "contactID": insert_contact(contact),
        "code": item["code"],
        "name": item["name"],
        "createdAt": item["created_at"],
        "updatedAt": item["updated_at"],
    }

    # Warehouses
    conn.execute(
        """INSERT INTO Warehouses (id, addressID, contactID, code, name, createdAt, updatedAt)
           VALUES (:id, :addressID, :contactID, :code, :name, :createdAt, :updatedAt)""",
        warehouse,
    )


# --------------
# ITEM TYPES
conn.execute("DROP TABLE IF EXISTS ItemPreservations")
conn.execute("CREATE TABLE ItemPreservations (id int PRIMARY KEY, name text, createdAt, updatedAt, UNIQUE(name));")

conn.execute("DROP TABLE IF EXISTS ItemAssortments")
conn.execute("CREATE TABLE ItemAssortments (id int PRIMARY KEY, name text, createdAt, updatedAt, UNIQUE(name));")

conn.execute("DROP TABLE IF EXISTS ItemPackagings")
conn.execute("CREATE TABLE ItemPackagings (id int PRIMARY KEY, name text, createdAt, updatedAt, UNIQUE(name));")

with open(f'{BASE_DIR}/item_group.json', 'r') as json_file:
    data = json.load(json_file)

for item in data:
    itempreservation = {
        "id": item["id"],
        "name": item["name"],
        "createdAt": item["created_at"],
        "updatedAt": item["updated_at"],
    }

    conn.execute(
        """INSERT INTO ItemPreservations (id, name, createdAt, updatedAt)
        VALUES (:id, :name, :createdAt, :updatedAt)""",
        itempreservation,
    )

with open(f'{BASE_DIR}/item_line.json', 'r') as json_file:
    data = json.load(json_file)

for item in data:
    itemassortment = {
        "id": item["id"],
        "name": item["name"],
        "createdAt": item["created_at"],
        "updatedAt": item["updated_at"],
    }

    conn.execute(
        """INSERT INTO ItemAssortments (id, name, createdAt, updatedAt)
        VALUES (:id, :name, :createdAt, :updatedAt)""",
        itemassortment,
    )

with open(f'{BASE_DIR}/item_type.json', 'r') as json_file:
    data = json.load(json_file)

for item in data:
    itempackaging = {
        "id": item["id"],
        "name": item["name"],
        "createdAt": item["created_at"],
        "updatedAt": item["updated_at"],
    }

    conn.execute(
        """INSERT INTO ItemPackagings (id, name, createdAt, updatedAt)
        VALUES (:id, :name, :createdAt, :updatedAt)""",
        itempackaging,
    )


# --------------
# ITEMS

conn.execute("DROP TABLE IF EXISTS Items")
conn.execute("CREATE TABLE Items (id int PRIMARY KEY, packagingID int REFERENCES ItemPackagings(id), preservationID int REFERENCES ItemPreservations(id), " \
"assortmentID int REFERENCES ItemAssortments(id), supplierID int REFERENCES Suppliers(id), description text, " \
"barcode text, modelNumber text, commodityCode int, unitWeight real, caseSize int, supplierSKU text, createdAt, updatedAt, " \
"UNIQUE(packagingID, preservationID, assortmentID, supplierID, description, barcode, modelNumber, commodityCode, unitWeight, caseSize, supplierSKU));")

with open(f'{BASE_DIR}/item.json', 'r') as json_file:
    data = json.load(json_file)

for item in data:
    item = {
        "id": item["id"],
        "packagingID": item["item_type_id"],
        "preservationID": item["item_group_id"],
        "assortmentID": item["item_line_id"],
        "supplierID": item["supplier_id"],
        "description": item["description"],
        "barcode": item["barcode"],
        "modelNumber": item["model_number"],
        "commodityCode": item["commodity_code"],
        "unitWeight": item["unit_weight"],
        "caseSize": item["case_size"],
        "supplierSKU": item["supplier_sku"],
        "createdAt": item["created_at"],
        "updatedAt": item["updated_at"],
    }

    conn.execute(
        """INSERT INTO Items (id, packagingID, preservationID, assortmentID, supplierID, description, barcode, modelNumber, commodityCode, unitWeight, caseSize, supplierSKU, createdAt, updatedAt)
        VALUES (:id, :packagingID, :preservationID, :assortmentID, :supplierID, :description, :barcode, :modelNumber, :commodityCode, :unitWeight, :caseSize, :supplierSKU, :createdAt, :updatedAt)""",
        item,
    )


# --------------
# LOCATION

conn.execute("DROP TABLE IF EXISTS Locations")
conn.execute("CREATE TABLE Locations (id int PRIMARY KEY, warehouseID int REFERENCES Warehouses(id), code text, name text, createdAt, updatedAt);")

with open(f'{BASE_DIR}/location.json', 'r') as json_file:
    data = json.load(json_file)

for item in data:
    item = {
        "id": item["id"],
        "warehouseID": item["warehouse_id"],
        "code": item["code"],
        "name": item["name"],
        "createdAt": item["created_at"],
        "updatedAt": item["updated_at"],
    }

    conn.execute(
        """INSERT INTO Locations (id, warehouseID, code, name, createdAt, updatedAt)
        VALUES (:id, :warehouseID, :code, :name, :createdAt, :updatedAt)""",
        item,
    )


# --------------
# INVENTORY

conn.execute("DROP TABLE IF EXISTS Inventories")
conn.execute("CREATE TABLE Inventories (itemID int REFERENCES Items(id), locationID int REFERENCES Locations(id), quantityOnHand int, " \
"quantityExpected int, quantityOrdered int, quantityAllocated int, createdAt, updatedAt, UNIQUE(itemID, locationID));")

with open(f'{BASE_DIR}/inventory.json', 'r') as json_file:
    data = json.load(json_file)

for item in data:
    inventory = {
        "itemID": item["item_id"],
        "locationID": item["location_id"],
        "quantityOnHand": item["quantity_on_hand"],
        "quantityExpected": item["quantity_expected"],
        "quantityOrdered": item["quantity_ordered"],
        "quantityAllocated": item["quantity_allocated"],
        "createdAt": item["created_at"],
        "updatedAt": item["updated_at"],
    }

    conn.execute(
        """INSERT INTO Inventories (itemID, locationID, quantityOnHand, quantityExpected, quantityOrdered, quantityAllocated, createdAt, updatedAt)
        VALUES (:itemID, :locationID, :quantityOnHand, :quantityExpected, :quantityOrdered, :quantityAllocated, :createdAt, :updatedAt)""",
        inventory,
    )


# --------------
# ORDERS

conn.execute('DROP TABLE IF EXISTS "Orders"')
conn.execute('CREATE TABLE "Orders" (id int PRIMARY KEY, clientID int REFERENCES Clients(id), warehouseID int REFERENCES Warehouses(id), ' \
'shipToClientID int REFERENCES Clients(id), billToClientID int REFERENCES Clients(id), isShipped bool, orderDate, requestDate, ' \
'customerPONumber text, shippingNotes text, createdAt, updatedAt);')

with open(f'{BASE_DIR}/order.json', 'r') as json_file:
    data = json.load(json_file)

for item in data:
    order = {
        "id": item["id"],
        "clientID": item["client_id"],
        "warehouseID": item["warehouse_id"],
        "shipToClientID": item["ship_to_client_id"],
        "billToClientID": item["bill_to_client_id"],
        "isShipped": item["order_status"] == "Shipped",
        "orderDate": item["order_date"],
        "requestDate": item["request_date"],
        "customerPONumber": item["customer_po_number"],
        "shippingNotes": item["shipping_notes"],
        "createdAt": item["created_at"],
        "updatedAt": item["updated_at"],
    }

    conn.execute(
        """INSERT INTO "Orders" (id, clientID, warehouseID, shipToClientID, billToClientID, isShipped, orderDate, requestDate, customerPONumber, shippingNotes, createdAt, updatedAt)
        VALUES (:id, :clientID, :warehouseID, :shipToClientID, :billToClientID, :isShipped, :orderDate, :requestDate, :customerPONumber, :shippingNotes, :createdAt, :updatedAt)""",
        order,
    )


conn.execute("DROP TABLE IF EXISTS OrderItems")
conn.execute('CREATE TABLE OrderItems (orderID int REFERENCES "Orders"(id), itemID int REFERENCES Items(id), amount int, unitPrice decimal, UNIQUE(orderID, itemID));')

with open(f'{BASE_DIR}/order_item.json', 'r') as json_file:
    data = json.load(json_file)

for item in data:
    orderitem = {
        "orderID": item["order_id"],
        "itemID": item["item_id"],
        "amount": item["amount"],
        "unitPrice": item["unit_price"],
    }

    conn.execute(
        """INSERT INTO OrderItems (orderID, itemID, amount, unitPrice)
        VALUES (:orderID, :itemID, :amount, :unitPrice)""",
        orderitem,
    )


# --------------
# SHIPMENTS

conn.execute("DROP TABLE IF EXISTS ShipmentStatuses")
conn.execute("CREATE TABLE ShipmentStatuses (id int PRIMARY KEY, name text, UNIQUE(name));")

shipment_statuses = {"Scheduled": 1, "Transit": 2, "Delivered": 3}

for name, status_id in shipment_statuses.items():
    conn.execute(
        """INSERT INTO ShipmentStatuses (id, name)
        VALUES (:id, :name)""",
        {"id": status_id, "name": name},
    )


conn.execute("DROP TABLE IF EXISTS ShippingMethods")
conn.execute("CREATE TABLE ShippingMethods (id int PRIMARY KEY, name text, UNIQUE(name));")

shipping_methods = {"Standard": 1, "Express": 2, "Overnight": 3, "Freight": 4}

for name, method_id in shipping_methods.items():
    conn.execute(
        """INSERT INTO ShippingMethods (id, name)
        VALUES (:id, :name)""",
        {"id": method_id, "name": name},
    )


conn.execute("DROP TABLE IF EXISTS PaymentTypes")
conn.execute("CREATE TABLE PaymentTypes (id int PRIMARY KEY, name text, UNIQUE(name));")

payment_types = {"Automated": 1, "Manual": 2}

for name, payment_type_id in payment_types.items():
    conn.execute(
        """INSERT INTO PaymentTypes (id, name)
        VALUES (:id, :name)""",
        {"id": payment_type_id, "name": name},
    )


conn.execute("DROP TABLE IF EXISTS Shipments")
conn.execute('CREATE TABLE Shipments (id int PRIMARY KEY, orderID int REFERENCES "Orders"(id), timeShipped, isIncoming bool, ' \
'statusID int REFERENCES ShipmentStatuses(id), carrierName text, methodID int REFERENCES ShippingMethods(id), ' \
'paymentTypeID int REFERENCES PaymentTypes(id), createdAt, updatedAt);')

with open(f'{BASE_DIR}/shipment.json', 'r') as json_file:
    data = json.load(json_file)

for item in data:
    shipment = {
        "id": item["id"],
        "orderID": item["order_id"],
        "timeShipped": item["shipment_date"],
        "isIncoming": item["shipment_type"] == "Incoming",
        "statusID": shipment_statuses[item["shipment_status"]],
        "carrierName": item["carrier_name"],
        "methodID": shipping_methods[item["shipping_method"]],
        "paymentTypeID": payment_types[item["payment_type"]],
        "createdAt": item["created_at"],
        "updatedAt": item["updated_at"],
    }

    conn.execute(
        """INSERT INTO Shipments (id, orderID, timeShipped, isIncoming, statusID, carrierName, methodID, paymentTypeID, createdAt, updatedAt)
        VALUES (:id, :orderID, :timeShipped, :isIncoming, :statusID, :carrierName, :methodID, :paymentTypeID, :createdAt, :updatedAt)""",
        shipment,
    )


conn.execute("DROP TABLE IF EXISTS ShipmentItems")
conn.execute("CREATE TABLE ShipmentItems (shipmentID int REFERENCES Shipments(id), itemID int REFERENCES Items(id), amount int, UNIQUE(shipmentID, itemID));")

with open(f'{BASE_DIR}/shipment_item.json', 'r') as json_file:
    data = json.load(json_file)

for item in data:
    shipmentitem = {
        "shipmentID": item["shipment_id"],
        "itemID": item["item_id"],
        "amount": item["amount"],
    }

    conn.execute(
        """INSERT INTO ShipmentItems (shipmentID, itemID, amount)
        VALUES (:shipmentID, :itemID, :amount)""",
        shipmentitem,
    )


# --------------
# TRANSFERS

conn.execute("DROP TABLE IF EXISTS Transfers")
conn.execute("CREATE TABLE Transfers (id int PRIMARY KEY, fromLocationID int REFERENCES Locations(id), toLocationID int REFERENCES Locations(id), " \
"isScheduled bool, createdAt, updatedAt);")

with open(f'{BASE_DIR}/transfer.json', 'r') as json_file:
    data = json.load(json_file)

for item in data:
    transfer = {
        "id": item["id"],
        "fromLocationID": item["from_location_id"],
        "toLocationID": item["to_location_id"],
        "isScheduled": item["transfer_status"] == "Scheduled",
        "createdAt": item["created_at"],
        "updatedAt": item["updated_at"],
    }

    conn.execute(
        """INSERT INTO Transfers (id, fromLocationID, toLocationID, isScheduled, createdAt, updatedAt)
        VALUES (:id, :fromLocationID, :toLocationID, :isScheduled, :createdAt, :updatedAt)""",
        transfer,
    )


conn.execute("DROP TABLE IF EXISTS TransferItems")
conn.execute("CREATE TABLE TransferItems (transferID int REFERENCES Transfers(id), itemID int REFERENCES Items(id), amount int, UNIQUE(transferID, itemID));")

with open(f'{BASE_DIR}/transfer_item.json', 'r') as json_file:
    data = json.load(json_file)

for item in data:
    transferitem = {
        "transferID": item["transfer_id"],
        "itemID": item["item_id"],
        "amount": item["amount"],
    }

    conn.execute(
        """INSERT INTO TransferItems (transferID, itemID, amount)
        VALUES (:transferID, :itemID, :amount)""",
        transferitem,
    )


# --------------
# USERS + ROLES

conn.execute("DROP TABLE IF EXISTS Users")
conn.execute("CREATE TABLE Users (id int PRIMARY KEY, apiKey text, createdAt, updatedAt, UNIQUE(apiKey));")

conn.execute("DROP TABLE IF EXISTS Roles")
conn.execute("CREATE TABLE Roles (id int PRIMARY KEY, name text, createdAt, updatedAt, UNIQUE(name));")

conn.execute("DROP TABLE IF EXISTS UserRoles")
conn.execute("CREATE TABLE UserRoles (userID int REFERENCES Users(id), roleID int REFERENCES Roles(id), UNIQUE(userID, roleID));")

now = datetime.now(timezone.utc).strftime("%Y-%m-%dT%H:%M:%SZ")

roles = {
    "Dashboard User": 1,
    "Facility Manager": 2,
    "Smartglass User": 3,
    "Order Picker": 4,
    "Station User": 5,
    "Shipping Station User": 6,
    "Receiving Station User": 7,
}

for name, role_id in roles.items():
    conn.execute(
        """INSERT INTO Roles (id, name, createdAt, updatedAt)
        VALUES (:id, :name, :createdAt, :updatedAt)""",
        {"id": role_id, "name": name, "createdAt": now, "updatedAt": now},
    )

app_roles = {
    "analytics_dashboard": "Dashboard User",
    "facility_management": "Facility Manager",
    "smartglass_reader": "Smartglass User",
    "order_picker": "Order Picker",
    "shipping_station": "Shipping Station User",
    "receiving_station": "Receiving Station User",
}

with open(f'{BASE_DIR}/user.json', 'r') as json_file:
    data = json.load(json_file)

id = 0

for item in data:
    if item["app"] == "test":
        continue

    id = id + 1
    user = {
        "id": id,
        "apiKey": item["api_key"],
        "createdAt": now,
        "updatedAt": now,
    }

    conn.execute(
        """INSERT INTO Users (id, apiKey, createdAt, updatedAt)
        VALUES (:id, :apiKey, :createdAt, :updatedAt)""",
        user,
    )

    userrole = {
        "userID": id,
        "roleID": roles[app_roles[item["app"]]],
    }

    conn.execute(
        """INSERT INTO UserRoles (userID, roleID)
        VALUES (:userID, :roleID)""",
        userrole,
    )


conn.commit()
conn.close()
