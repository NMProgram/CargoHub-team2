import threading

NOTIFICATION_UPDATE_INTERVAL_SEC: int = 30

# Note: this is just for testing some basic logic!!!

# TODO: expand to:
# - Send push notifications to subscribed mobile devices (e.g. hand-helds)
# - Email export jobs to subscribers
_queue: list[str] = ["Dummy message"]


def push(notification: str) -> None:
    global _queue
    _queue.append(notification)


def send() -> None:
    if len(_queue) > 0:
        notification = _queue.pop(0)
        print(notification)
    threading.Timer(NOTIFICATION_UPDATE_INTERVAL_SEC, send).start()


def start() -> None:
    send()
