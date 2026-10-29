from models.clients import Clients
from pytest import mark


def get_data():
    return [
        {
            "id": 1,
            "name": "Jumbo Amersfoort Leusderweg",
            "address": "Leusderweg 152",
            "city": "Amersfoort",
            "zip_code": "9704WL",
            "province": "Drenthe",
            "country": "Netherlands",
            "contact_name": "Thomas Spruyt",
            "contact_phone": "(0252) 880957",
            "contact_email": "heerkenssofia@koninklijke.com",
            "created_at": "2024-05-02T19:57:33Z",
            "updated_at": "2024-05-20T21:17:44Z"
        },
        {
            "id": 2,
            "name": "Jumbo Amersfoort Wiekslag",
            "address": "Wiekslag 261",
            "city": "Amersfoort",
            "zip_code": "8911EW",
            "province": "Flevoland",
            "country": "Netherlands",
            "contact_name": "Casper van Olst",
            "contact_phone": "+31(0)48 9638346",
            "contact_email": "tijmen87@post.com",
            "created_at": "2024-05-23T15:18:27Z",
            "updated_at": "2024-06-01T22:14:04Z"
        },
        {
            "id": 3,
            "name": "Jumbo Amersfoort Pieter Stastokerf",
            "address": "Pieter Stastokerf 6-8",
            "city": "Amersfoort",
            "zip_code": "4098 LO",
            "province": "Noord-Holland",
            "country": "Netherlands",
            "contact_name": "Ben Cornelisz",
            "contact_phone": "(010) 5183473",
            "contact_email": "karlijnvan-noort@van.com",
            "created_at": "2024-03-21T01:25:29Z",
            "updated_at": "2024-04-08T09:51:26Z"
        },
        {
            "id": 4,
            "name": "Jumbo Amersfoort Den Blanken Emiclaer",
            "address": "Emiclaerhof 248",
            "city": "Amersfoort",
            "zip_code": "7165AD",
            "province": "Utrecht",
            "country": "Netherlands",
            "contact_name": "Nout Giselmeyer",
            "contact_phone": "065 1333872",
            "contact_email": "rle-grand@de.com",
            "created_at": "2024-03-02T10:26:22Z",
            "updated_at": "2024-03-11T14:39:56Z"
        },
        {
            "id": 5,
            "name": "Jumbo Leusden De Biezenkamp",
            "address": "De Biezenkamp 5",
            "city": "Leusden",
            "zip_code": "9810 AF",
            "province": "Zuid-Holland",
            "country": "Netherlands",
            "contact_name": "Dave le Gallen-van Salmen",
            "contact_phone": "(036)-0260647",
            "contact_email": "sven87@linschoten.com",
            "created_at": "2026-05-18T03:27:21Z",
            "updated_at": "2026-06-10T10:59:26Z"
        }
    ]


def get_clients():
    clients = Clients("/", is_debug=True)
    clients.data = get_data()
    return clients


def test_get_client_with_valid_id():
    # Given
    ID: int = 3

    clients = get_clients()

    EXP_CLIENT = clients.data[ID - 1]

    # When
    FOUND = clients.get_client(ID)

    # Then
    assert EXP_CLIENT == FOUND, f"Client with ID {ID} should be found"


def test_get_client_with_invalid_id():
    # Given
    ID: int = -1
    clients = get_clients()

    # When
    FOUND = clients.get_client(ID)

    # Then
    assert not FOUND, f"Client with ID {ID} should not be found"


def test_get_clients():
    # Given
    clients = get_clients()

    # When
    ALL = clients.get_clients()

    # Then
    assert clients.data == ALL, "Not all Clients were found"


def test_add_client_with_content():
    # Given
    clients = get_clients()

    client: dict = clients.get_client(1)

    client["id"] = 6

    # When
    clients.add_client(client)
    LAST = clients.data[-1]

    # Then
    assert client == LAST, "Client was not added"


@mark.parametrize("content", [
    {},
    {"id": 1, "name": "person"}
])
def test_add_client_with_invalid_content(content: dict):
    # Given
    clients = get_clients()

    TOTAL_CLIENTS = len(clients.data)

    # When
    clients.add_client(content)

    # Then
    assert TOTAL_CLIENTS == len(clients.data), "Invalid content should not be added."


def test_update_client_with_content():
    # Given
    ID: int = 2

    clients = get_clients()

    client: dict = clients.get_client(5)
    client["id"] = ID

    # When
    clients.update_client(ID, client)

    # Then
    assert client == clients.get_client(ID), "Client was not updated"


@mark.parametrize("content", [
    {},
    {"id": 1, "name": "person"}
])
def test_update_client_with_invalid_content(content: dict):
    # Given
    ID: int = 2

    clients = get_clients()

    EXP_CLIENT = clients.get_client(ID)

    # When
    clients.update_client(ID, content)

    # Then
    assert EXP_CLIENT == clients.get_client(ID), "Invalid content should not be updated."


def test_remove_client():
    # Given
    ID: int = 3

    clients = get_clients()

    # When
    clients.remove_client(ID)

    # Then
    assert not clients.get_client(ID), "Client was not removed"
