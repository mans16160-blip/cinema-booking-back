# Film Update/Delete — backend changes

Your original CinemaBooking.Api only exposed Create + Read for films (no
PUT/DELETE). These 4 files add:

- `PUT  /api/films/{id}`  — update a film (Admin only)
- `DELETE /api/films/{id}` — soft-delete a film (Admin only; sets `IsActive =
  false`, so existing bookings/screenings tied to it aren't orphaned, and it
  just disappears from `GET /api/films`)

## How to apply

Copy these 4 files over the matching paths in your solution (same relative
paths as your CinemaBooking.Api/CinemaBooking.Application/
CinemaBooking.Infrastructure projects):

```
CinemaBooking.Application/DTOs/FilmDto.cs                (added UpdateFilmDto)
CinemaBooking.Application/Interfaces/IFilmService.cs     (added Update/Delete to interface)
CinemaBooking.Infrastructure/Services/FilmService.cs     (implemented Update/Delete)
CinemaBooking.Api/Controllers/FilmsController.cs         (added PUT/DELETE actions)
```

No migration is needed — `IsActive` already exists on the `Film` table and
`GetAllAsync` already filters on it, so deleted films simply stop showing up
in the catalogue.

Then `dotnet build` / restart the API. The updated frontend (in the other zip)
already calls these two new endpoints from the "Manage films" tab in Admin.
