# CampusConnect API Contract Specification

**Version:** 1.0.0  
**Last Updated:** 2026-11-29  
**Source of Truth:** `backend/src/Api/` and `backend/src/SharedKernel/` (.NET 10 Web API)  
**Ref:** `workflow.md §0 AI Development Guidelines | Feature: API Layer Contract`

---

## 1. Global API Configuration & Runtime Facts

### Base URL & Routing
- In development, the backend runs on `http://localhost:5000` or `https://localhost:5001` (or Kestrel configured port).
- The frontend Axios client uses `baseURL: "/api"` (proxying or direct) or `process.env.NEXT_PUBLIC_API_BASE_URL`.
- Routes in ASP.NET Core controllers are defined without a global prefix in `Program.cs`, but each controller specifies routes starting with `api/` (e.g. `api/auth`, `api/community`, `api/communities`, `api/event`, `api/user`, `api/notifications`).

### Authentication & Token Flow
- **Authentication Scheme:** JWT Bearer via cookie `accessToken`.
- **Login Flow:**
  - `POST api/auth/login` receives `{ username, password }`.
  - On valid credentials, sets an HTTP-only, secure cookie named `accessToken` with `SameSite = SameSiteMode.Lax`.
  - Response body: empty (HTTP 200 OK). No JSON body returned!
  - `TokenValidationParameters`: Validates Issuer (`Jwt:Issuer`), Audience (`Jwt:Audience`), Lifetime, and Signing Key (`Jwt:SecretKey`). `ClockSkew = TimeSpan.Zero`.
  - `JwtBearerEvents.OnMessageReceived` retrieves the token from `context.Request.Cookies["accessToken"]`.
  - Claims in JWT: `sub` (Account Guid as string).
- **Logout Flow:**
  - `POST api/auth/logout`.
  - Deletes `accessToken` cookie: `Response.Cookies.Delete("accessToken", new CookieOptions { SameSite = SameSiteMode.Lax, HttpOnly = true, Secure = true })`.
  - Response body: empty (HTTP 200 OK).
- **Client Auth Header Note:** Although frontend previously attempted to attach `Authorization: Bearer <token>` from `localStorage`, the backend *exclusively* reads the JWT from `Cookies["accessToken"]`. Frontend requests must use `withCredentials: true`.

### CORS Policy
- Configured in `Program.cs`:
  - Allowed Origins: `http://localhost:3000`, `https://campus-connect-frontend-dqftc4ddd8ejbwd5.indiasouthcentral-01.azurewebsites.net`.
  - `AllowAnyHeader()`, `AllowAnyMethod()`, `AllowCredentials()`.

### JSON Serialization & Model Formatting
- ASP.NET Core defaults to **camelCase** for JSON property names (e.g. `communityName`, `eventDate`, `items`, `totalCount`).
- **Enums:**
  - `CommunityStatusType`, `CommunityType`, `Department`, `EventCategory`, `EventVisibility`, and `MemberType` all have `[JsonConverter(typeof(JsonStringEnumConverter))]`. They serialize as strings (e.g. `"Public"`, `"Academic"`, `"ClubOfficer"`).
  - `MemberType` values: `"None"`, `"ClubOfficer"`, `"Student"`, `"ClubMember"`, `"StudentAffairsStaff"`.
  - `NotificationType` has `[JsonConverter(typeof(JsonStringEnumConverter))]` and serializes as a string. Values: `"CommunityJoinRequested"`, `"CommunityMemberApproved"`, `"CommunityMemberJoined"`, `"CommunityMemberLimitReached"`, `"NewCommunityEvent"`, `"EventReservationReceived"`, `"EventReservationCancelled"`, `"EventCapacityReached"`, `"EventStartingSoon"`, `"PasswordChanged"`.
- **Dates:** `DateTimeOffset` serializes to ISO 8601 UTC strings with offset (e.g. `"2026-10-19T14:30:00+00:00"`).

---

## 2. Error Shapes & Exception Handling

### RFC 9110 / RFC 7807 ProblemDetails
All unhandled domain and server exceptions are caught by `GlobalExceptionHandler` (`IExceptionHandler`) in `backend/src/Api/ExceptionHandlers/GlobalExceptionHandler.cs`.
The JSON payload structure:
```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.x",
  "title": "Title String",
  "status": 400,
  "detail": "Descriptive message"
}
```

### Exception Mapping in `GlobalExceptionHandler`:
| Exception Type | HTTP Status | ProblemDetails Title | Detail Message |
|---|---|---|---|
| `AccountAlreadyExistsException` | 409 Conflict | `"Account Already Exists"` | `exception.Message` |
| `UsernameAlreadyTakenException` | 409 Conflict | `"Username Already Taken"` | `exception.Message` |
| `ConflictException` | 409 Conflict | `"Conflict"` | `exception.Message` |
| `InvalidCredentialsException` | 401 Unauthorized | `"Invalid Credentials"` | `exception.Message` |
| `UnauthorizedAccessException` | 401 Unauthorized | `"Unauthorized"` | `exception.Message` |
| `ForbiddenException` | 403 Forbidden | `"Forbidden"` | `exception.Message` |
| `AccountNotFoundException` | 404 NotFound | `"Account Not Found"` | `exception.Message` |
| `CommunityNotFoundException` | 404 NotFound | `"Community Not Found"` | `exception.Message` |
| `EventNotFoundException` | 404 NotFound | `"Event Not Found"` | `exception.Message` |
| `ReservationNotFoundException` | 404 NotFound | `"Reservation Not Found"` | `exception.Message` |
| `NotificationNotFoundException` | 404 NotFound | `"Notification Not Found"` | `exception.Message` |
| `NotificationPreferenceNotAllowedException` | 400 BadRequest | `"Invalid Notification Preference"` | `exception.Message` |
| Any unhandled Exception | 500 InternalServerError | `"Internal Server Error"` | `"An unexpected error occurred."` |

### FluentValidation Errors
When request validation fails in `FluentValidationActionFilter` (`backend/src/Api/Filters/FluentValidationActionFilter.cs`), it short-circuits with HTTP 400 Bad Request and `HttpValidationProblemDetails`:
```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "PropertyName": [
      "Validation error message 1",
      "Validation error message 2"
    ]
  }
}
```

---

## 3. Paging Specification

Paged endpoints use `PageRequest` query binding (`[FromQuery] PageRequest page`):
- **Query Parameter Names:** `page` (int, default 1), `pageSize` (int, default 20).
- **Backend Constraints:**
  - `Page`: $\ge 1$ (if $< 1$, clamped to 1).
  - `PageSize`: $1 \le pageSize \le 50$, default 20 (`MaxPageSize = 50`).
- **Response Envelope:** `PagedResult<T>`
```json
{
  "items": [ ... ],
  "totalCount": 42,
  "page": 1,
  "pageSize": 20,
  "totalPages": 3
}
```

---

## 4. Endpoints Inventory & Contract

### 4.1. Auth Module (`api/auth`)

#### `POST api/auth/register`
- **Controller:** `RegisterController`
- **Auth Required:** No
- **Request Body:** `AccountRegisterRequest` (JSON)
- **Validation Rules (`AccountRegisterRequestValidator`):**
  - `Username`: Not empty, min 3, max 50 chars (`"Username is required"`, `"Username must be at least 3 characters"`, `"Username must not exceed 50 characters"`).
  - `Email`: Not empty, valid email address mode AspNetCoreCompatible (`"Email is required"`, `"Invalid email address"`).
  - `FirstName`: Not empty, min 2, max 50 chars (`"First name is required"`, `"First name must be at least 2 characters"`, `"First name must not exceed 50 characters"`).
  - `LastName`: Not empty, min 2, max 50 chars (`"Last name is required"`, `"Last name must be at least 2 characters"`, `"Last name must not exceed 50 characters"`).
  - `Password`: Not empty, min 8 chars, regex `[a-z]` (lowercase), regex `[A-Z]` (uppercase), regex `[0-9]` (number), regex `[^a-zA-Z0-9]` (special character).
  - `PhoneNumber` (optional): Max 20 chars when not empty.
- **Success Response:** `200 OK`
  ```json
  {
    "message": "Registration successful"
  }
  ```
- **Error Responses:**
  - `400 Bad Request`: Validation failure.
  - `409 Conflict`: `AccountAlreadyExistsException` (email exists) or `UsernameAlreadyTakenException` (username exists).

#### `POST api/auth/login`
- **Controller:** `LoginController`
- **Auth Required:** No
- **Request Body:** `LoginRequest` (JSON)
- **Validation Rules (`LoginRequestValidator`):**
  - `Username`: Not empty, min 3 chars.
  - `Password`: Not empty, min 6 chars.
- **Success Response:** `200 OK`
  - Cookie: `Set-Cookie: accessToken=...; Path=/; Secure; HttpOnly; SameSite=Lax`
  - Body: empty.
- **Error Responses:**
  - `400 Bad Request`: Validation failure.
  - `401 Unauthorized`: `InvalidCredentialsException` ("Invalid credentials").

#### `POST api/auth/logout`
- **Controller:** `LogoutController`
- **Auth Required:** No (Clears cookie regardless)
- **Request Body:** None
- **Success Response:** `200 OK`
  - Deletes `accessToken` cookie. Body: empty.

#### `PATCH api/auth/change-password`
- **Controller:** `ChangePasswordController`
- **Auth Required:** Yes (`[Authorize]`, checks JWT `sub`)
- **Request Body:** `ChangePasswordRequest` (JSON)
- **Validation Rules (`ChangePasswordRequestValidator`):**
  - `OldPassword`: Not empty.
  - `NewPassword`: Not empty, min 8 chars, regex `[a-z]`, regex `[A-Z]`, regex `[0-9]`, regex `[^a-zA-Z0-9]`, not equal to `OldPassword`.
- **Success Response:** `200 OK`
  - Body: `"Password Changed Successfully"` (string literal).
- **Error Responses:**
  - `400 Bad Request`: Validation failure.
  - `401 Unauthorized`: Missing/invalid JWT or invalid old credentials.

---

### 4.2. User Module (`api/user`)

#### `GET api/user/me`
- **Controller:** `MeController`
- **Auth Required:** Yes (`[Authorize]`)
- **Query / Body:** None
- **Success Response:** `200 OK`
  ```json
  {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "userId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "username": "johndoe",
    "accountVerifiedAt": null,
    "user": {
      "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "email": "john@example.com",
      "firstName": "John",
      "lastName": "Doe",
      "phoneNumber": null,
      "profileImageUrl": null,
      "major": "Computer Science",
      "bio": "Campus event enthusiast.",
      "interests": ["Robotics", "AI"],
      "onboardingCompletedAt": "2026-11-29T12:00:00Z"
    }
  }
  ```
- **Error Responses:**
  - `401 Unauthorized`: Missing `sub` or unauthorized.
  - `404 Not Found`: `AccountNotFoundException`.

#### `PUT api/user/profile`
- **Controller:** `UpdateProfileController`
- **Auth Required:** Yes (`[Authorize]`, checks JWT `sub`)
- **Request Body:** `UpdateProfileRequest` (JSON)
  ```json
  {
    "firstName": "John",
    "lastName": "Doe",
    "major": "Computer Science",
    "bio": "Campus event enthusiast.",
    "interests": ["Robotics", "AI"],
    "completeOnboarding": true
  }
  ```
- **Validation Rules (`UpdateProfileRequestValidator`):**
  - `FirstName`: Not empty, min 2, max 50 chars.
  - `LastName`: Not empty, min 2, max 50 chars.
  - `Major`: Optional, max 100 chars.
  - `Bio`: Optional, max 1000 chars.
  - `Interests`: Optional, max 10 items; each item not empty and max 50 chars.
- **Behavior:**
  - Names, `Major`, and `Bio` are trimmed. Blank optional values are stored as `null`.
  - Interests are trimmed, empty values removed, and duplicates (case-insensitive) collapsed.
  - Omitting `interests` (`null`) leaves the existing interests unchanged; sending `[]` clears them.
  - `Interests` is persisted as PostgreSQL `jsonb` (`text[]`-shaped JSON array).
  - `completeOnboarding: true` sets `User.OnboardingCompletedAt` once if it is still null; normal profile edits should omit it.
- **Success Response:** `204 No Content`
- **Error Responses:**
  - `400 Bad Request`: Validation failure.
  - `401 Unauthorized`: Missing/invalid JWT.
  - `404 Not Found`: `AccountNotFoundException`.

---

### 4.3. Communities Module (`api/community` & `api/communities`)

#### `GET api/communities/all`
- **Controller:** `GetAllPublicCommunitiesController`
- **Auth Required:** Yes (`[Authorize]`)
- **Query Params:** `page` (int, opt), `pageSize` (int, opt)
- **Success Response:** `200 OK`
  ```json
  {
    "items": [
      {
        "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
        "communityName": "Robotics Club",
        "communityType": "Public",
        "createdBy": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
        "status": "Active"
      }
    ],
    "totalCount": 1,
    "page": 1,
    "pageSize": 20,
    "totalPages": 1
  }
  ```
- **Error Responses:**
  - `401 Unauthorized`

#### `GET api/community/mine`
- **Controller:** `GetMyCommunityController`
- **Auth Required:** Yes (`[Authorize]`)
- **Query Params:** `page` (int, opt), `pageSize` (int, opt)
- **Success Response:** `200 OK`
  - Shape: `PagedResult<Community>` (same as above).
- **Error Responses:**
  - `401 Unauthorized`
  - `404 Not Found`: Account not found.

#### `GET api/community/search/{communityName}`
- **Controller:** `SearchCommunityController`
- **Auth Required:** Yes (`[Authorize]`)
- **Route Params:** `communityName` (string, validated by `SearchCommunityRequestValidator`: not empty, max 100)
- **Query Params:** `page` (int, opt), `pageSize` (int, opt)
- **Success Response:** `200 OK`
  - Shape: `PagedResult<Community>`
- **Error Responses:**
  - `400 Bad Request`: Empty community name or $> 100$ characters.
  - `401 Unauthorized`

#### `GET api/community/{communityId:guid}`
- **Controller:** `GetCommunityById`
- **Auth Required:** Yes (`[Authorize]`)
- **Route Params:** `communityId` (Guid, validated by `GetCommunityRequestValidator`: not empty)
- **Query Params:** `page` (int, opt), `pageSize` (int, opt) - applies to inner `CommunityMembers`
- **Success Response:** `200 OK`
  ```json
  {
    "communityId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "communityName": "Tech Club",
    "communityType": "Public",
    "createdBy": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "communityMembers": {
      "items": [
        {
          "memberId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
          "communityId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
          "userId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
          "memberType": "ClubOfficer",
          "createdAt": "2026-10-19T10:00:00+00:00",
          "modifiedAt": null,
          "user": {
            "userId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
            "email": "user@example.com",
            "firstName": "Alice",
            "lastName": "Smith",
            "profileImageUrl": null
          }
        }
      ],
      "totalCount": 1,
      "page": 1,
      "pageSize": 20,
      "totalPages": 1
    }
  }
  ```
- **Error Responses:**
  - `400 Bad Request`: Invalid GUID.
  - `401 Unauthorized`
  - `404 Not Found`: `CommunityNotFoundException`.

#### `GET api/community/{communityId:guid}/events`
- **Controller:** `GetCommunityEventsController`
- **Auth Required:** Yes (`[Authorize]`)
- **Route Params:** `communityId` (Guid)
- **Query Params:** `page` (int, opt), `pageSize` (int, opt)
- **Visibility Rules:**
  - Private community: only active members (or the community creator) may list events; other users receive `403 Forbidden`.
  - Public community: non-members receive only `Public` events; members receive all events.
- **Success Response:** `200 OK`
  ```json
  {
    "items": [
      {
        "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
        "communityId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
        "title": "Hackathon 2026",
        "location": "Main Hall",
        "eventDate": "2026-11-01T09:00:00+00:00",
        "eventEndDate": "2026-11-01T18:00:00+00:00",
        "visibility": "Private",
        "category": "Academic"
      }
    ],
    "totalCount": 1,
    "page": 1,
    "pageSize": 20,
    "totalPages": 1
  }
  ```
- **Error Responses:**
  - `401 Unauthorized`
  - `403 Forbidden`: `ForbiddenException` (private community, not a member).
  - `404 Not Found`: `CommunityNotFoundException`.

#### `GET api/community/{communityId:guid}/posts`
- **Controller:** `GetCommunityPostsController`
- **Auth Required:** Yes (`[Authorize]`)
- **Route Params:** `communityId` (Guid)
- **Query Params:** `page` (int, opt), `pageSize` (int, opt)
- **Visibility Rules:** Only active members may list community announcements; non-members receive `403 Forbidden`. Posts are ordered newest first.
- **Success Response:** `200 OK`
  ```json
  {
    "items": [
      {
        "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
        "communityId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
        "author": {
          "userId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
          "firstName": "Alice",
          "lastName": "Smith",
          "profileImageUrl": null
        },
        "content": "Welcome to the new semester!",
        "createdAt": "2026-11-29T10:00:00+00:00"
      }
    ],
    "totalCount": 1,
    "page": 1,
    "pageSize": 20,
    "totalPages": 1
  }
  ```
- **Error Responses:**
  - `400 Bad Request`: Invalid GUID.
  - `401 Unauthorized`
  - `403 Forbidden`: `ForbiddenException` (not an active member).
  - `404 Not Found`: `CommunityNotFoundException` or `AccountNotFoundException`.

#### `POST api/community/{communityId:guid}/posts`
- **Controller:** `CreateCommunityPostController`
- **Auth Required:** Yes (`[Authorize]`)
- **Route Params:** `communityId` (Guid)
- **Request Body:** `CreateCommunityPostRequest` (JSON)
  ```json
  { "content": "Welcome to the new semester!" }
  ```
- **Validation Rules (`CreateCommunityPostRequestValidator`):**
  - `Content`: Not empty, max 2000 chars (`"Content is required"`, `"Content must not exceed 2000 characters"`).
- **Posting Rules:** Only active members with `MemberType.ClubOfficer` may post. Community creators are seeded as `ClubOfficer`. Content is trimmed before storage.
- **Success Response:** `204 No Content` (empty body).
- **Error Responses:**
  - `400 Bad Request`: Validation failure or invalid GUID.
  - `401 Unauthorized`
  - `403 Forbidden`: `ForbiddenException` (not a member, or not a club officer).
  - `404 Not Found`: `CommunityNotFoundException` or `AccountNotFoundException`.

#### `POST api/community/create`
- **Controller:** `CreateCommunityController`
- **Auth Required:** Yes (`[Authorize]`)
- **Request Body:** `CreateCommunityRequest` (JSON)
- **Validation Rules (`CreateCommunityRequestValidator`):**
  - `CommunityName`: Not empty, min 3, max 100 chars (`"Community name is required"`).
  - `CommunityType`: Is in enum (`CommunityType.Public` or `CommunityType.Private`).
- **Success Response:** `200 OK` (empty body).
- **Error Responses:**
  - `400 Bad Request`: Validation failure.
  - `401 Unauthorized`
  - `404 Not Found`: Account/user not found.

#### `POST api/community/{communityId:guid}/join`
- **Controller:** `JoinPublicCommunityController`
- **Auth Required:** Implicit via `User.FindFirst("sub")`
- **Route Params:** `communityId` (Guid, validated by `JoinPublicCommunityRequestValidator`: not empty)
- **Success Response:** `200 OK` (empty body).
- **Error Responses:**
  - `400 Bad Request`: Invalid GUID.
  - `401 Unauthorized`: Missing `sub`.
  - `404 Not Found`: `CommunityNotFoundException`.
  - `409 Conflict`: `ConflictException` (already a member of this community).

---

### 4.4. Events Module (`api/event`)

#### `GET api/event/all`
- **Controller:** `GetAllPublicEventController`
- **Auth Required:** Yes (`[Authorize]`)
- **Query Params:** `page` (int, opt), `pageSize` (int, opt), `category` (`EventCategory`, opt), `fromDate` (ISO 8601 `DateTimeOffset`, opt), `toDate` (ISO 8601 `DateTimeOffset`, opt)
- **Filtering:** `category` matches the event's category exactly. `fromDate` and `toDate` filter by event start date using inclusive bounds (`eventDate >= fromDate` and `eventDate <= toDate`). Both dates must be valid and `fromDate` must be earlier than or equal to `toDate`. Date-only UI values are sent as UTC day boundaries.
- **Success Response:** `200 OK`
  ```json
  {
    "items": [
      {
        "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
        "title": "Hackathon 2026",
        "location": "Main Hall",
        "eventDate": "2026-11-01T09:00:00+00:00",
        "eventEndDate": "2026-11-01T18:00:00+00:00",
        "visibility": "Public",
        "category": "Academic"
      }
    ],
    "totalCount": 1,
    "page": 1,
    "pageSize": 20,
    "totalPages": 1
  }
  ```
- **Error Responses:**
  - `400 Bad Request`: invalid pagination, category, or date range
  - `401 Unauthorized`

#### `GET api/event/{eventId:guid}`
- **Controller:** `GetEventController`
- **Auth Required:** Yes (`[Authorize]`)
- **Route Params:** `eventId` (Guid, validated by `GetEventRequestValidator`: not empty)
- **Visibility Rules:** Public events are visible to any authenticated user. Private events are visible only to active members of the hosting community (or the event creator); other users receive `404 Not Found`.
- **Success Response:** `200 OK`
  ```json
  {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "title": "Hackathon 2026",
    "description": "Full day coding event",
    "location": "Main Hall",
    "communityId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "createdBy": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "eventDate": "2026-11-01T09:00:00+00:00",
    "eventEndDate": "2026-11-01T18:00:00+00:00",
    "visibility": "Public",
    "category": "Academic",
    "organizer": {
      "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "email": "organizer@example.com",
      "firstName": "Organizer",
      "lastName": "User",
      "phoneNumber": null,
      "profileImageUrl": null
    },
    "organizerCommunity": {
      "communityId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "communityName": "Tech Club",
      "communityType": "Public"
    }
  }
  ```
- **Error Responses:**
  - `400 Bad Request`: Invalid GUID.
  - `401 Unauthorized`
  - `404 Not Found`: `EventNotFoundException`.

#### `POST api/event/create`
- **Controller:** `EventController`
- **Auth Required:** Yes (`[Authorize]`)
- **Request Body:** `EventRequest` (JSON)
- **Validation Rules (`EventRequestValidator`):**
  - `Title`: Not empty, min 3, max 200 chars.
  - `Description`: Not empty, min 10 chars.
  - `Location`: Not empty, min 2 chars.
  - `CommunityId`: Not empty Guid.
  - `EventDate`: Not empty DateTimeOffset.
  - `EventEndDate`: Not empty DateTimeOffset, greater than `EventDate`.
  - `Visibility`: IsInEnum (`Public` or `Private`).
  - `Category`: IsInEnum (`None`, `Academic`, `Social`, `Sports`, `Cultural`, `Career`, `Volunteering`, `Other`).
- **Success Response:** `200 OK` (empty body).
- **Error Responses:**
  - `400 Bad Request`: Validation failure.
  - `401 Unauthorized`: Missing `sub`.
  - `403 Forbidden`: `ForbiddenException` (user is not an officer/eligible to create events in this community).
  - `404 Not Found`: Community not found.

#### `POST api/event/join`
- **Controller:** `JoinEventController`
- **Auth Required:** Yes (`[Authorize]`)
- **Query Params:** `communityId` (Guid), `eventId` (Guid) (bound via `[FromQuery] JoinEventRequest`)
- **Validation Rules (`JoinEventRequestValidator`):**
  - `CommunityId`: Not empty.
  - `EventId`: Not empty.
- **Success Response:** `200 OK` (empty body).
- **Error Responses:**
  - `400 Bad Request`: Missing/empty GUIDs.
  - `401 Unauthorized`: Missing `sub`.
  - `403 Forbidden`: Not eligible or forbidden.
  - `404 Not Found`: `EventNotFoundException` or `CommunityNotFoundException`.
  - `409 Conflict`: `ConflictException` (already reserved / duplicate reservation).

#### `GET api/event/reservation/{eventId:guid}`
- **Controller:** `GetEventReservationDetailsController`
- **Auth Required:** Yes (`[Authorize]`)
- **Route Params:** `eventId` (Guid, validated by `GetEventReservationDetailsRequestValidator`: not empty)
- **Query Params:** `page` (int, opt), `pageSize` (int, opt)
- **Success Response:** `200 OK`
  ```json
  {
    "items": [
      {
        "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
        "userId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
        "reservedAt": "2026-10-19T12:00:00+00:00",
        "firstName": "John",
        "lastName": "Doe",
        "email": "john@example.com",
        "profileImageUrl": null
      }
    ],
    "totalCount": 1,
    "page": 1,
    "pageSize": 20,
    "totalPages": 1
  }
  ```
- **Error Responses:**
  - `400 Bad Request`: Invalid GUID.
  - `401 Unauthorized`
  - `403 Forbidden`: `ForbiddenException` (current user is NOT the creator of this event).
  - `404 Not Found`: Event or user not found.

#### `GET api/event/reservations/mine`
- **Controller:** `GetMyEventReservationsController`
- **Auth Required:** Yes (`[Authorize]`)
- **Query Params:** `page` (int, opt), `pageSize` (int, opt)
- **Success Response:** `200 OK`
  ```json
  {
    "items": [
      {
        "reservationId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
        "eventId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
        "reservedAt": "2026-10-19T12:00:00+00:00",
        "title": "Hackathon 2026",
        "description": "Full day coding event",
        "location": "Main Hall",
        "eventDate": "2026-11-01T09:00:00+00:00",
        "eventEndDate": "2026-11-01T18:00:00+00:00",
        "visibility": "Public",
        "category": "Academic",
        "communityId": "3fa85f64-5717-4562-b3fc-2c963f66afa6"
      }
    ],
    "totalCount": 1,
    "page": 1,
    "pageSize": 20,
    "totalPages": 1
  }
  ```
- **Error Responses:**
  - `401 Unauthorized`
  - `404 Not Found`: Account/user not found.

#### `DELETE api/event/reservation/{eventId:guid}`
- **Controller:** `CancelEventReservationController`
- **Auth Required:** Yes (`[Authorize]`)
- **Route Params:** `eventId` (Guid, validated by `CancelEventReservationRequestValidator`: not empty)
- **Success Response:** `204 No Content`
- **Error Responses:**
  - `400 Bad Request`: Invalid GUID.
  - `401 Unauthorized`
  - `404 Not Found`: `ReservationNotFoundException` or `AccountNotFoundException`.

---

### 4.5. Notifications Module (`api/notifications`)

Notifications are **pull-based**: they are stored server-side and read by the client. There is no push/websocket channel. All endpoints require a valid JWT (`[Authorize]`; `sub` claim = account Guid) and operate only on the authenticated user's own notifications.

#### `GET api/notifications`
- **Controller:** `GetNotificationsController`
- **Auth Required:** Yes
- **Query Params:** `unreadOnly` (bool, default `false`), `page` (int, default 1), `pageSize` (int, default 20, max 50)
- **Validation Rules (`GetNotificationsRequestValidator`):**
  - `Page`: $\ge 1$.
  - `PageSize`: $1 \le pageSize \le 50$.
- **Behavior:** Lazily generates any due event reminders for the user and prunes notifications older than the retention period before returning the page.
- **Success Response:** `200 OK` — `PagedResult<NotificationResponse>`
  ```json
  {
    "items": [
      {
        "id": "019b6d72-8f34-430c-9e2a-f6bc8b233c0f",
        "type": "CommunityMemberJoined",
        "actorUserId": "22222222-2222-2222-2222-222222222222",
        "communityId": "33333333-3333-3333-3333-333333333333",
        "eventId": null,
        "title": "New community member",
        "message": "A new member joined Campus Club.",
        "isRead": false,
        "readAt": null,
        "createdAt": "2026-11-29T10:00:00+00:00"
      }
    ],
    "totalCount": 1,
    "page": 1,
    "pageSize": 20,
    "totalPages": 1
  }
  ```
- **Error Responses:** `400 Bad Request` (validation), `401 Unauthorized`, `404 Not Found` (`AccountNotFoundException`).

#### `GET api/notifications/unread-count`
- **Controller:** `GetUnreadNotificationCountController`
- **Auth Required:** Yes
- **Success Response:** `200 OK`
  ```json
  { "count": 3 }
  ```
- **Behavior:** Generates due event reminders before counting so the badge stays accurate.
- **Error Responses:** `401 Unauthorized`, `404 Not Found` (`AccountNotFoundException`).

#### `POST api/notifications/{id:guid}/read`
- **Controller:** `MarkNotificationReadController`
- **Auth Required:** Yes
- **Route Params:** `id` (Guid, validated by `NotificationIdRequestValidator`: not empty)
- **Success Response:** `204 No Content`
- **Error Responses:** `400 Bad Request`, `401 Unauthorized`, `404 Not Found` (`NotificationNotFoundException`).

#### `POST api/notifications/read-all`
- **Controller:** `MarkAllNotificationsReadController`
- **Auth Required:** Yes
- **Success Response:** `204 No Content`
- **Error Responses:** `401 Unauthorized`.

#### `DELETE api/notifications/{id:guid}`
- **Controller:** `DeleteNotificationController`
- **Auth Required:** Yes
- **Route Params:** `id` (Guid, validated by `NotificationIdRequestValidator`: not empty)
- **Success Response:** `204 No Content`
- **Error Responses:** `400 Bad Request`, `401 Unauthorized`, `404 Not Found` (`NotificationNotFoundException`).

#### `GET api/notifications/preferences`
- **Controller:** `GetNotificationPreferencesController`
- **Auth Required:** Yes
- **Behavior:** Returns one entry per `NotificationType`, merging stored overrides with defaults.
- **Success Response:** `200 OK`
  ```json
  [
    {
      "type": "CommunityMemberJoined",
      "isEnabled": true,
      "isDefault": true,
      "canDisable": true
    },
    {
      "type": "PasswordChanged",
      "isEnabled": true,
      "isDefault": true,
      "canDisable": false
    }
  ]
  ```
- **Error Responses:** `401 Unauthorized`, `404 Not Found` (`AccountNotFoundException`).

#### `PUT api/notifications/preferences`
- **Controller:** `UpdateNotificationPreferencesController`
- **Auth Required:** Yes
- **Request Body:** `UpdateNotificationPreferencesRequest` (JSON)
  ```json
  {
    "preferences": [
      { "type": "CommunityMemberJoined", "isEnabled": false }
    ]
  }
  ```
- **Validation Rules (`UpdateNotificationPreferencesRequestValidator`):**
  - `Preferences`: Not null, not empty (`"Preferences are required"`, `"At least one preference is required"`).
  - Duplicate `type` values are rejected (`"Duplicate notification types are not allowed"`).
  - `type`: must be a valid `NotificationType` (`"Invalid notification type"`).
  - `isEnabled = false` is rejected for non-disableable types such as `PasswordChanged` (`"This notification type cannot be disabled"`).
- **Success Response:** `204 No Content`
- **Error Responses:**
  - `400 Bad Request`: Validation failure or `NotificationPreferenceNotAllowedException`.
  - `401 Unauthorized`
  - `404 Not Found`: `AccountNotFoundException`.

---

## 5. How to Add an Endpoint (Sync Guide)
To maintain complete parity and prevent silent drift when creating new features:
1. **Backend Implementation:** Define domain model, database migration, facade/use-case, repository, request DTO, FluentValidation validator, controller endpoint, and register services in `Program.cs`.
2. **Contract Update:** Document the new route, method, params, validation rules, response shape, and error codes in this file (`docs/ApiContract.md`).
3. **Frontend Types:** Create or update TypeScript response types in `frontend/src/types/` matching property names and nullability.
4. **Validation Parity:** Create or update client Zod schemas matching server FluentValidation rules.
5. **Service & Query Keys:** Add the API call to `frontend/src/services/` and query key factory in `frontend/src/services/queryKeys.ts`.
6. **UI Integration:** Build or update UI components using `useQuery` / `usePaginatedQuery` / `useMutation`, handling loading, error, and empty states.
7. **Testing:** Add unit & MSW integration tests for the new endpoint and components.

---

## 6. Keeping in Sync (OpenAPI Workflow)
The backend exposes its OpenAPI 3.1 schema at `/openapi/v1.json` when running in development mode.
To keep the frontend contract in perfect sync whenever the backend changes:
1. **Change backend:** Update domain, entities, controllers, or DTOs.
2. **Run backend:** Start the local backend (`dotnet run --project backend/src/Api/Api.csproj`).
3. **Generate types:** Run the generator in `frontend/`:
   ```bash
   npm run gen:api
   ```
   *(Defaults to `http://localhost:5252/openapi/v1.json` or custom `OPENAPI_URL`)*.
4. **Fix TypeScript errors:** Address any compile errors caused by renamed/modified backend types.
5. **Quality gates:** Run and ensure all three gates pass:
   ```bash
   npm run typecheck && npm run lint && npm run build
   ```
6. **Commit the generated file:** Always commit `frontend/src/types/api.generated.ts` with your changes so CI/production builds don't depend on a running development backend.


