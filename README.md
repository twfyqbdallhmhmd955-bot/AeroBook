# AeroBook – Flight Reservation System (CS312)

AeroBook is a Windows Forms flight-booking application (C# / .NET 8) with a SQL Server database, a multi-client TCP Client/Server, and background (multithreaded / asynchronous) operations.

## Table of contents
1. [Problem Definition & Requirements](#1-problem-definition--requirements)
2. [Technical Documentation](#2-technical-documentation)
3. [Multithreading & Asynchronous Programming](#3-multithreading--asynchronous-programming)
4. [Network Application](#4-network-application)
5. [Demo script](#5-demo-script-about-5-minutes)

---

## 1. Problem Definition & Requirements

### Project name
**AeroBook – Flight Reservation System**

### Project description
A desktop application where a passenger searches for a flight, chooses a seat on a visual seat map, enters passenger details, pays, and receives a booking confirmation. Staff can manage all bookings stored in a SQL Server database, read reports and charts, and run a TCP server that connects several copies of the application together in real time.

### Problem definition
Booking seats by hand (paper lists or spreadsheets) causes these problems:
- **Double booking** – two people get the same seat when several employees book at the same time.
- **Data errors and slow search** – passenger data is typed again and again, and finding one booking among thousands is slow.
- **No overview** – managers cannot quickly see revenue, the busiest flights or the seat occupancy.
- **Frozen programs** – long operations (for example creating thousands of documents) make a simple program stop responding.
- **No communication** – staff on different computers cannot see each other's activity or send notices.

### Project objectives
- Make double booking impossible (database constraint + server-side lock).
- Store all data in a relational database with safe transactions.
- Give fast search, filtering, editing and deleting of bookings.
- Show statistics and charts for decision making.
- Keep the user interface responsive during long and network operations.
- Let several clients work at the same time and see live seat updates.

### Target users and main actors
| Actor | What they do |
|---|---|
| **Passenger / user** | Logs in, searches flights, picks a seat, pays, gets the booking summary. |
| **Administrator / staff** | Searches, edits and deletes bookings, creates bookings, reads reports, exports boarding passes. |
| **Server operator** | Starts and stops the TCP server, watches clients, sends announcements, runs the stress test. |

### Main functional requirements
- Login and sign up with input validation.
- Flight search (from, to, dates, passengers).
- Seat map: available / booked / selected seats; book and cancel a seat.
- Passenger details and payment (Card, Mobile wallet, Cash at airport).
- Booking confirmation with a booking reference.
- Database window: list, search, filter (city, payment), update, delete, create bookings (with transactions).
- Reports: bookings count, paid revenue, average ticket, top flight, busiest flights chart, seat occupancy chart.
- Export one PNG boarding pass per booking in the background (progress + cancel).
- Live server: chat, announcements, live seat updates, no double booking, automatic reconnect.

---

## 2. Technical Documentation

### Solution structure
| Project | What it is |
|---|---|
| `WinFormsApp2/` | **AeroBook** – the client app (login, search, seat map, passenger, payment, dashboard, database window, Live server) |
| `AeroBook.Server/` | **AeroBook Server** – the multi-client TCP server with its own window |
| `Shared/Protocol.cs` | The message format used by both (linked into both projects) |

### Main modules and features
- **GUI** – Windows Forms screens with custom GDI+ drawing (gradients, seat map, charts).
- **Database layer** – `AeroDb.cs` (all ADO.NET code) and `AeroDbScript.cs` (SQL that creates the database).
- **Reports and visualization** – key numbers, bar chart and ring chart drawn with GDI+.
- **Network** – `Net/AeroClient.cs`, `AeroBook.Server/`, `Shared/Protocol.cs`.
- **Background operations** – boarding-pass export, stress test, connection and reconnect.

### Technologies used
- C# and **.NET 8** (Windows Forms)
- **SQL Server LocalDB** with **ADO.NET** (`Microsoft.Data.SqlClient`, NuGet)
- **GDI+** (`System.Drawing`) for graphics and charts
- **TCP sockets** (`TcpListener`, `TcpClient`) with `async/await`, `Task`, `Thread`, `lock`, `SemaphoreSlim`, `Interlocked`, `CancellationToken`, `IProgress<T>`
- Visual Studio 2022

### Build and run instructions
1. Open `AeroBook.sln` in **Visual Studio 2022** (needs the **.NET 8 SDK** and internet the first time to restore the NuGet package).
2. Right-click the solution → **Configure Startup Projects…** → **Multiple startup projects** → set `AeroBook.Server` and `WinFormsApp2` to **Start**.
3. Press **F5** (or Build → Rebuild Solution first).

### Database setup instructions
No manual setup is needed.
- The app uses **SQL Server LocalDB** (`(localdb)\MSSQLLocalDB`), which is installed with Visual Studio (".NET desktop development" workload).
- On the first start, the app creates the database **`AeroBookDb`**, its tables (`Flights`, `Passengers`, `Bookings`, `Payments`), the keys and constraints, and sample data (flights and about 1,600 bookings). The SQL is in `WinFormsApp2/AeroDbScript.cs` and runs automatically.
- To reset the data, delete the database `AeroBookDb` in Visual Studio's **SQL Server Object Explorer** and start the app again.
- Database design: a passenger has many bookings, a flight has many bookings, and a booking has one payment (deleted automatically with the booking). A seat of a flight is unique (`UQ_Bookings_Seat`).

### Server startup instructions
1. Run **AeroBook Server** (it starts together with the app when both projects are set to Start).
2. Check the port (default **5050**) and press **Start**.
3. The status shows "Running on port 5050" and the server's addresses (this PC and LAN).

### Client connection instructions
1. In AeroBook, log in (demo account shown on the login screen) → **Live server** (top menu).
2. Enter the server address and port, then press **Connect**.
3. A second client: right-click `WinFormsApp2` → **Debug → Start New Instance** (or run `WinFormsApp2\bin\Debug\net8.0-windows\win-x64\AeroBook.exe` again), sign up a second user and connect.

### IP address and port configuration
| Setting | Value |
|---|---|
| Server port | **5050** (can be changed in the server window before pressing Start) |
| Client on the same PC | **127.0.0.1** : 5050 |
| Client on another PC (same Wi-Fi) | the **LAN address** shown in the server window : 5050 |
| Firewall | allow the server in Windows Firewall when Windows asks |

---

## 3. Multithreading & Asynchronous Programming

| Requirement | What the app does | Code |
|---|---|---|
| Background work without freezing the UI | Connecting, waiting for the server, the export and the stress test all use async/await | `Net/AeroClient.cs`, `DatabaseForm.cs`, `ServerForm.cs` |
| Progress reporting | Export progress bar and stress-test progress bar (`IProgress<T>` / `Progress<T>`) | `ExportBoardingPassesAsync`, `RunStressTestAsync` |
| Cancellation | Cancel buttons for the export, the stress test and connecting (`CancellationTokenSource`) | same + `LiveServerForm.ConnectOrCancelAsync` |
| Synchronization | `lock` on seats and clients on the server, `SemaphoreSlim` for socket writes, `Interlocked` counters, `ConcurrentQueue` outbox | `AeroServer.HandleBook`, `ClientSession`, `AeroClient.SendAsync` |
| Thread-safe GUI updates | Server: `InvokeRequired` → `BeginInvoke`; client: `SynchronizationContext.Post`; `Progress<T>` | `ServerForm.RunOnUi`, `AeroClient.Post` |
| Dedicated thread | The client reads the socket on its own background `Thread` | `AeroClient.ReceiveLoop` |
| Exception handling | try/catch/finally around background work; cancellation handled separately from errors; the UI is restored after completion, cancel or failure | all of the above |

## 4. Network Application

| Requirement | What the app does | Code |
|---|---|---|
| TCP Server, multi-client | `TcpListener` + one task per client; two or more clients at the same time | `AeroServer.AcceptLoopAsync`, `ClientSession.RunAsync` |
| Two-way data | Client → server: book / cancel / chat. Server → clients: seat updates, chat, announcements, online list | `Shared/Protocol.cs` |
| Network errors / disconnect | Connect timeout, "server not running" message, heartbeat (PING every 5 s, dead after 15 s), automatic reconnect, kick | `AeroClient.Heartbeat`, `ReconnectLoopAsync`, `AeroServer.WatchdogLoopAsync` |
| Integrated in the project | Live seat map, server-confirmed booking, live chat, boarding-pass export from the database | `Form1.Network.cs` |
| Logging and status | Server log, network log, connected-client table, counters (clients, messages, bookings accepted / denied, booked seats) | `ServerForm.cs`, `LiveServerForm.cs` |

## 5. Demo script (about 5 minutes)
1. Start the server, connect two AeroBook apps → both appear in **Connected clients**.
2. Both apps: search **Cairo → Dubai**, flight **MS120** (title shows ● LIVE).
3. App 1 books seat **3C** → it turns red instantly in App 2 ("Live: seat 3C was just booked by …").
4. Both apps pick the same free seat and go to Payment. App 1 pays first → App 2 gets a "seat was just taken" pop-up; if App 2 still pays, the server refuses (no double booking) and sends it back to the seat map.
5. Chat between the apps, then send an **Announcement** from the server → pop-up in every app.
6. Server: **Run stress test** (6 bots × 20 attempts) → watch MS120 fill up live; the result says 0 double bookings. Try **Cancel**.
7. **Stop** the server → apps show "Connection lost – reconnecting"; **Start** it again → they reconnect alone.
8. Database window → **Reports** → **Export boarding passes** → progress bar, UI still works, **Cancel**, **Open folder**.
9. Without the server the app works exactly like before (offline mode).
