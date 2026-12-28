# Golazo

An ASP.NET MVC 5 website for booking soccer fields in Kuwait. Visitors register and log in, create teams, add members
and book a stadium. The home page shows all bookings in a calendar. When a team pays, every member gets an email with
their share of the price.

## Run it

You need Windows with Visual Studio 2022 or newer, the "ASP.NET and web development" workload and SQL Server LocalDB
(it comes with that workload).

Open `Golazo.sln` in Visual Studio and press F5. The database is created the first time the site needs it.

To use another SQL Server, change `server` in the `Golazo` connection string in `Golazo/Web.config`.

## Email

Without any setup, emails are not sent. They are saved in `Golazo/App_Data/Mail` as `.eml` files.

To really send them, copy `Golazo/AppSecrets.config.example` to `AppSecrets.config` in the same folder and fill in your
mail account. Git ignores that file. Never put a password in `Web.config` or in the code.

## Test it

```
dotnet test Golazo.Tests
```

## Layout

- `Controllers/HomeController.cs`: calendar, about and contact pages
- `Controllers/SchedulerController.cs`: bookings
- `Controllers/TeamsController.cs`, `TeamMembersController.cs`: teams and who is in them
- `Controllers/AccountController.cs`, `ManageController.cs`: registration, login and account settings (ASP.NET Identity)
- `Services/BookingRules.cs`: price per member and calendar period
- `Services/TeamRules.cs`: who may change a team
- `Services/BookingMailer.cs`: sends the emails
- `Scripts/app/calendar.js`: the calendar on the home page
- `Content/main.js`, `Content/main.css`: FullCalendar 5.6.0
- `Content/Site.css`: our own styles, including all changes to Bootstrap
- `Migrations`: changes to the database, made with Entity Framework migrations

## Good to know

- Only the members of a team can change the team and its members. Whoever creates a team is its first member.
- A team without members can be changed by everyone who is logged in, so that someone can add the first member.
- Every user who is logged in can still change every booking.
- `Models/*.cs` classes with a `[Table]` attribute are the database. Changing them needs a new migration.
