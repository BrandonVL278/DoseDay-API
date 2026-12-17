"""Run against a disposable DoseDay instance/DB: python3 tests/schedules_and_stock.py."""
import datetime as dt
import json
import os
import urllib.error
import urllib.request
import uuid

BASE = os.environ.get("DOSEDAY_TEST_URL", "http://localhost:55507").rstrip("/") + "/api"
TODAY = dt.datetime.now(dt.timezone.utc).date()


def date(offset):
    return (TODAY + dt.timedelta(days=offset)).isoformat()


def day(offset):
    return (TODAY.weekday() + offset + 1) % 7  # .NET DayOfWeek: Sunday = 0


def request(path, *, method="GET", body=None, token=None, status=200):
    headers = {"Content-Type": "application/json"}
    if token:
        headers["Authorization"] = "Bearer " + token
    req = urllib.request.Request(
        BASE + path, data=json.dumps(body).encode() if body is not None else None,
        headers=headers, method=method,
    )
    try:
        with urllib.request.urlopen(req, timeout=15) as response:
            assert response.status == status, (path, response.status, status)
            raw = response.read()
            return json.loads(raw) if raw else None
    except urllib.error.HTTPError as error:
        if error.code != status:
            raise AssertionError((path, error.code, error.read().decode())) from error


def register():
    name = "dosedaytest" + uuid.uuid4().hex[:12]
    return request("/auth/register", method="POST", body={
        "email": f"{name}@example.test", "userName": name, "timeZoneId": "UTC",
        "password": "TestOnly_123!", "confirmPassword": "TestOnly_123!",
    })["token"]


def main():
    token, other = register(), register()
    item = request("/items", method="POST", token=token, status=201, body={
        "name": "Smoke test", "startingQuantity": 10, "unit": "servings",
        "colorHex": "#0000FF", "alertThresholdPercent": 20,
    })
    assert item["availableQuantity"] == 10
    path = f"/items/{item['id']}"
    schedule = dict(quantityPerOccurrence=2, startsOn=date(-1), endsOn=date(7),
                    localTime="08:00:00", days=[day(-1), day(2), day(3), day(5)])
    sid = request(path + "/schedules", token=token, method="POST", body=schedule, status=201)["id"]
    occurrence_path = path + f"/occurrences?startDate={date(-2)}&endDate={date(7)}"

    def occurrences():
        rows = request(occurrence_path, token=token)
        result = {row["occurrenceDate"]: row for row in rows if row["usageScheduleId"] == sid}
        assert len(result) == sum(row["usageScheduleId"] == sid for row in rows)
        return result

    def stock(expected):
        assert request(path, token=token)["availableQuantity"] == expected
        listed = next(row for row in request("/items", token=token) if row["id"] == item["id"])
        assert listed["availableQuantity"] == expected

    past = occurrences()[date(-1)]
    assert past["status"] == 1 and past["consumedQuantity"] == 2
    stock(8)
    assert request(occurrence_path, token=other) == []
    request(path, token=other, status=404)

    def mark(row, status, qty):
        request(f"/occurrences/{row['id']}", method="PUT", token=token, status=204,
                body={"status": status, "consumedQuantity": qty})

    mark(past, 3, 0.5)  # partial
    stock(9.5)
    mark(past, 2, 0)  # skipped
    stock(10)
    for kind, quantity in [(0, 3), (1, -1)]:
        request(path + "/inventory-movements", method="POST", token=token,
                body={"type": kind, "quantityChange": quantity})
    stock(12)

    first = occurrences()
    mark(first[date(6)], 2, 0)
    changed = schedule | dict(startsOn=date(-2), days=[day(-2), day(3), day(4)],
                              quantityPerOccurrence=3, localTime="10:00:00", isActive=True)
    edit_path = f"/schedules/{sid}"
    request(edit_path, method="PUT", token=token, body=changed, status=204)
    rows = occurrences()
    assert date(2) not in rows and date(-2) not in rows
    assert rows[date(-1)]["id"] == past["id"] and rows[date(-1)]["status"] == 2
    assert rows[date(3)]["id"] == first[date(3)]["id"]
    assert rows[date(3)]["scheduledTime"] == "10:00:00" and rows[date(3)]["plannedQuantity"] == 3
    assert rows[date(4)]["status"] == 0 and rows[date(6)]["status"] == 2
    stock(12)

    request(edit_path, method="PUT", token=token, body=changed | {"isActive": False}, status=204)
    assert set(occurrences()) == {date(-1), date(6)}
    request(edit_path, method="PUT", token=token, body=changed, status=204)

    update = {key: item[key] for key in ("name", "unit", "colorHex", "alertThresholdPercent")}
    request(path, method="PUT", token=token, body=update | {"isActive": False}, status=204)
    assert set(occurrences()) == {date(-1), date(6)}
    request(path, method="PUT", token=token, body=update | {"isActive": True}, status=204)
    assert date(3) in occurrences() and date(-2) not in occurrences()
    stock(12)
    timed = dict(quantityPerOccurrence=1, startsOn=date(0), endsOn=date(0),
                 localTime="00:00:00", days=[day(0)])
    request(path + "/schedules", token=token, method="POST", body=timed, status=201)
    stock(11)
    request(path + "/schedules", token=token, method="POST",
            body=timed | {"localTime": None}, status=201)
    stock(11)  # Untimed today does not count until the day ends.
    print("PASS: schedule edits, history, deactivation/reactivation, stock, and account isolation")


if __name__ == "__main__":
    main()
