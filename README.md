# DoseDay API

## Schedules and inventory

- Apply the EF Core migrations to the configured PostgreSQL database before running this version: `dotnet ef database update --project DoseDay`.
- Editing or deactivating a schedule reconciles future pending occurrences immediately. Recorded and elapsed occurrences are kept. Reactivation does not create new occurrences for elapsed dates. A scheduled time is interpreted in the user's time zone; an occurrence without a time is due at the end of its local day.
- `GET /api/items` and `GET /api/items/{id}` include `availableQuantity`: starting quantity plus signed inventory movements minus consumed amounts, including partial consumption and pending occurrences that are already due. Skipped and not-yet-due pending occurrences do not reduce stock. A negative balance is allowed so discrepancies aren't hidden.

### API smoke test

With the API running against a **disposable, migrated PostgreSQL database**, run `python3 tests/schedules_and_stock.py`. Set `DOSEDAY_TEST_URL` to the API origin if it differs from `http://localhost:55507`. The test creates two fictitious accounts and leaves its test records in that database.
