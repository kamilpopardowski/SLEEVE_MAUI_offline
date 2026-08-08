# SLEEVE Pocket

A tiny offline-first mobile music tracker built with **.NET MAUI Blazor Hybrid**.

SLEEVE Pocket is a stripped-down practice version of a larger SLEEVE concept. Its purpose is to refresh MAUI and Blazor Hybrid development while implementing something more realistic than a standard CRUD demo.

The app focuses on one simple loop:

```text
Browse collection
      ↓
Choose an album
      ↓
Start listening
      ↓
Store the session locally
      ↓
Sync when connectivity is available
      ↓
View listening history and stats
```

The application is designed to remain fully useful without an internet connection.

---

## Goals

This project is primarily a learning and refresher project covering:

* .NET MAUI
* Blazor Hybrid
* Razor components
* Dependency injection
* SQLite on-device storage
* Offline-first application design
* Outbox pattern
* Synchronization
* Retry handling
* Idempotent API operations
* Connectivity detection
* Local file storage
* Album artwork caching
* ASP.NET Core APIs
* Basic conflict handling

The goal is not to reproduce the full SLEEVE application.

The goal is to build a small application with enough real architecture to expose the interesting parts of mobile development.

---

# Core Features

## Collection

The user can browse a small personal music collection.

Each album contains basic metadata:

```text
Artist
Title
Year
Format
Artwork
```

Example:

```text
Megadeth
Rust in Peace
1990 · Vinyl

[ SPIN THIS ]
```

Initial collection data can be seeded locally.

External catalog integrations such as Discogs are intentionally excluded from the first version.

---

## Now Spinning

Selecting an album starts a listening session.

Example:

```text
NOW SPINNING

MEGADETH
Rust in Peace

Started 10:47 PM

[ FINISHED ]
```

Listening activity is immediately written to the local SQLite database.

The API is never required for the basic listening workflow.

---

## Listening History

The history screen shows previously completed listening sessions.

Example:

```text
TODAY

Rust in Peace
Megadeth
10:47 PM

Dirt
Alice in Chains
8:12 PM


YESTERDAY

Superunknown
Soundgarden
11:03 PM
```

History is read directly from SQLite.

---

## Statistics

Basic listening statistics are calculated locally.

Example:

```text
THIS MONTH

17 album plays
11 different albums
8 artists

MOST PLAYED

1. Dirt             4
2. Rust in Peace    3
3. Ænima             2

FORMATS

Vinyl       11
CD           5
Cassette     1
```

No server request is required to generate these statistics.

---

# Offline-First Architecture

SLEEVE Pocket treats the local database as the application's primary data source.

The UI does not depend on the API being available.

```text
┌─────────────────────┐
│    Razor UI         │
└──────────┬──────────┘
           │
           ▼
┌─────────────────────┐
│ Application Services│
└──────────┬──────────┘
           │
           ▼
┌─────────────────────┐
│       SQLite        │
└──────────┬──────────┘
           │
           ▼
┌─────────────────────┐
│       Outbox        │
└──────────┬──────────┘
           │
           ▼
┌─────────────────────┐
│    Sync Service     │
└──────────┬──────────┘
           │
           ▼
┌─────────────────────┐
│  ASP.NET Core API   │
└─────────────────────┘
```

The fundamental rule is:

```text
UI → SQLite
```

not:

```text
UI → API → SQLite fallback
```

The network is treated as optional.

---

# Local Database

The mobile application uses SQLite.

Initial entities:

```text
Album
ListeningSession
OutboxMessage
SyncState
```

## Album

```csharp
public sealed class Album
{
    public Guid Id { get; set; }

    public string Artist { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public int Year { get; set; }

    public string Format { get; set; } = string.Empty;

    public string? ArtworkPath { get; set; }
}
```

## ListeningSession

```csharp
public sealed class ListeningSession
{
    public Guid Id { get; set; }

    public Guid AlbumId { get; set; }

    public DateTime StartedAtUtc { get; set; }

    public DateTime? CompletedAtUtc { get; set; }

    public long ServerVersion { get; set; }
}
```

## OutboxMessage

```csharp
public sealed class OutboxMessage
{
    public Guid Id { get; set; }

    public string Type { get; set; } = string.Empty;

    public Guid EntityId { get; set; }

    public string PayloadJson { get; set; } = string.Empty;

    public DateTime CreatedUtc { get; set; }

    public int AttemptCount { get; set; }

    public DateTime? NextAttemptUtc { get; set; }

    public string? LastError { get; set; }
}
```

---

# Outbox Pattern

Changes that need to reach the server are recorded locally alongside the actual data mutation.

For example, finishing a listening session performs both operations in a single SQLite transaction:

```text
UPDATE ListeningSession
        +
INSERT OutboxMessage
```

Conceptually:

```csharp
await database.RunInTransactionAsync(connection =>
{
    connection.Update(session);

    connection.Insert(new OutboxMessage
    {
        Id = Guid.NewGuid(),
        Type = "ListeningSessionCompleted",
        EntityId = session.Id,
        PayloadJson = JsonSerializer.Serialize(session),
        CreatedUtc = DateTime.UtcNow
    });
});
```

This guarantees that the application cannot successfully update local state while accidentally forgetting that the change still needs to be synchronized.

---

# Synchronization

Synchronization is handled separately from the UI.

```text
Pending outbox messages
        ↓
Connectivity available?
        ↓
Send operations to API
        ↓
Server accepts operation
        ↓
Mark outbox message completed
        ↓
Pull server changes
```

A simplified synchronization service might look like:

```csharp
public async Task SyncAsync()
{
    if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        return;

    var pending = await outbox.GetPendingAsync();

    foreach (var message in pending)
    {
        try
        {
            await api.SendAsync(message);

            await outbox.MarkCompletedAsync(message.Id);
        }
        catch (Exception ex)
        {
            await outbox.MarkFailedAsync(message.Id, ex.Message);
        }
    }

    await PullChangesAsync();
}
```

Connectivity detection only determines whether synchronization should be attempted.

It does not guarantee that the API is actually reachable.

HTTP failures are handled normally.

---

# Idempotency

Outbox operations must be safe to retry.

Consider:

```text
Phone sends request
        ↓
Server commits change
        ↓
Network connection dies
        ↓
Phone never receives HTTP 200
```

The phone will eventually retry the same operation.

Each outbox message therefore receives a globally unique ID.

That ID is sent to the server as an idempotency key.

Example:

```http
Idempotency-Key: 8996a993-925e-4fc5-a296-8d997d91c9cb
```

The server records completed operation IDs.

Sending the same operation twice therefore does not create duplicate listening sessions or duplicate mutations.

---

# Conflict Handling

SLEEVE Pocket can use simple optimistic concurrency.

Example:

```text
Phone edited version 7

Server currently has version 8

          ↓

HTTP 409 Conflict
```

The first implementation does not need automatic conflict resolution.

A simple UI is enough:

```text
This item changed on another device.

[ USE MINE ]

[ USE SERVER ]
```

---

# Sync Diagnostics

A small diagnostics page makes the synchronization behavior visible during development.

Example:

```text
SYNC

Network
Online

Last successful sync
10:43 PM

Pending operations
3

• Completed Rust in Peace
• Completed Dirt
• Added Superunknown

[ SYNC NOW ]
```

This page should also expose:

* failed operations
* retry count
* last synchronization error
* last successful synchronization
* current network state

It exists primarily to make offline behavior easy to inspect and debug.

---

# Offline Test Scenario

One of the main development tests should be:

```text
1. Enable airplane mode

2. Start Rust in Peace

3. Finish Rust in Peace

4. Start Dirt

5. Finish Dirt

6. Kill the application

7. Restart the application

8. Verify both listens still exist

9. Disable airplane mode

10. Synchronize

11. Verify the outbox is empty

12. Verify both sessions exist on the server
```

If this works reliably, the basic offline architecture is doing its job.

---

# Album Artwork Cache

Artwork should also work offline.

When artwork is first downloaded:

```text
Remote image
    ↓
Download
    ↓
MAUI FileSystem
    ↓
Local application storage
    ↓
SQLite stores local path
```

Future rendering uses the cached file.

This prevents the collection from turning into empty placeholders whenever connectivity disappears.

---

# Solution Structure

Proposed structure:

```text
SleevePocket.sln

src/

  SleevePocket.App/
    Components/
      Layout/
      Pages/
        Collection.razor
        Album.razor
        NowSpinning.razor
        History.razor
        Stats.razor
        Sync.razor

    Data/
      SleeveDatabase.cs

    Services/
      CollectionService.cs
      ListeningService.cs
      SyncService.cs
      ArtworkCacheService.cs

    Platforms/

    MauiProgram.cs
    App.xaml
    MainPage.xaml


  SleevePocket.Core/
    Models/
      Album.cs
      ListeningSession.cs
      OutboxMessage.cs
      SyncState.cs

    Interfaces/
      IAlbumRepository.cs
      IListeningRepository.cs
      IOutboxRepository.cs
      ISyncService.cs


  SleevePocket.Contracts/
    Requests/
    Responses/
    Sync/


  SleevePocket.Api/
    Controllers/
    Services/
    Persistence/
```

---

# Technology Stack

### Mobile

* .NET 10
* .NET MAUI
* Blazor Hybrid
* Razor Components

### Local Persistence

* SQLite
* `sqlite-net-pcl`

### Backend

* ASP.NET Core
* REST API

### Mobile APIs

* `Connectivity`
* `FileSystem`
* `SecureStorage` where appropriate

---

# Development Environment

The primary mobile target is Android.

MAUI does not provide a Linux desktop target.

On Fedora, non-platform-specific projects such as the API, Core library and shared code can be developed normally.

The MAUI application can be developed against Android where the required MAUI Android tooling is available.

Windows can also be used as a dedicated MAUI/Android build environment without requiring the rest of development to move away from Linux.

---

# Development Roadmap

## Phase 1 — Shell

Create the MAUI Blazor Hybrid application.

Implement:

* navigation
* layout
* basic styling
* seeded album collection

No backend.

No synchronization.

---

## Phase 2 — SQLite

Add local persistence.

Implement:

* albums
* listening sessions
* history
* application restart persistence

At this stage the entire app works offline.

---

## Phase 3 — Outbox

Introduce:

* `OutboxMessage`
* atomic local writes
* pending operation tracking
* sync diagnostics page

Still no automatic synchronization required.

---

## Phase 4 — API

Create the ASP.NET Core backend.

Implement:

* listening session endpoints
* synchronization endpoints
* persistent server storage

---

## Phase 5 — Synchronization

Implement:

* push
* pull
* retries
* exponential backoff
* manual sync
* synchronization on connectivity changes

---

## Phase 6 — Reliability

Add:

* idempotency
* optimistic concurrency
* conflict detection
* soft deletes / tombstones
* synchronization diagnostics

---

## Phase 7 — Stats

Add local statistics:

* total listens
* unique albums
* unique artists
* most played albums
* format breakdown
* monthly listening

---

## Phase 8 — Artwork

Implement:

* remote artwork download
* local caching
* offline rendering
* cache cleanup

---

# Explicitly Out of Scope

SLEEVE Pocket is intentionally small.

The following features belong to the full SLEEVE product and should not be implemented here:

* audio recognition
* Spotify integration
* streaming
* full Discogs synchronization
* release/master canonicalization
* concerts and gigs
* artist tracking
* merchandise
* social features
* recommendations
* notifications
* yearly Wrapped-style reports
* complex catalog matching
* large-scale analytics

If one of these starts appearing in this repository, scope has probably gone wrong.

---

# Definition of Done

The project is successful when:

* the app launches on Android
* the collection works without internet
* listening sessions survive application restarts
* album artwork is available offline
* several sessions can be created in airplane mode
* local changes generate outbox operations
* reconnecting allows synchronization
* retries do not produce duplicate server records
* the outbox eventually drains
* basic stats work entirely from local data
* synchronization problems can be inspected from the app

At that point SLEEVE Pocket has done its job: it is small enough to understand completely, but complicated enough to exercise the parts of MAUI that actually matter.

