import requests
from json import loads
from http import HTTPStatus

from v1.src.api.models.clients import CLIENTS


def create_url(path: str):
    PORT = 3000
    return f'http://localhost:{PORT}/api/v1/{path}'


def get_headers(api_key="TEST"):
    return {"Content-Type": "application/json", "API_KEY": api_key}


def test_get_client_with_found_id():
    # Given
    ID = 1

    ENDPOINT: str = create_url(f"clients/{ID}")

    EXP_BODY: dict = CLIENTS[ID - 1]

    # When
    FOUND = requests.get(ENDPOINT, headers=get_headers())

    # Then
    assert loads(FOUND.content) == EXP_BODY, "Client should be found."
    assert FOUND.status_code == HTTPStatus.OK, "Status code should be 200 OK."


def test_get_client_with_missing_id():
    # Given
    ID = -1

    ENDPOINT: str = create_url(f"clients/{ID}")

    # When
    GET_REQ = requests.get(ENDPOINT, headers=get_headers())

    # Then
    assert not loads(GET_REQ.content), "Client with invalid ID should not be found."
    assert GET_REQ.status_code == HTTPStatus.NOT_FOUND, "Status code should be 404 Not Found."


def test_post_client_with_valid_id():
    # Given
    ID = 9999

    ENDPOINT: str = create_url("clients")

    req_body: dict = CLIENTS[-1].copy()
    req_body["id"] = 99999

    # When
    POST_REQ = requests.post(ENDPOINT, headers=get_headers(), json=req_body)
    GET_REQ = requests.get(f"{ENDPOINT}/{ID}", headers=get_headers())

    # Then
    assert loads(GET_REQ.content) == req_body, "Client should be posted."
    assert POST_REQ.status_code == HTTPStatus.CREATED, "Status code should be 201 Created."


def test_post_client_with_invalid_id():
    # Given
    ID = -1

    ENDPOINT: str = create_url("clients")

    req_body: dict = CLIENTS[-1].copy()
    req_body["id"] = ID

    # When
    POST_REQ = requests.post(ENDPOINT, headers=get_headers(), json=req_body)
    GET_REQ = requests.get(f"{ENDPOINT}/{ID}", headers=get_headers())

    # Then
    assert not loads(GET_REQ.content), "Client should not be posted."
    assert POST_REQ.status_code == HTTPStatus.BAD_REQUEST, "Status code should be 400 Bad Request."


def test_put_client_creating_new_client():
    # Given
    ID = 99999

    ENDPOINT: str = create_url(f"clients/{ID}")

    req_body: dict = CLIENTS[0].copy()
    req_body["id"] = ID

    # When
    PUT_REQ = requests.put(ENDPOINT, headers=get_headers(), json=req_body)
    GET_REQ = requests.get(ENDPOINT, headers=get_headers())

    # Then
    assert loads(GET_REQ.content) == req_body, "Client was not created."
    assert PUT_REQ.status_code == HTTPStatus.CREATED, "Status code should be 201 Created."


def test_put_existing_client():
    # Given
    ID = 20

    ENDPOINT: str = create_url(f"clients/{ID}")

    new_client = CLIENTS[-1].copy()
    new_client["id"] = ID
    new_client["name"] = "Some new name"

    # When
    PUT_REQ = requests.put(ENDPOINT, headers=get_headers(), json=new_client)
    GET_REQ = requests.get(ENDPOINT, headers=get_headers())

    # Then
    assert loads(GET_REQ.content) == new_client, "Client was not changed."
    assert PUT_REQ.status_code == HTTPStatus.OK, "Status code should be 200 OK."


def test_put_client_with_invalid_id():
    # Given
    ID = -1

    ENDPOINT: str = create_url(f"clients/{ID}")

    new_client = CLIENTS[0].copy()
    new_client["id"] = ID

    # When
    PUT_REQ = requests.put(ENDPOINT, headers=get_headers(), json=new_client)
    GET_REQ = requests.get(ENDPOINT, headers=get_headers())

    # Then
    assert not loads(GET_REQ.content), "Client with invalid ID should not be created."
    assert PUT_REQ.status_code == HTTPStatus.BAD_REQUEST, "Status code should be 400 Bad Request."


# #region DELETE

def test_delete_found_client():
    # Given
    ID = 1

    ENDPOINT: str = create_url(f"clients/{ID}")

    # When
    DELETE_REQ = requests.delete(ENDPOINT, headers=get_headers())
    GET_REQ = requests.get(ENDPOINT, headers=get_headers())

    # Then
    assert not loads(GET_REQ.content), "Client was not deleted."
    assert DELETE_REQ.status_code == HTTPStatus.NO_CONTENT, "Status code should be 204 No Content."


def test_delete_not_found_client():
    # Given
    ENDPOINT: str = create_url("clients/999999")

    # When
    DELETE_REQ = requests.delete(ENDPOINT, headers=get_headers())

    # Then
    assert DELETE_REQ.status_code == HTTPStatus.NOT_FOUND, "Status code should be 404 Not Found."


def test_authentication_fail():
    # Given
    HEADERS = get_headers(api_key="Invalid")

    ENDPOINT: str = create_url("clients")

    # When
    GET_REQ = requests.get(ENDPOINT, headers=HEADERS)

    # Then
    assert GET_REQ.status_code == HTTPStatus.UNAUTHORIZED, "Status code should be 401 Unauthorized"
