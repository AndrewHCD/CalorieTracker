# Calorie Tracker

A calorie and nutrient tracking web app where you can also share your progress with family and friends in groups.

**Author:** Andrew Do (solo project)
**Course project:** PROG30000, Enterprise Software Systems

---

## What the app does

Anyone who wants to track what they eat can use it. You save the foods you eat, log them (including "I only ate half"), and see your daily totals against your goals. If you want support from other people, you can create or join a group and look at each other's dashboards.

### Features

- **Accounts:** register and log in (passwords are stored hashed, never as plain text)
- **Profile:** birthday (age is worked out from it), sex and height. It must be filled in before using the rest of the app.
- **Saved foods:** save a food once (only the name and calories are required), then reuse it
- **Food log with bite size:** log a saved food with a percentage eaten (1 to 100, slider or typed). Every nutrient is multiplied by that percentage.
- **Nutrient tracker:** calories, protein, carbs, fats, fiber, sugar and sodium
- **Dashboard:** daily totals, calories and protein progress bars, calories remaining, a date picker, and the past 7 days
- **Goals:** a deficit / bulk calculator that works out a daily calorie and protein target from a time period, with safety limits. **Maintenance** is the default until a goal is saved.
- **Groups:** create a group (the creator is the owner), join with an invite code, see what everyone ate, set a **primary group**, and view a member's dashboard (read only)
- **Dark theme** with a light/dark switch

---

## Architecture

```
MVC Client  →  HttpClient  →  Web API  →  Service Layer  →  EF Core  →  SQL Server (LocalDB)
(website)                    (controllers)  (business rules)
```

- **CalorieTracker** (MVC client): pages, forms and ViewModels. It has no database code and gets all its data from the API.
- **CalorieTracker.Api** (Web API): controllers only handle HTTP. All business rules live in the services. Services are the only layer that uses the `DbContext`. The API never returns entities, only DTOs.
- **CalorieTracker.Tests**: MSTest + Moq unit tests.

### Entities and relationships

| Entity | Main fields |
|---|---|
| **User** | name, password hash, daily calorie goal, birthday, sex, height |
| **Food** | name, calories, protein, carbs, fats, fiber, sugar, sodium |
| **FoodLog** | user, food, date and time, percentage eaten |
| **Goal** | user, type (deficit / bulk / maintenance), start and target weight, weeks, target calories and protein, start date, active flag |
| **Group** | name, invite code, owner |
| **GroupMember** | group, user, joined date, primary flag |

- A user has many foods, food logs and goals.
- A food has many food logs.
- A user owns many groups.
- Users and groups are many-to-many, through **GroupMember**.

---

## Business rules

**Accounts and profile**
- User names are unique
- The profile (birthday, sex, height) must be filled in before using the rest of the app
- A birthday must give an age between 13 and 100

**Foods and food log**
- A user can't save two foods with the same name
- A food that has been logged can't be deleted
- You can only log your own saved foods
- Percentage eaten is 1 to 100, and food can't be logged in the future
- Daily totals apply the percentage to every nutrient

**Goals**
- Deficit and bulk goals are for adults (18 and over)
- Lose at most 2 lbs per week, gain at most 1 lb per week
- The target weight can't be underweight (BMI at least 18.5)
- Daily calories can't go below 1500 (men) or 1200 (women)
- A user has one active goal at a time. Saving a new goal ends the old one and updates the daily calorie goal.

**Groups**
- Joining needs a valid invite code, and you can't join twice
- Only members can see a group, its members and what everyone ate
- Only the owner can remove other members or delete the group, and the owner can't leave
- A primary group is the one you picked, or the first group you joined

### Calculator formulas

1. Resting calories (BMR), Mifflin-St Jeor: `10 x kg + 6.25 x cm - 5 x age`, then `+5` for men or `-161` for women
2. Maintenance calories = BMR x activity number (1.2, 1.375, 1.55, 1.725 or 1.9)
3. Daily change = `(lbs per week x 3500) / 7`
4. Target calories = maintenance + daily change
5. Protein target = weight in lbs x 1.0 (bulk), 0.9 (deficit) or 0.8 (maintenance)

These are common rules of thumb, not medical advice.

---

## Getting started

### Requirements

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- SQL Server **LocalDB** (it comes with Visual Studio and the SQL Server Express LocalDB installer)
- The EF Core command line tool: `dotnet tool install --global dotnet-ef`
- JetBrains Rider or Visual Studio (or just the command line)

### 1. Create the database

The connection string is in `CalorieTracker.Api/appsettings.json` (`DefaultConnection`) and uses LocalDB:

```
Server=(LocalDB)\MSSQLLocalDB;Database=CalorieTrackerDB;Trusted_Connection=true;TrustServerCertificate=True;
```

Then, from the API folder, apply all migrations (this creates the database and every table):

```
cd CalorieTracker.Api
dotnet ef database update
```

### 2. Run the API and the website

The website needs the API running, so start the API first.

```
# terminal 1
cd CalorieTracker.Api
dotnet run --launch-profile https

# terminal 2
cd CalorieTracker
dotnet run --launch-profile https
```

(In Rider or Visual Studio you can instead run the `CalorieTracker.Api: https` and `CalorieTracker: https` configurations, or set both projects as startup projects.)

The API prints its address, for example `Now listening on: https://localhost:7294`. That address must match `ApiSettings:BaseUrl` in `CalorieTracker/appsettings.json` (default `https://localhost:7294/`, keep the trailing slash). If your port is different, change it there.

If the browser complains about the HTTPS certificate:

```
dotnet dev-certs https --trust
```

### 3. Try it

1. Open the website and **register**. You are sent to the profile page, where you fill in your birthday, sex and height.
2. **My foods:** add a food, then **Log food** and choose a percentage eaten
3. **Dashboard:** see your totals and progress bars
4. **Goals:** use the calculator, then save a goal
5. **Groups:** create a group, copy the invite code, and join from a second account (use a private window). Then click your name next to **Dashboard** to look at another member's dashboard.

Swagger (the API's own test page) is at `https://localhost:7294/swagger`.

---

## Tests

Unit tests use **MSTest** and **Moq**. Controller tests mock the services. Service tests use the EF Core in-memory database, so they need no real SQL Server.

```
dotnet test
```

| Test class | What it checks |
|---|---|
| `FoodsControllerTests` | status codes for missing, created, duplicate and logged foods |
| `UsersControllerTests` | login and register results (401 and 409) |
| `GroupsControllerTests` | 403 for non-members, 400 for a bad invite code |
| `GoalServiceTests` | the calculator numbers and the safety rules |
| `FoodLogServiceTests` | the percentage maths, "own food only" and "no future logging" rules |
| `GroupServiceTests` | invite codes, joining rules and owner-only actions |

---

## Project structure

```
CalorieTracker.sln
├── CalorieTracker/            MVC client (the website)
│   ├── Controllers/           call the API with HttpClient
│   ├── Filters/               [RequireLogin] (login and profile check)
│   ├── Models/                copies of the API's DTOs
│   ├── ViewModels/            shapes the data for each page
│   ├── Views/
│   └── wwwroot/
├── CalorieTracker.Api/        Web API
│   ├── Controllers/           HTTP only: call a service, return a status code
│   ├── DTOs/                  what goes in and out of the API
│   ├── Data/                  AppDbContext
│   ├── Models/                the database entities
│   ├── Services/              the business rules
│   └── Migrations/
└── CalorieTracker.Tests/      unit tests
```

---

## Known limitations

- The API trusts the user id sent by the website. A real app would use login tokens (for example JWT).
- Editing a saved food also changes the totals of old logs that used it, because logs point to the food instead of keeping a copy of its numbers.
- The app does not track weight over time.