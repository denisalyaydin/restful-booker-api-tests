# Bug Reports – Restful Booker API

Found during exploratory and automated testing on 18.12.2026.
Base URL: `https://restful-booker.herokuapp.com`.
Each bug has a matching test in [`KnownBugTests.cs`](../Tests/KnownBugTests.cs)
that describes the correct behaviour and fails until the bug is fixed.

| ID | Title | Severity | Priority |
|----|-------|----------|----------|
| API-BUG-01 | Missing required field returns 500 instead of 400 | High | High |
| API-BUG-02 | Empty request body returns 500 instead of 400 | High | High |
| API-BUG-03 | Negative total price is accepted | High | High |
| API-BUG-04 | Text value for total price is saved as `null` | Medium | Medium |
| API-BUG-05 | Check-out date before check-in date is accepted | High | High |
| API-BUG-06 | Invalid date is saved as `"0NaN-aN-aN"` | Medium | Medium |
| API-BUG-07 | Empty first and last name are accepted | Medium | Medium |
| API-BUG-08 | Wrong credentials return 200 instead of 401 | Medium | Low |
| API-BUG-09 | Deleted / non-existing booking returns 405 instead of 404 on DELETE and PUT | Low | Low |
| API-BUG-10 | Successful DELETE returns 201 Created | Low | Low |
| API-BUG-11 | Successful POST /booking returns 200 instead of 201 Created | Low | Low |

---

## API-BUG-01 – Missing required field returns 500 instead of 400

**Severity:** High · **Priority:** High

**Request**
```http
POST /booking
Content-Type: application/json

{ "lastname": "Petrov", "totalprice": 150, "depositpaid": true,
  "bookingdates": { "checkin": "2027-03-10", "checkout": "2027-03-15" } }
```
**Expected:** `400 Bad Request` with a message that `firstname` is required
**Actual:** `500 Internal Server Error`
**Impact:** a client error is reported as a server crash; the client gets no hint what is wrong.

## API-BUG-02 – Empty request body returns 500 instead of 400

**Severity:** High · **Priority:** High

**Request:** `POST /booking` with body `{}`
**Expected:** `400 Bad Request`
**Actual:** `500 Internal Server Error`

## API-BUG-03 – Negative total price is accepted

**Severity:** High · **Priority:** High

**Request:** `POST /booking` with `"totalprice": -100` (all other fields valid)
**Expected:** `400 Bad Request`
**Actual:** `200 OK`, the booking is saved with `"totalprice": -100`

## API-BUG-04 – Text value for total price is saved as null

**Severity:** Medium · **Priority:** Medium

**Request:** `POST /booking` with `"totalprice": "abc"`
**Expected:** `400 Bad Request`
**Actual:** `200 OK`, the booking is saved with `"totalprice": null`

## API-BUG-05 – Check-out date before check-in date is accepted

**Severity:** High · **Priority:** High

**Request:** `POST /booking` with `"checkin": "2027-03-15", "checkout": "2027-03-10"`
**Expected:** `400 Bad Request`
**Actual:** `200 OK`, the booking is saved with impossible dates

## API-BUG-06 – Invalid date is saved as "0NaN-aN-aN"

**Severity:** Medium · **Priority:** Medium

**Request:** `POST /booking` with `"checkin": "2027-13-45"` (month 13, day 45)
**Expected:** `400 Bad Request`
**Actual:** `200 OK`, the booking is saved with `"checkin": "0NaN-aN-aN"`

## API-BUG-07 – Empty first and last name are accepted

**Severity:** Medium · **Priority:** Medium

**Request:** `POST /booking` with `"firstname": "", "lastname": ""`
**Expected:** `400 Bad Request`
**Actual:** `200 OK`, a booking without a guest name is saved

## API-BUG-08 – Wrong credentials return 200 instead of 401

**Severity:** Medium · **Priority:** Low

**Request:** `POST /auth` with `{ "username": "admin", "password": "wrong" }`
**Expected:** `401 Unauthorized`
**Actual:** `200 OK` with `{ "reason": "Bad credentials" }` – clients must read the body to know the login failed.

## API-BUG-09 – Deleted or non-existing booking returns 405 instead of 404

**Severity:** Low · **Priority:** Low

**Steps:** 1) create a booking, 2) `DELETE /booking/{id}` with a valid token, 3) send the same DELETE again.
Same for `PUT /booking/999999999` with a valid token.
**Expected:** `404 Not Found`
**Actual:** `405 Method Not Allowed`

## API-BUG-10 – Successful DELETE returns 201 Created

**Severity:** Low · **Priority:** Low

**Request:** `DELETE /booking/{id}` with a valid token
**Expected:** `200 OK` or `204 No Content`
**Actual:** `201 Created` (this is how the API is documented, but 201 means "a resource was created")

## API-BUG-11 – Successful POST /booking returns 200 instead of 201

**Severity:** Low · **Priority:** Low

**Request:** `POST /booking` with valid data
**Expected:** `201 Created`
**Actual:** `200 OK`
