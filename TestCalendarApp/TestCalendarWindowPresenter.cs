using Calendar;
using Calendar_App_MVP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestCalendarApp
{

    internal class FakeCalendarWindowView : ICalendarWindowPresenter
    {
        public List<CalendarItem>? LastLoadedItems { get; private set; }
        public List<Category>? LastLoadedCategories { get; private set; }
        public string? LastError { get; private set; }
        public bool CategoryWindowOpened { get; private set; }
        public bool EventCreationOpened { get; private set; }

        public void LoadItems(List<CalendarItem> entries) => LastLoadedItems = entries;
        public void LoadCategories(List<Category> categories) => LastLoadedCategories = categories;
        public void ShowError(string message) => LastError = message;
        public void OpenCategoryWindow() => CategoryWindowOpened = true;
        public void OpenEventCreation() => EventCreationOpened = true;
    }

    internal static class Helper
    {
        public static (HomeCalendar calendar, string dbPath) CreateTempCalendar(
            IEnumerable<(DateTime start, double durationMins, int categoryId, string details)> events)
        {
            string dbPath = Path.Combine(Path.GetTempPath(), $"test_{Guid.NewGuid():N}.db");
            var calendar = new HomeCalendar(dbPath, newDB: true);
            foreach (var (start, dur, cat, details) in events)
                calendar.events.Add(start, cat, dur, details);
            return (calendar, dbPath);
        }

        public static void Cleanup(string dbPath)
        {
            try { File.Delete(dbPath); } catch { }
        }
    }

    public class TestCalendarWindowPresenter
    {
        
        private const int DefaultCategoryId = 1;
        private static readonly int CurrentYear = DateTime.Now.Year;

        [Fact]
        public void FilterByMonth_ValidMonth_LoadsOnlyMatchingItems()
        {
            var (calendar, db) = Helper.CreateTempCalendar(new[]
            {
                (new DateTime(CurrentYear, 3, 15, 9, 0, 0), 60.0, DefaultCategoryId, "In March"),
                (new DateTime(CurrentYear, 4,  1, 9, 0, 0), 60.0, DefaultCategoryId, "In April"),
            });
            var view = new FakeCalendarWindowView();
            var presenter = new CalendarWindowPresenter(view, calendar);

            presenter.FilterByMonth("March");

            Assert.NotNull(view.LastLoadedItems);
            Assert.Single(view.LastLoadedItems!);
            Assert.Equal("In March", view.LastLoadedItems![0].ShortDescription);
            Helper.Cleanup(db);
        }

        [Fact]
        public void FilterByMonth_ResultsAreSortedByDate()
        {
            var (calendar, db) = Helper.CreateTempCalendar(new[]
            {
                (new DateTime(CurrentYear, 6, 20, 14, 0, 0), 30.0, DefaultCategoryId, "Late"),
                (new DateTime(CurrentYear, 6,  3,  8, 0, 0), 30.0, DefaultCategoryId, "Early"),
                (new DateTime(CurrentYear, 6, 11, 10, 0, 0), 30.0, DefaultCategoryId, "Mid"),
            });
            var view = new FakeCalendarWindowView();
            var presenter = new CalendarWindowPresenter(view, calendar);

            presenter.FilterByMonth("June");

            Assert.Equal(3, view.LastLoadedItems!.Count);
            Assert.Equal("Early", view.LastLoadedItems[0].ShortDescription);
            Assert.Equal("Mid", view.LastLoadedItems[1].ShortDescription);
            Assert.Equal("Late", view.LastLoadedItems[2].ShortDescription);
            Helper.Cleanup(db);
        }

        [Fact]
        public void FilterByMonth_MonthWithNoEvents_LoadsEmptyList()
        {
            var (calendar, db) = Helper.CreateTempCalendar(new[]
            {
                (new DateTime(CurrentYear, 1, 10, 9, 0, 0), 60.0, DefaultCategoryId, "January event"),
            });
            var view = new FakeCalendarWindowView();
            var presenter = new CalendarWindowPresenter(view, calendar);

            presenter.FilterByMonth("February");

            Assert.NotNull(view.LastLoadedItems);
            Assert.Empty(view.LastLoadedItems!);
            Helper.Cleanup(db);
        }

        [Fact]
        public void FilterByMonth_EventOnLastDayOfMonth_IsIncluded()
        {
            var (calendar, db) = Helper.CreateTempCalendar(new[]
            {
                (new DateTime(CurrentYear, 5, 31, 23, 59, 0), 1.0, DefaultCategoryId, "Last minute of May"),
            });
            var view = new FakeCalendarWindowView();
            var presenter = new CalendarWindowPresenter(view, calendar);

            presenter.FilterByMonth("May");

            Assert.Single(view.LastLoadedItems!);
            Helper.Cleanup(db);
        }

        [Fact]
        public void FilterByMonth_EventOnFirstDayOfMonth_IsIncluded()
        {
            var (calendar, db) = Helper.CreateTempCalendar(new[]
            {
                (new DateTime(CurrentYear, 9, 1, 0, 0, 0), 30.0, DefaultCategoryId, "First of September"),
            });
            var view = new FakeCalendarWindowView();
            var presenter = new CalendarWindowPresenter(view, calendar);

            presenter.FilterByMonth("September");

            Assert.Single(view.LastLoadedItems!);
            Helper.Cleanup(db);
        }
    }
}
