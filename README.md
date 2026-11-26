# Session 2 - Configuration, Seeding, Logging, Pagination, GenericResult, Search, Filter, AutoMapper

Builds on Session 1 and adds:
- Fluent API configuration classes (`IEntityTypeConfiguration`) in `Infrastructure/Configurations`: max lengths, unique ISBN, date columns, delete behavior
- Seeding from JSON (`Seeding`) + auto migration on startup
- `ILogger` in the controllers
- `PaginatedList<T>`, `Result` and `GenericResult<T>`
- Search and filtration on every GetAll (see the query params in swagger)
- AutoMapper profiles in `Helper`

## Run
Just run the project, the migrations and the seeding run by themselves (`LibrarySystem_Session2`).
