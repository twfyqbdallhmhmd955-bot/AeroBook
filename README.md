# AeroBook – Flight Reservation System (CS312)

A Windows Forms flight booking app (C# / .NET 8) with a SQL Server database,
**plus Phase 3: Multithreading, Asynchronous Programming and a multi-client TCP Client/Server.**

| Project | What it is |
|---|---|
| `WinFormsApp2/` | **AeroBook** – the client app (login, search, seat map, passenger, payment, dashboard, database window, *Live server*) |
| `AeroBook.Server/` | **AeroBook Server** – the multi-client TCP server with its own window |
| `Shared/Protocol.cs` | The message format used by both (linked into both projects) |

## How to run

1. Open **`AeroBook.sln`** in Visual Studio 2022 (needs the .NET 8 SDK and internet the first time for the NuGet package).
2. Right-click the solution → **Configure Startup Projects…** → **Multiple startup projects** →
   set **AeroBook.Server** and **WinFormsApp2** to **Start**.
3. Press **F5**. In the server window press **Start** (port 5050).
4. In AeroBook: log in (`admin` / `1234`) → **Live server** (top menu) → **Connect**.
5. Second client: right-click **WinFormsApp2** → **Debug → Start New Instance**
   (or run `WinFormsApp2\bin\Debug\net8.0-windows\win-x64\AeroBook.exe` again), sign up a second user and connect.

Other PCs on the same Wi-Fi can connect with the LAN address shown in the server window
(allow the server in Windows Firewall when asked).

## Phase 3 features (where to find them)

| Requirement | What the app does | Code |
|---|---|---|
| Background work without freezing the UI | Connecting, waiting for the server, the export, the stress test – all `async`/`await` | `Net/AeroClient.cs`, `DatabaseForm.cs`, `ServerForm.cs` |
| Progress reporting | Export progress bar, stress-test progress bar (`IProgress<T>` / `Progress<T>`) | `ExportBoardingPassesAsync`, `RunStressTestAsync` |
| Cancellation | Cancel buttons for export, stress test, and connecting (`CancellationTokenSource`) | same + `LiveServerForm.ConnectOrCancelAsync` |
| Synchronization | `lock` on seats/clients on the server, `SemaphoreSlim` for socket writes, `Interlocked` counters, `ConcurrentQueue` outbox | `AeroServer.HandleBook`, `ClientSession`, `AeroClient.SendAsync` |
| Thread-safe GUI updates | Server: `InvokeRequired` → `BeginInvoke`; client: `SynchronizationContext.Post`; `Progress<T>` | `ServerForm.RunOnUi`, `AeroClient.Post` |
| Dedicated thread | The client reads the socket on its own background `Thread` | `AeroClient.ReceiveLoop` |
| TCP Server, multi-client | `TcpListener` + one task per client; 2+ clients at the same time | `AeroServer.AcceptLoopAsync`, `ClientSession.RunAsync` |
| Two-way data | Client → server: book/cancel/chat. Server → clients: seat updates, chat, announcements, online list | `Shared/Protocol.cs` |
| Network errors / disconnect | Connect timeout, "server not running" message, heartbeat (PING every 5 s, dead after 15 s), automatic reconnect, kick | `AeroClient.Heartbeat`, `ReconnectLoopAsync`, `AeroServer.WatchdogLoopAsync` |
| Integrated in the project | Live seat map, server-confirmed booking, live chat, boarding-pass export from the database | `Form1.Network.cs` |

## Demo (about 5 minutes)

1. Start the server, connect **two** AeroBook apps → both appear in *Connected clients*.
2. Both apps: search **Cairo → Dubai**, flight **MS120** (title shows **● LIVE**).
3. App 1 books seat 3C → it turns red **instantly** in App 2 (“Live: seat 3C was just booked by …”).
4. Both apps pick the **same free seat** and go to Payment. App 1 pays first → App 2 gets a “seat was just taken” pop-up; if App 2 still pays, the server refuses (no double booking) and sends it back to the seat map.
5. Chat between the apps, then send an **Announcement** from the server → pop-up in every app.
6. Server: **Run stress test** (6 bots × 20 attempts) → watch MS120 fill up live; result says *0 double bookings*. Try **Cancel**.
7. **Stop** the server → apps show “Connection lost – reconnecting”; **Start** it again → they reconnect alone.
8. Database window → Reports → **Export boarding passes** → progress bar, UI still works, **Cancel**, **Open folder**.

Without the server the app works exactly like before (offline mode).
