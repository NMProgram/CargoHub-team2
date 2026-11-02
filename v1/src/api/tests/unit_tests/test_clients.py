from v1.src.api.providers.data_provider import fetch_client_pool
from pytest import mark


def fetch_clients():
    repo = fetch_client_pool()
    repo.data = repo.data.copy()
    return repo


def test_get_client_when_found():
    # Given
    repo = fetch_clients()

    # When
    FOUND = repo.get_client(1)

    # Then
    assert FOUND, "Client should be found"


def test_get_client_with_no_clients():
    # Given
    repo = fetch_clients()

    # When
    FOUND = repo.get_client(-1)

    # Then
    assert not FOUND, "No Client should be found."


def test_get_clients():
    # Given
    repo = fetch_clients()

    # When
    FOUND = repo.get_clients()

    # Then
    assert len(FOUND) == 3, "Not all Clients were found"


def test_add_client_with_content():
    # Given
    ID = 4

    repo = fetch_clients()

    CLIENT = repo.get_client(1).copy()
    CLIENT["id"] = ID

    # When
    repo.add_client(CLIENT)

    # Then
    assert CLIENT == repo.get_client(ID), "Client was not added"


@mark.parametrize("content", [
    {},
    {"id": 1, "name": "person"}
])
def test_add_client_with_invalid_content(content: dict):
    # Given
    repo = fetch_clients()

    # When
    repo.add_client(content)

    # Then
    assert any(repo.data), "Invalid content should not be added."


def test_update_client_with_content():
    # Given
    ID: int = 1

    repo = fetch_clients()

    CLIENT = repo.get_client(ID).copy()
    CLIENT["name"] = "Some Name"

    # When
    repo.update_client(ID, CLIENT)

    # Then
    assert CLIENT == repo.get_client(ID), "Client was not updated"


@mark.parametrize("content", [
    {},
    {"id": 1, "name": "person"}
])
def test_update_client_with_invalid_content(content: dict):
    # Given
    ID = 2

    repo = fetch_clients()

    CLIENT = repo.get_client(ID)

    # When
    repo.update_client(ID, content)

    # Then
    assert CLIENT == repo.get_client(ID), "Invalid content should not be updated."


def test_remove_client():
    # Given
    ID: int = 1

    repo = fetch_clients()

    # When
    repo.remove_client(ID)

    # Then
    assert not repo.get_client(ID), "Client was not removed"


def test_remove_client_when_not_found():
    # Given
    ID: int = -1

    repo = fetch_clients()

    TOTAL_CLIENTS = len(repo.data)

    # When
    repo.remove_client(ID)

    # Then
    assert len(repo.data) == TOTAL_CLIENTS, "A missing Client should not be removed."
