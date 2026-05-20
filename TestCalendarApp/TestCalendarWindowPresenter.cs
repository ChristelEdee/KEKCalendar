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
        public List<CalendarItemsByMonth>? LastLoadedMonthItems { get; private set; }
        public List<CalendarItemsByCategory>? LastLoadedCategoryItems { get; private set; }
        public List<Dictionary<string, object>>? LastLoadedMonthAndCategoryItems { get; private set; }
        public string? LastError { get; private set; }

        public bool CalledLoadItems = false;
        public bool CalledLoadCategories = false;
        public bool CalledShowError = false;
        public bool CalledOpenCategoryWindow = false;
        public bool CalledOpenEventCreation = false;
        public bool CalledLoadMonthItems = false;
        public bool CalledLoadCategoryItems = false;
        public bool CalledLoadMonthAndCategoryItems = false;


        public void LoadItems(List<CalendarItem> entries)
        {
            LastLoadedItems = entries;
            CalledLoadItems = true;
        }

        public void LoadMonthItems(List<CalendarItemsByMonth> monthItems)
        {
            LastLoadedMonthItems = monthItems;
            CalledLoadMonthItems = true;
        }
        public void LoadMonthAndCategoryItems(List<Dictionary<string, object>> monthAndCategoryItems, List<Category> allCategories)
        {
            LastLoadedMonthAndCategoryItems = monthAndCategoryItems;
            CalledLoadMonthAndCategoryItems = true;
        }
        public void LoadCategoryItems(List<CalendarItemsByCategory> categoryItems)
        {
            LastLoadedCategoryItems = categoryItems;
            CalledLoadCategoryItems = true;
        }

        public void LoadCategories(List<Category> categories)
        {
            LastLoadedCategories = categories;
            CalledLoadCategories = true;
        }

        public void ShowError(string message)
        {
            LastError = message;
            CalledShowError = true;
        }
        public void OpenCategoryWindow()
        {
            CalledOpenCategoryWindow = true;
        }

        public void OpenEventCreation()
        {
            CalledOpenEventCreation = true;

        }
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
        
        //private const int DefaultCategoryId = 1;
        //private static readonly int CurrentYear = DateTime.Now.Year;

        

        //[Fact]
        //public void DeleteEvent_SelectedEvent_IsSuccessfullyDeleted()
        //{
        //    //Arrange
        //    var (calendar, db) = Helper.CreateTempCalendar(new[]
        //    {
        //        (new DateTime(CurrentYear, 9, 1, 0, 0, 0), 30.0, DefaultCategoryId, "First of September"),
        //        (new DateTime(CurrentYear, 9, 2, 0, 0, 0), 30.0, DefaultCategoryId, "Second of September"),
        //        (new DateTime(CurrentYear, 9, 3, 0, 0, 0), 30.0, DefaultCategoryId, "Third of September"),

        //    });

        //    var view = new FakeCalendarWindowView();
        //    var presenter = new CalendarWindowPresenter(view, calendar);
            
        //    presenter.FilterByMonth("September");
        //    int eventsCount = view.LastLoadedItems.Count;
        //    CalendarItem itemToDelete = view.LastLoadedItems[0];


        //    //Act
        //    presenter.DeleteEvent(itemToDelete.EventID);

        //    //Assert
        //    Assert.Equal(eventsCount - 1, view.LastLoadedItems.Count);
        //    Assert.DoesNotContain(itemToDelete, view.LastLoadedItems);
        //    Helper.Cleanup(db);
        //}
    }
}
