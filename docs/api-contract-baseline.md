# API contract baseline (pre-MediatR-removal snapshot)

Captured 2026-12-27 before replacing MediatR with direct handler injection.
All endpoints below must keep their routes, verbs, status codes, and serialized
JSON property names after the refactor. Property sets are listed with the exact
camelCase names System.Text.Json produces for controller responses/bodies.

## Routes

| Feature | Route | Verb |
| --- | --- | --- |
| Items | `GET /api/Items?userId=` | GET |
| Items | `GET /api/Items/GetItemsByStoreId?storeId=&userId=` | GET |
| Items | `GET /api/Items/{id}` | GET |
| Items | `PUT /api/Items/{id}` | PUT |
| Items | `POST /api/Items` | POST |
| Items | `DELETE /api/Items/{id}` | DELETE |
| Stores | `GET /api/Stores` | GET |
| Stores | `GET /api/Stores/GetStoresWithItemsByUser?userId=` | GET |
| Stores | `GET /api/Stores/{id}` | GET |
| Stores | `POST /api/Stores` | POST |
| Stores | `DELETE /api/Stores/{id}` | DELETE |
| Prices | `GET /api/Prices` | GET |
| Prices | `GET /api/Prices/Estimate?userId=` | GET |
| Prices | `GET /api/Prices/{itemId}` | GET |
| Prices | `POST /api/Prices` | POST |
| Prices | `DELETE /api/Prices/{id}` | DELETE |
| Users | `POST /api/User/Register` | POST |
| Users | `POST /api/User/Login` | POST |
| ErrorLogs | unchanged, not touched by this refactor | any |

## Serialized JSON property sets

ASP.NET Core serializes controller payloads with the camelCase naming policy,
so every payload's property names are derived from the CLR property names of
the entity returned today. These exact sets must be reproduced by the response
records.

- Item payload (`Item` entity): `id`, `userId`, `name`, `previousPrice`,
  `lastStoreId`, `currentStoreId`, `purchased`, `createdDate`, `modifiedDate`,
  `isDeleted`
- Store payload (`Store` entity): `id`, `name`, `createdDate`, `modifiedDate`,
  `isDeleted` (`Store.Name` also carries `[JsonPropertyName("name")]`, which is
  identical to the camelCase policy output)
- Price payload (`Price` entity): `id`, `itemId`, `userId`, `currentPrice`,
  `storeId`, `dateOfPrice`, `createdDate`, `modifiedDate`, `isDeleted`
- User payload (`User` entity, register response): `id`, `username`, `email`,
  `password`, `admin`, `validated`, `createdDate`, `modifiedDate`, `isDeleted`
- Login payload (`LoginResponse`): `userId`, `accessToken`
- Prices estimate (`GET /api/Prices/Estimate`): a JSON-encoded decimal string
  (e.g. `"4.16"`), unchanged

Notes:
- Audit fields (`createdDate`, `modifiedDate`, `isDeleted`) stay in payloads in
  this refactor to keep the contract byte-compatible; trimming them is a
  deliberate follow-up.
- POST/PUT bodies bind the same property sets today (entity binding), so the
  request records accept the same fields.
- POST `/api/Stores` currently returns `200` with an empty `{}` body (MediatR
  `Unit`); after the refactor it returns `200` with the created store payload
  (approved plan change; status code intentionally unchanged).
