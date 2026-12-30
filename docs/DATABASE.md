# Database tables
All keys are `Id` (int) except Identity tables (string). Enums are stored as text.

| Table | Columns | Rules |
|---|---|---|
| AspNetUsers | Id PK, FullName, IsActive, UserName, Email, PhoneNumber, PasswordHash, lockout and security columns | Email unique (app rule) |
| AspNetRoles | Id PK, Name | Admin, Resident, Tenant, Guard |
| Flats | Id PK, Wing, Number, Floor, OwnerId FK | unique (Wing, Number) |
| Occupancies | Id PK, FlatId FK, UserId FK, IsTenant, StartDate, EndDate, CurrentKey | CurrentKey unique: one current occupant |
| Maintenances | Id PK, FlatId FK, Period, Amount, PaidAmount, Status, Method, PaidById FK, PaidAt | unique (FlatId, Period) |
| Complaints | Id PK, FlatId FK, UserId FK, Subject, Description, Priority, Status, CreatedAt | |
| Announcements | Id PK, Title, Body, Type, CreatedById FK, CreatedAt | |
| Visitors | Id PK, FlatId FK, Name, Mobile, Purpose, PhotoPath, Status, GuardId FK, DecidedById FK, CreatedAt, DecidedAt, EntryAt, ExitAt | |

Identity also creates AspNetUserRoles, UserClaims, UserLogins, UserTokens and RoleClaims.

Enums: PayStatus, PayMethod, ComplaintStatus, Priority, NoticeType, VisitorStatus. Roles are rows in AspNetRoles, not an enum.
