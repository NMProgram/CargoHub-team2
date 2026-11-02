import json

from v1.src.api.models.base import Base

CLIENTS = [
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
]

class Clients(Base):
    def __init__(self, root_path, is_debug=False):
        self.data_path = root_path + "client.json"
        self.load(is_debug)

    def get_clients(self):
        return self.data

    def get_client(self, client_id):
        for x in self.data:
            if x["id"] == client_id:
                return x
        return None

    def add_client(self, client):
        client["created_at"] = self.get_timestamp()
        client["updated_at"] = self.get_timestamp()
        self.data.append(client)

    def update_client(self, client_id, client):
        client["updated_at"] = self.get_timestamp()
        for i in range(len(self.data)):
            if self.data[i]["id"] == client_id:
                self.data[i] = client
                break

    def remove_client(self, client_id):
        for x in self.data:
            if x["id"] == client_id:
                self.data.remove(x)

    def load(self, is_debug):
        if is_debug:
            self.data = CLIENTS
        else:
            f = open(self.data_path, "r")
            self.data = json.load(f)
            f.close()

    def save(self):
        f = open(self.data_path, "w")
        json.dump(self.data, f)
        f.close()