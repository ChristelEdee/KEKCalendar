# KEKCalendar

KEKCalendar is a Windows desktop calendar for organizing events, grouping them by category, and seeing where your scheduled time goes. It was built as an Agile team project at John Abbott College.

## Features

- Create, edit, and delete calendar events.
- Organize events into categories and view their dates, start times, and durations.
- Review scheduled busy time by month or category.
- Choose from blue, green, purple, and red interface themes.
- Create or reopen local calendars saved in SQLite.

## Run locally

You’ll need Windows and the .NET 8 SDK. From a terminal, run:

```powershell
git clone https://github.com/ChristelEdee/KEKCalendar.git
cd KEKCalendar
dotnet run --project Calendar_App_MVP/Calendar_App_MVP.csproj
```

You can also open `TeamKEK_v2.sln` in Visual Studio with the **.NET desktop development** workload installed. Set `Calendar_App_MVP` as the startup project and press **F5**.

When the app opens, enter a folder name and a calendar name. The app creates or opens a `.db` file under `Downloads\TeamKEKCalendar`.

## Tech stack

- **C# and .NET 8** for the application
- **WPF and XAML** for the desktop interface
- **SQLite** for local calendar storage

## My contribution

I contributed to both the code and the interface design. I focused on what information should stand out at a glance and where someone would look first to find a date or event. Working in an Agile team gave me practice explaining my design choices and incorporating different perspectives on the same screen.
