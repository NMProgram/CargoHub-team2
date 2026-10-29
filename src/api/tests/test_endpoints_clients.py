import requests
from json import loads
from http import HTTPStatus
from sys import maxsize


#region Helper Methods

def create_url(path: str):
    PORT = 3000
    return f'http://localhost:{PORT}/api/v1/{path}'


def get_headers(api_key="TEST"):
    return {"Content-Type": "application/json", "API_KEY": api_key}


def create_client(id: int):
    return {
        "id": id,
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
    }


#region GET

def test_get_client_with_found_id():
    # Given
    ID = 1

    endpoint: str = create_url(f"clients/{ID}")

    exp_body: dict = create_client(id=ID)

    # When
    found = requests.get(endpoint, headers=get_headers())

    # Then
    assert loads(found.content) == exp_body, f"Client with ID {ID} should be found."
    assert found.status_code == HTTPStatus.OK, "Status code was not OK."


def test_get_client_with_missing_id():
    # Given
    ID = -1

    endpoint: str = create_url(f"clients/{ID}")

    # When
    found = requests.get(endpoint, headers=get_headers())

    # Then
    assert not found, f"Client with ID {ID} should not be found."
    assert found.status_code == HTTPStatus.NOT_FOUND, "Status code was not NOT_FOUND."


#region POST

def test_post_client_with_valid_id():
    # Given
    ID = maxsize

    endpoint: str = create_url("clients")

    req_body: dict = create_client(id=ID)

    # When
    post_req = requests.post(endpoint, headers=get_headers(), json=req_body)
    found = requests.get(f"{endpoint}/{ID}", headers=get_headers()).content

    # Then
    assert loads(found) == req_body, "Client should be posted."
    assert post_req.status_code == HTTPStatus.CREATED, "Status code was not CREATED."


def test_post_client_with_invalid_id():
    # Given
    ID = -1

    endpoint: str = create_url("clients")

    req_body: dict = create_client(id=ID)

    # When
    post_req = requests.post(endpoint, headers=get_headers(), json=req_body)
    found = requests.get(f"{endpoint}/{ID}", headers=get_headers()).content

    # Then
    assert not loads(found), "Client should not be posted."
    assert post_req.status_code == HTTPStatus.BAD_REQUEST, "Status code was not BAD_REQUEST."


#region PUT

def test_put_client_creating_new_client():
    # Given
    ID = maxsize

    endpoint: str = create_url(f"clients/{ID}")

    req_body: dict = create_client(id=ID)

    # When
    put_req = requests.put(endpoint, headers=get_headers(), json=req_body)
    found = requests.get(endpoint, headers=get_headers()).content

    # Then
    assert loads(found) == req_body, "Client was not created."
    assert put_req.status_code == HTTPStatus.CREATED, "Status code was not CREATED."


def test_put_existing_client():
    # Given
    ID = 300

    endpoint: str = create_url(f"clients/{ID}")

    new_client = create_client(id=1)
    # When
    put_req = requests.put(endpoint, headers=get_headers(), json=new_client)
    found = requests.get(endpoint, headers=get_headers()).content

    # Then
    assert loads(found) == new_client, "Client was not changed."
    assert put_req.status_code == HTTPStatus.OK, "Status code was not CREATED."


def test_put_client_with_invalid_id():
    # Given
    ID = -1

    endpoint: str = create_url(f"clients/{ID}")

    new_client = create_client(id=1)

    # When
    put_req = requests.put(endpoint, headers=get_headers(), json=new_client)
    found = requests.get(endpoint, headers=get_headers()).content

    # Then
    assert not loads(found), f"Client with ID {ID} should not be created."
    assert put_req.status_code == HTTPStatus.BAD_REQUEST, "Status code was not BAD_REQUEST."


#region DELETE

def test_delete_found_client():
    # Given
    ID = 1

    endpoint: str = create_url(f"clients/{ID}")

    # When
    delete_req = requests.delete(endpoint, headers=get_headers())
    found = requests.get(endpoint, headers=get_headers()).content

    # Then
    assert not loads(found), "Client was not deleted."
    assert delete_req.status_code == HTTPStatus.NO_CONTENT, "Status code was not NO_CONTENT."


def test_delete_not_found_client():
    # Given
    endpoint: str = create_url(f"clients/{maxsize}")

    # When
    delete_req = requests.delete(endpoint, headers=get_headers())

    # Then
    assert delete_req.status_code == HTTPStatus.NOT_FOUND, "Status code was not NOT_FOUND."


def test_delete_client_with_invalid_id():
    # Given
    endpoint: str = create_url("clients/-1")

    # When
    delete_req = requests.delete(endpoint, headers=get_headers())

    # Then
    assert delete_req.status_code == HTTPStatus.BAD_REQUEST, "Status code was not BAD_REQUEST."
