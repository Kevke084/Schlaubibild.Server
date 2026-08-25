using Ical.Net;
using Ical.Net.CalendarComponents;
using Ical.Net.DataTypes;
using Ical.Net.Utility;

using SixLabors.Fonts;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.Processing;

namespace SchlaubiBild.Server.Modules;

public class CalendarModule : IModule
{
    private static readonly Font EventFont =
        SystemFonts.CreateFont("Arial", 18);

    private static readonly HttpClient HttpClient = new();

    // =========================================================
    // KONFIGURATION
    // =========================================================

    private static readonly CalendarSource[] Calendars =
    [
        new(
             "Termine Kevin",
             ""),
 
         new(
             "Gemeinsam",
             ""),
 
    ];

    private const int DaysToShow = 7;
    private const int MaxEvents = 15;

    // =========================================================
    // HAUPTFUNKTION
    // =========================================================

    public async Task RenderAsync(
        Image image,
        Rectangle rect,
        CancellationToken cancellationToken)
    {
        List<CalendarEntry> entries;

        try
        {
            entries = await LoadCalendarEntriesAsync(
                cancellationToken);

            Console.WriteLine(
                $"CalendarModule: RenderAsync -> {entries.Count} Entries");
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                $"CalendarModule: GLOBALER FEHLER: {ex}");

            RenderError(
                image,
                rect,
                ex.Message);

            return;
        }

        RenderCalendar(
            image,
            rect,
            entries);
    }

    // =========================================================
    // ALLE KALENDER LADEN
    // =========================================================

    private static async Task<List<CalendarEntry>> LoadCalendarEntriesAsync(
        CancellationToken cancellationToken)
    {
        var allEntries = new List<CalendarEntry>();

        var nowLocal = DateTime.Now;

        var start = DateTime.SpecifyKind(
            nowLocal,
            DateTimeKind.Unspecified);

        var end = DateTime.SpecifyKind(
            nowLocal.Date
                .AddDays(DaysToShow)
                .AddTicks(-1),
            DateTimeKind.Unspecified);

        var startCal = new CalDateTime(
            start,
            true);

        var endCal = new CalDateTime(
            end,
            true);

        Console.WriteLine(
            $"CalendarModule: Suchzeitraum " +
            $"{start:dd.MM.yyyy HH:mm} bis " +
            $"{end:dd.MM.yyyy HH:mm}");

        // =====================================================
        // JEDEN KALENDER EINZELN ABFRAGEN
        // =====================================================

        foreach (var calendarSource in Calendars)
        {
            try
            {
                Console.WriteLine(
                    $"CalendarModule: Lade '{calendarSource.Name}'");

                var ics =
                    await HttpClient.GetStringAsync(
                        calendarSource.Url,
                        cancellationToken);

                Console.WriteLine(
                    $"CalendarModule: '{calendarSource.Name}' " +
                    $"ICS geladen, Länge = {ics.Length}");

                var calendar =
                    Calendar.Load(ics);

                if (calendar == null)
                {
                    Console.WriteLine(
                        $"CalendarModule: '{calendarSource.Name}' " +
                        $"Calendar.Load() = null");

                    continue;
                }

                var occurrences =
                    calendar
                        .GetOccurrences(startCal)
                        .TakeWhileBefore(endCal)
                        .ToList();

                Console.WriteLine(
                    $"CalendarModule: '{calendarSource.Name}' -> " +
                    $"{occurrences.Count} Occurrences");

                foreach (var occurrence in occurrences)
                {
                    if (occurrence.Source
                        is not CalendarEvent calendarEvent)
                    {
                        continue;
                    }

                    if (calendarEvent.Status ==
                        EventStatus.Cancelled)
                    {
                        continue;
                    }

                    var startTime =
                        occurrence.Period.StartTime;

                    if (startTime == null)
                    {
                        continue;
                    }

                    DateTime localStart;

                    if (calendarEvent.IsAllDay)
                    {
                        localStart =
                            startTime.Date.ToDateTime(
                                TimeOnly.MinValue);
                    }
                    else
                    {
                        localStart =
                            startTime.AsUtc.ToLocalTime();
                    }

                    var title =
                        string.IsNullOrWhiteSpace(
                            calendarEvent.Summary)
                            ? "(Ohne Titel)"
                            : calendarEvent.Summary;

                    var entry =
                        new CalendarEntry
                        {
                            CalendarName =
                                calendarSource.Name,

                            Title =
                                title,

                            Start =
                                localStart,

                            IsAllDay =
                                calendarEvent.IsAllDay
                        };

                    allEntries.Add(entry);

                    Console.WriteLine(
                        $"CalendarModule ENTRY: " +
                        $"{entry.CalendarName} | " +
                        $"{entry.Start:dd.MM.yyyy HH:mm} | " +
                        $"{entry.Title}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"CalendarModule: FEHLER bei " +
                    $"'{calendarSource.Name}': {ex}");
            }
        }

        // =====================================================
        // GEMEINSAM SORTIEREN
        // =====================================================

        var result =
            allEntries
                .OrderBy(entry => entry.Start)
                .Take(MaxEvents)
                .ToList();

        Console.WriteLine(
            $"CalendarModule: Insgesamt " +
            $"{result.Count} Entries zum Rendern");

        return result;
    }

    // =========================================================
    // EINFACHER RENDERER
    // =========================================================
    //
    // Das ist bewusst praktisch exakt die Version,
    // die bei dir funktioniert hat.
    // =========================================================

    private static void RenderCalendar(
        Image image,
        Rectangle rect,
        IReadOnlyList<CalendarEntry> entries)
    {
        Console.WriteLine(
            $"CalendarModule: RenderCalendar gestartet, " +
            $"rect={rect}, entries={entries.Count}");

        image.Mutate(ctx =>
        {
            float x =
                rect.X + 10;

            float y =
                rect.Y + 10;

            const float lineHeight =
                28;

            // Rahmen
            ctx.Draw(
                Pens.Solid(
                    Color.White,
                    2),
                rect);

            // Überschrift
            ctx.DrawText(
                "Kalender",
                EventFont,
                Color.White,
                new PointF(
                    x,
                    y));

            y += 35;

            // Auch bei 0 Entries soll sichtbar etwas erscheinen
            if (entries.Count == 0)
            {
                ctx.DrawText(
                    "Keine Termine",
                    EventFont,
                    Color.White,
                    new PointF(
                        x,
                        y));

                return;
            }

            foreach (var entry in entries)
            {
                string text;

                if (entry.IsAllDay)
                {
                    text =
                        $"{entry.Start:dd.MM.} " +
                        $"ganztägig | " +
                        $"{entry.CalendarName} | " +
                        $"{entry.Title}";
                }
                else
                {
                    text =
                        $"{entry.Start:dd.MM. HH:mm} | " +
                        $"{entry.CalendarName} | " +
                        $"{entry.Title}";
                }

                Console.WriteLine(
                    $"CalendarModule RENDER: {text}");

                ctx.DrawText(
                    text,
                    EventFont,
                    Color.White,
                    new PointF(
                        x,
                        y));

                y += lineHeight;

                if (y + lineHeight >
                    rect.Bottom)
                {
                    break;
                }
            }
        });

        Console.WriteLine(
            "CalendarModule: RenderCalendar abgeschlossen");
    }

    // =========================================================
    // FEHLER RENDERN
    // =========================================================

    private static void RenderError(
        Image image,
        Rectangle rect,
        string error)
    {
        image.Mutate(ctx =>
        {
            float x =
                rect.X + 10;

            float y =
                rect.Y + 10;

            ctx.Draw(
                Pens.Solid(
                    Color.White,
                    2),
                rect);

            ctx.DrawText(
                "CALENDAR ERROR",
                EventFont,
                Color.White,
                new PointF(
                    x,
                    y));

            y += 30;

            ctx.DrawText(
                error,
                EventFont,
                Color.White,
                new PointF(
                    x,
                    y));
        });
    }

    // =========================================================
    // DATENKLASSEN
    // =========================================================

    private sealed class CalendarEntry
    {
        public required string CalendarName
        {
            get;
            init;
        }

        public required string Title
        {
            get;
            init;
        }

        public required DateTime Start
        {
            get;
            init;
        }

        public required bool IsAllDay
        {
            get;
            init;
        }
    }

    private sealed record CalendarSource(
        string Name,
        string Url);
}