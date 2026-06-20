# Real-Time Art Auction System

A real-time online art auction application developed with ASP.NET Core, Blazor Server, SignalR, Entity Framework Core, and SQLite.

## Features

- Real-time bidding using SignalR
- Live auction timer
- Automatic auction extension during the last 30 seconds
- Bid history tracking
- SQLite database integration
- Concurrency control using SemaphoreSlim
- Auction completion handling
- Multi-user support

## Technologies Used

- ASP.NET Core
- Blazor Server
- SignalR
- Entity Framework Core
- SQLite
- C#

## Project Structure

- Components – Blazor pages and UI
- Hubs – SignalR communication
- Models – Data models
- Data – Database context
- Services – Auction timer and background services
- Migrations – Entity Framework migrations

## Running the Project

1. Open `MyApp.csproj` in Visual Studio.
2. Restore NuGet packages if required.
3. Build the solution.
4. Run the application.

## Auction Workflow

1. Users join the auction page.
2. Bids are submitted in real time.
3. All connected users instantly receive updates.
4. If a bid is placed within the final 30 seconds, the auction is extended by 30 seconds.
5. When the timer reaches zero, bidding is disabled and the auction is finished.

## Author

Zübeyde Kesgin

