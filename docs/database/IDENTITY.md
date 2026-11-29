# Database Documentation

Documentation of the identity schema.

- [Return to Home](README.md)

## Users Table (identity.user)

This table stores all platform users. Requesters and agents are differentiated by the Role column.

| Column       | Type        | Description                        |
| ------------ | ----------- | ---------------------------------- |
| Id           | UUID        | Primary Key                        |
| Role         | Smallint    | User role (FK to Roles)            |
| Position     | UUID        | Agent position (FK to Position)    |
| Display_Name | Varchar(50) | User display name                  |
| Username     | Varchar(50) | Username used to log in            |
| Password     | Char(60)    | Password hashed using BCrypt       |
| Pfp_Color    | Char(7)     | Color used for the profile picture |
| Created_At   | Date        | User creation date                 |
| Deleted_At   | Date        | User deletion date                 |
| Active       | Bool        | Whether the user account is active |

# Positions Table (identity.position)

| Column      | Type        | Description              |
| ----------- | ----------- | ------------------------ |
| Id          | UUID        | Primary Key              |
| Name        | Varchar(50) | Position name            |
| Description | Text        | ...                      |
| Hierarchy   | Smallint    | Position hierarchy level |

# Position Permissions Table (identity.position_permition)

| Column           | Type | Description          |
| ---------------- | ---- | -------------------- |
| Position_Id      | UUID | Primary Key (part 1) |
| Department_Id    | UUID | Primary Key (part 2) |
| Can_Work         | Bool | Default: true        |
| Can_Manage       | Bool | Default: false       |
| Can_View_Reports | Bool | Default: false       |
| Can_Spectate     | Bool | Default: true        |
| Can_Request      | Bool | Default: false       |

# Roles Table (identity.role)

| Column      | Type        | Description |
| ----------- | ----------- | ----------- |
| Id          | Smallint    | Primary Key |
| Name        | Varchar(50) | Unique      |
| Description | Text        | ...         |
