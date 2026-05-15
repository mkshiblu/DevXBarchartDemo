using DevExpress.Maui.Charts;

namespace DevXBarchartDemo;

public partial class MainPage : ContentPage
{
    const int year = 2026;
    const int month = 5;

    public record DailyEvent
    {
        public DateTime Date { get; init; }
        public double Value { get; init; }
    }

    public MainPage()
    {
        InitializeComponent();
        Update();
    }

    public void Update()
    {
        var events = LoadEvents();
        var dailyEvents = FillUpMissingDays(events, year, month);
        chartSeries.DataSource = dailyEvents;

        axisYRange.VisualMax = 10;
        axisYRange.Max = 10;

        UpdateDateTimeAxis(dailyEvents);
    }

    public void UpdateDateTimeAxis(IList<DailyEvent> dailyEvents)
    {
        if (dailyEvents is null || dailyEvents.Count == 0) return;

        var dateMin = dailyEvents.Min(de => de.Date).Date;
        var dateMax = dailyEvents.Max(de => de.Date).Date;
        var totalDays = (dateMax - dateMin).Days;
        var dateMiddle = dateMin.AddDays(totalDays / 2);

        dateTimeAxis.MeasureUnit = DateTimeMeasureUnit.Day;
        dateTimeAxis.GridAlignment = DateTimeMeasureUnit.Day;
        dateTimeAxis.GridSpacing = 1;
        dateTimeAxis.Range = new DateRange { Min = dateMin, Max = dateMax };

        dateTimeAxis.LabelTextFormatter = new SelectedDatesProvider(
            new[] { dateMin, dateMiddle, dateMax },
            "MMM dd");
    }

    /// <summary>
    /// Adds missing days to the list of events with zero values,
    /// so that the chart displays all days of the month, not just those with events.
    /// </summary>
    static List<DailyEvent> FillUpMissingDays(IList<DailyEvent> dailyEvents, int year, int month)
    {
        var freqPerDay = new DailyEvent[DateTime.DaysInMonth(year, month)];

        foreach (var dailyEvent in dailyEvents)
            freqPerDay[dailyEvent.Date.Day - 1] = dailyEvent;

        for (var i = 0; i < freqPerDay.Length; i++)
        {
            if (freqPerDay[i] == null)
                freqPerDay[i] = new DailyEvent { Date = new DateTime(year, month, i + 1), Value = 0 };
        }

        return freqPerDay.ToList();
    }

    IList<DailyEvent> LoadEvents() => new List<DailyEvent>
        {
            new() { Date = new DateTime(year, month, 1), Value = 10 },
            new() { Date = new DateTime(year, month, 2), Value = 20 },
            new() { Date = new DateTime(year, month, 3), Value = 15 },
            new() { Date = new DateTime(year, month, 20), Value = 25 },
            new() { Date = new DateTime(year, month, 5), Value = 30 },
            new() { Date = new DateTime(year, month, 26), Value = 2 },
        };

    sealed class SelectedDatesProvider(IEnumerable<DateTime> dates, string format) : IAxisLabelTextFormatter
    {
        readonly HashSet<DateOnly> _allowed = [.. dates.Select(DateOnly.FromDateTime)];
        readonly string _format = format;

        public string Format(object value)
        {
            if (value is DateTime d && _allowed.Contains(DateOnly.FromDateTime(d)))
                return d.ToString(_format);
            return string.Empty;
        }
    }
}
