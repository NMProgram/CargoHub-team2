# CargoHub 2026/2027

## Description

CargoHub manages the warehouses for one of the largest supermarket chains in
the Netherlands.

We operate 10 warehouses that serves as a link between our
suppliers and about 300 supermarkets and have some exciting expansions
planned for the near future, including talks with two potential new clients.

## Overview

This repo aims to fix the code left by the original developers using a RESTful approach to our API, focusing on documentation and testing.

Once we've achieved that goal, we aim to extend the functionality of this system to become something more than what was left by the original team.

## Container Setup

The Docker container is required to test the application. Use the following commands to set it up locally.

Ensure that Docker Desktop is running and you have Docker Engine installed.

You can optionally create an alias for these commands (see below).

### Setup

```pwsh
docker compose up -d --build
```

### Teardown

```bash
docker compose down
```

### Alias

```bash
alias dcu='docker compose up -d --build'
alias dcd='docker compose down'
```
