# WineReview Web

The responsive ASP.NET Core web app supports account registration and login, wine and event management, and wine reviews.

Run it from the repository root with:

```sh
dotnet run --project WineReview/WineReview.Web/WineReview.Web.csproj
```

The app prints its local URL when it starts. Register an account to manage the catalog, events, and reviews. The initial catalog includes a few sample wines and tasting places.

Application data is stored as JSON under the app's `App_Data` directory and is excluded from version control.
