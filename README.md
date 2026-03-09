# 🎬 CinemaOS — Cinema Booking Management System

A full-featured **ASP.NET Web Forms** application for managing cinema operations including customers, movies, theatres, halls, showtimes, ticket bookings, and occupancy analytics. Built with **Oracle Database** and a modern glassmorphism dark-themed UI.

---

## Table of Contents

- [Features](#features)
- [Screenshots](#screenshots)
- [Tech Stack](#tech-stack)
- [Prerequisites](#prerequisites)
- [Database Setup](#database-setup)
- [Application Setup](#application-setup)
- [Project Structure](#project-structure)
- [Modules](#modules)
  - [Management Modules](#management-modules)
  - [Analytics Modules](#analytics-modules)
- [Database Schema](#database-schema)
- [Author](#author)

---

## Features

- **Dashboard** — Central hub with quick-access cards to all management and analytics modules
- **Customer Management** — Full CRUD operations for customer records
- **Movie Management** — Add, edit, and delete movies with genre, rating, and release date
- **Theatre & Hall Management** — Manage theatre locations and their screening halls (Standard, IMAX, VIP)
- **Showtime Scheduling** — Schedule movie showtimes across halls with type and language support
- **Ticket & Booking Management** — Handle bookings and individual ticket lifecycle (Active, Used, Cancelled)
- **User Ticket History** — View a customer's ticket purchases from the last 6 months
- **Theatre Schedule** — Browse all movies and showtimes for a selected theatre
- **Occupancy Report** — Identify the top 3 theatres with the highest seat occupancy per movie

---

## Tech Stack

| Layer        | Technology                                      |
| ------------ | ----------------------------------------------- |
| Framework    | ASP.NET Web Forms (.NET Framework 4.7.2)        |
| Language     | C#                                              |
| Database     | Oracle Database (via Oracle.ManagedDataAccess)   |
| Data Access  | ADO.NET (OracleConnection, OracleCommand)        |
| UI           | HTML/CSS with glassmorphism dark theme           |
| Font         | Google Fonts — Inter                             |
| Server       | IIS Express (development)                        |

---

## Prerequisites

- **Visual Studio 2019/2022** with ASP.NET and web development workload
- **Oracle Database** (local or remote) with a pluggable database (e.g., `ORCLPDB`)
- **.NET Framework 4.7.2** SDK
- **Oracle.ManagedDataAccess** NuGet package (included in `packages/`)

---

## Database Setup

1. **Connect** to your Oracle database using SQL\*Plus, SQL Developer, or any Oracle client.

2. **Create tables** by running the table creation script:

   ```sql
   @SQL/CreateTables.sql
   ```

3. **Create sequences** for auto-incrementing primary keys:

   ```sql
   @SQL/CreateSequences.sql
   ```

4. **Update the connection string** in `Web.config` if your Oracle setup differs from the defaults:

   ```xml
   <add name="OracleConn"
        connectionString="Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=ORCLPDB)));User Id=booking;Password=1234;"
        providerName="Oracle.ManagedDataAccess.Client" />
   ```

   Adjust `HOST`, `PORT`, `SERVICE_NAME`, `User Id`, and `Password` as needed.

---

## Application Setup

1. **Clone the repository:**

   ```bash
   git clone <repository-url>
   ```

2. **Open** `Application-Himal.sln` in Visual Studio.

3. **Restore NuGet packages** (right-click the solution → Restore NuGet Packages).

4. **Build** the solution (`Ctrl + Shift + B`).

5. **Run** with IIS Express (`F5` or `Ctrl + F5`).

---

## Project Structure

```
Application-Himal/
├── Content/
│   └── Site.css                  # Glassmorphism dark-themed stylesheet
├── Forms/
│   ├── CustomerForm.aspx/.cs     # Customer management (CRUD)
│   ├── MovieForm.aspx/.cs        # Movie management (CRUD)
│   ├── TheatreHallForm.aspx/.cs  # Theatre & Hall management (CRUD)
│   ├── ShowtimeForm.aspx/.cs     # Showtime scheduling (CRUD)
│   ├── TicketForm.aspx/.cs       # Booking & Ticket management (CRUD)
│   ├── OccupancyForm.aspx/.cs    # Occupancy analytics report
│   ├── TheatreMovieForm.aspx/.cs # Theatre schedule browser
│   └── UserTicketForm.aspx/.cs   # Customer ticket history
├── SQL/
│   ├── CreateTables.sql          # Database table definitions
│   └── CreateSequences.sql       # Auto-increment sequences
├── Default.aspx                  # Dashboard home page
├── Site.Master                   # Master page (sidebar + layout)
├── Web.config                    # App configuration & connection string
├── packages.config               # NuGet package references
└── Application-Himal.sln        # Visual Studio solution file
```

---

## Modules

### Management Modules

#### Customers
Manage customer records with name, phone, email, and join date. Supports full Create, Read, Update, and Delete operations with a paginated GridView.

#### Movies
Maintain the movie catalog with title, genre, release date, and rating. Full CRUD with paginated display.

#### Theatres & Halls
A dual-panel form for managing:
- **Theatres** — Name, location, email, and total number of halls
- **Halls** — Name, capacity, hall number, hall type (Standard / IMAX / VIP), linked to a theatre via dropdown

#### Showtimes
Schedule movie showtimes by selecting a movie and hall from dropdowns. Configure show time, date, show type (Morning / Matinee / Evening / Night), and language.

#### Tickets & Bookings
A dual-panel form for managing:
- **Bookings** — Link a customer to a showtime with booking status (Confirmed / Pending / Cancelled) and payment status (Paid / Pending / Refunded)
- **Tickets** — Individual tickets tied to bookings with ticket number, status (Active / Used / Cancelled), seat assignment, and pricing tier

### Analytics Modules

#### User Ticket History
Select a customer to view all tickets they have purchased in the **last 6 months**. Displays movie title, showtime, theatre, hall, seat, price, and payment status.

#### Theatre Schedule
Select a theatre to browse its complete schedule — all movies, showtimes, hall assignments, show types, and languages in a paginated grid.

#### Occupancy Report
Select a movie to see the **top 3 theatres** with the highest seat occupancy. Calculates occupancy as:

$$
\text{Occupancy \%} = \frac{\text{Paid Tickets}}{\text{Hall Capacity}} \times 100
$$

Results are displayed with visual occupancy bars ranked Gold, Silver, and Bronze.

---

## Database Schema

The application uses **10 Oracle tables** with the following relationships:

```
CUSTOMER_3 ──┐
              ├──> BOOKING_3 ──> TICKET_3 ──> CANCEL_3
SHOW_3 ──────┘        │
  │                    │
  ├── MOVIE_3          │
  └── HALL_3           │
        │              │
        ├── SEAT_3 ────┘ (via TICKET_3)
        └── THEATRE_3

PRICING_3 ──> TICKET_3
```

### Tables

| Table        | Description                          | Primary Key  |
| ------------ | ------------------------------------ | ------------ |
| CUSTOMER_3   | Customer records                     | CUST_ID      |
| MOVIE_3      | Movie catalog                        | MOVIE_ID     |
| THEATRE_3    | Theatre locations                    | THEATRE_ID   |
| HALL_3       | Screening halls within theatres      | HALL_ID      |
| SEAT_3       | Individual seats within halls        | SEAT_ID      |
| SHOW_3       | Movie showtimes                      | SHOW_ID      |
| BOOKING_3    | Customer bookings                    | BOOKING_ID   |
| TICKET_3     | Individual tickets per booking       | TICKET_ID    |
| PRICING_3    | Pricing tiers (base, holiday, etc.)  | PRICE_ID     |
| CANCEL_3     | Ticket cancellation records          | CANCEL_ID    |

### Sequences

All primary keys are auto-generated using Oracle sequences (`CUSTOMER_SEQ`, `MOVIE_SEQ`, `THEATRE_SEQ`, `HALL_SEQ`, `SEAT_SEQ`, `SHOW_SEQ`, `BOOKING_SEQ`, `TICKET_SEQ`, `PRICING_SEQ`, `CANCEL_SEQ`), starting at 100 and incrementing by 1.

---

## Author

**Himal** — Final Year Data Application Project
