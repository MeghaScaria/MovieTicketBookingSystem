# MovieTicketBookingSystem

MovieTicketBookingSystem is a console-based movie ticket booking application.

Overview
--------
This application provides a simple console UI for booking, viewing, updating,
and cancelling movie tickets. It uses an in-memory Doubly Circular Linked List
for runtime seat state and persists bookings to a local SQLite database via
Entity Framework Core.

Key components
--------------
- HomeView: Console UI presenting the user menu and gathering input.
- TicketBookingService: Application service that implements booking logic and
  maintains per-row DoublyCircularLinkedList<Seat> instances.
- DCLL (Doubly Circular Linked List): Provided by the DCLLImplementation NuGet
  package (namespace DSA). Seat objects are the domain model stored in the DCLLs.
- BookingRepository: Repository that maps between domain Seat objects and the
  EF Core persistence entity (BookingEntity) and persists data to SQLite.
- BookingDbContext / BookingEntity: EF Core DbContext and entity model used
  to store booking records in SQLite.

Architecture
------------

	HomeView
		↓
	TicketBookingService
		↓
	DCLL<Seat>
		↓
	BookingRepository
		↓
	BookingDbContext
		↓
	EF Core
		↓
	SQLite

DCLL responsibility
--------------------
Seat objects are the domain model stored in the Doubly Circular Linked Lists
and remain the runtime source of truth for booking state.

Persistence responsibility
--------------------------
- BookingEntity is the EF Core persistence entity and is separate from Seat.
- BookingRepository maps Seat ↔ BookingEntity and persists bookings using
  BookingDbContext.
- EF Core manages object-relational mapping and migrations.
- SQLite stores the durable booking data in a local file.

Database
--------
- SQLite is used as an embedded database (no server or Docker required).
- Runtime database file location:

	  AppContext.BaseDirectory/TicketBooking.db

  The database file is not committed to source control (ignored via .gitignore).

Migrations
----------
EF Core migrations are committed to the repository. The application calls
Database.Migrate() at startup to apply any pending migrations and ensure the
schema is present.

Fresh setup
-----------
1. git clone <repo>
2. dotnet restore
3. dotnet build
4. dotnet run

The database/schema is initialized automatically using EF Core migrations
when the application starts.

EF Core packages
---------------
- Microsoft.EntityFrameworkCore
- Microsoft.EntityFrameworkCore.Sqlite
- Microsoft.EntityFrameworkCore.Design

Persistence behavior
--------------------
- At startup the repository loads BookingEntity rows from SQLite and maps them
  to Seat objects.
- TicketBookingService reconstructs the DCLLs from the loaded Seat objects.
- Booking, cancellation, and update operations update the in-memory DCLLs.
- Save() persists the complete current snapshot of Seat objects to SQLite
  inside a transaction (snapshot replacement strategy).

Design decision
---------------
- The DCLL is the in-memory runtime representation and remains unchanged.
- EF Core + SQLite provide durable persistence; BookingRepository is the
  boundary between domain and storage.

Testing
-------
Persistence was manually verified: bookings persist across application restarts
and the Bookings table is managed via EF Core migrations.

