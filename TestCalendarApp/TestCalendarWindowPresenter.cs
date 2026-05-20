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

    [Collection("Sequential")]
    public class TestCalendarWindowPresenter
    {

        private const int DefaultCategoryId = 1;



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

        // -----------------------------------------------------------------------
        // LoadItemsByMonth 
        // -----------------------------------------------------------------------

        [Fact]
        public void LoadItemsByMonth_NoFilters_CallsLoadMonthItems()
        {
            // Arrange
            var (calendar, db) = Helper.CreateTempCalendar(Array.Empty<(DateTime, double, int, string)>());
            var view = new FakeCalendarWindowView();
            var presenter = new CalendarWindowPresenter(view, calendar);

            // Act
            presenter.LoadItemsByMonth();

            // Assert
            Assert.True(view.CalledLoadMonthItems);
            Assert.False(view.CalledShowError);
            Helper.Cleanup(db);
        }

        [Fact]
        public void LoadItemsByMonth_OneEvent_ReturnsOneValidMonthEntry()
        {
            // Arrange
            var (calendar, db) = Helper.CreateTempCalendar(new[]
            {
                (new DateTime(2025, 3, 10), 60.0, DefaultCategoryId, "March event")
            });
            var view = new FakeCalendarWindowView();
            var presenter = new CalendarWindowPresenter(view, calendar);

            // Act
            presenter.LoadItemsByMonth();

            // Assert
            Assert.Single(view.LastLoadedMonthItems);
            Assert.Equal("2025/03", view.LastLoadedMonthItems[0].Month);
            Helper.Cleanup(db);
        }


        [Fact]
        public void LoadItemsByMonth_OneEvent_TotalBusyTimeIsCorrect()
        {
            // Arrange
            var (calendar, db) = Helper.CreateTempCalendar(new[]
            {
                (new DateTime(2025, 3, 10), 60.0, DefaultCategoryId, "March event")
            });
            var view = new FakeCalendarWindowView();
            var presenter = new CalendarWindowPresenter(view, calendar);

            // Act
            presenter.LoadItemsByMonth();

            // Assert
            Assert.Equal(60, view.LastLoadedMonthItems[0].TotalBusyTime);
            Helper.Cleanup(db);
        }

        [Fact]
        public void LoadItemsByMonth_OneEvent_ItemsListHasOneEntry()
        {
            // Arrange
            var (calendar, db) = Helper.CreateTempCalendar(new[]
            {
                (new DateTime(2025, 3, 10), 60.0, DefaultCategoryId, "March event")
            });
            var view = new FakeCalendarWindowView();
            var presenter = new CalendarWindowPresenter(view, calendar);

            // Act
            presenter.LoadItemsByMonth();

            // Assert
            Assert.Single(view.LastLoadedMonthItems[0].Items);
            Helper.Cleanup(db);
        }


        [Fact]
        public void LoadItemsByMonth_TwoEventsSameMonth_GroupedIntoOne()
        {
            // Arrange
            var (calendar, db) = Helper.CreateTempCalendar(new[]
            {
                (new DateTime(2025, 4, 5),  30.0, DefaultCategoryId, "Event A"),
                (new DateTime(2025, 4, 20), 45.0, DefaultCategoryId, "Event B")
            });
            var view = new FakeCalendarWindowView();
            var presenter = new CalendarWindowPresenter(view, calendar);

            // Act
            presenter.LoadItemsByMonth();

            // Assert
            Assert.Single(view.LastLoadedMonthItems);
            Helper.Cleanup(db);
        }

        [Fact]
        public void LoadItemsByMonth_TwoEventsInSameMonth_SumTotalBusyTime()
        {
            // Arrange
            var (calendar, db) = Helper.CreateTempCalendar(new[]
            {
                (new DateTime(2025, 4, 5),  30.0, DefaultCategoryId, "Event A"),
                (new DateTime(2025, 4, 20), 45.0, DefaultCategoryId, "Event B")
            });
            var view = new FakeCalendarWindowView();
            var presenter = new CalendarWindowPresenter(view, calendar);

            // Act
            presenter.LoadItemsByMonth();

            // Assert
            Assert.Equal(75, view.LastLoadedMonthItems[0].TotalBusyTime);
            Helper.Cleanup(db);
        }

        [Fact]
        public void LoadItemsByMonth_TwoEventsInSameMonth_ItemsListHasTwoEntries()
        {
            // Arrange
            var (calendar, db) = Helper.CreateTempCalendar(new[]
            {
                (new DateTime(2025, 4, 5),  30.0, DefaultCategoryId, "Event A"),
                (new DateTime(2025, 4, 20), 45.0, DefaultCategoryId, "Event B")
            });
            var view = new FakeCalendarWindowView();
            var presenter = new CalendarWindowPresenter(view, calendar);

            // Act
            presenter.LoadItemsByMonth();

            // Assert
            Assert.Equal(2, view.LastLoadedMonthItems[0].Items.Count);
            Helper.Cleanup(db);
        }


        [Fact]
        public void LoadItemsByMonth_TwoEventsDifferentMonths_TwoEntries()
        {
            // Arrange
            var (calendar, db) = Helper.CreateTempCalendar(new[]
            {
                (new DateTime(2025, 3, 10), 60.0, DefaultCategoryId, "March event"),
                (new DateTime(2025, 5, 15), 90.0, DefaultCategoryId, "May event")
            });
            var view = new FakeCalendarWindowView();
            var presenter = new CalendarWindowPresenter(view, calendar);

            // Act
            presenter.LoadItemsByMonth();

            // Assert
            Assert.Equal(2, view.LastLoadedMonthItems.Count);
            Helper.Cleanup(db);
        }

        [Fact]
        public void LoadItemsByMonth_TwoEventsDifferentMonths_CorrectBusyTime()
        {
            // Arrange
            var (calendar, db) = Helper.CreateTempCalendar(new[]
            {
                (new DateTime(2025, 3, 10), 60.0, DefaultCategoryId, "March event"),
                (new DateTime(2025, 5, 15), 90.0, DefaultCategoryId, "May event")
            });
            var view = new FakeCalendarWindowView();
            var presenter = new CalendarWindowPresenter(view, calendar);

            // Act
            presenter.LoadItemsByMonth();

            // Assert
            Assert.Equal(60, view.LastLoadedMonthItems[0].TotalBusyTime);
            Assert.Equal(90, view.LastLoadedMonthItems[1].TotalBusyTime);
            Helper.Cleanup(db);
        }


        [Fact]
        public void LoadItemsByMonth_WithStartDateFilter_NoEarlierEvents()
        {
            // Arrange
            var (calendar, db) = Helper.CreateTempCalendar(new[]
            {
                (new DateTime(2025, 1, 10), 60.0, DefaultCategoryId, "January event"),
                (new DateTime(2025, 6, 10), 60.0, DefaultCategoryId, "June event")
            });
            var view = new FakeCalendarWindowView();
            var presenter = new CalendarWindowPresenter(view, calendar);

            // Act
            presenter.LoadItemsByMonth(start: new DateTime(2025, 4, 1));

            // Assert
            Assert.Single(view.LastLoadedMonthItems);
            Assert.Equal("2025/06", view.LastLoadedMonthItems[0].Month);
            Helper.Cleanup(db);
        }

        [Fact]
        public void LoadItemsByMonth_WithEndDateFilter_NoLaterEvents()
        {
            // Arrange
            var (calendar, db) = Helper.CreateTempCalendar(new[]
            {
                (new DateTime(2025, 1, 10), 60.0, DefaultCategoryId, "January event"),
                (new DateTime(2025, 6, 10), 60.0, DefaultCategoryId, "June event")
            });
            var view = new FakeCalendarWindowView();
            var presenter = new CalendarWindowPresenter(view, calendar);

            // Act
            presenter.LoadItemsByMonth(end: new DateTime(2025, 3, 31));

            // Assert
            Assert.Single(view.LastLoadedMonthItems);
            Assert.Equal("2025/01", view.LastLoadedMonthItems[0].Month);
            Helper.Cleanup(db);
        }

        [Fact]
        public void LoadItemsByMonth_WithStartAndEndDateFilter_IncludesEventsInRange()
        {
            // Arrange
            var (calendar, db) = Helper.CreateTempCalendar(new[]
            {
                (new DateTime(2025, 1, 10), 60.0, DefaultCategoryId, "January event"),
                (new DateTime(2025, 4, 10), 60.0, DefaultCategoryId, "April event"),
                (new DateTime(2025, 9, 10), 60.0, DefaultCategoryId, "September event")
            });
            var view = new FakeCalendarWindowView();
            var presenter = new CalendarWindowPresenter(view, calendar);

            // Act
            presenter.LoadItemsByMonth(start: new DateTime(2025, 3, 1), end: new DateTime(2025, 6, 30));

            // Assert
            Assert.Single(view.LastLoadedMonthItems);
            Assert.Equal("2025/04", view.LastLoadedMonthItems[0].Month);
            Helper.Cleanup(db);
        }


        [Fact]
        public void LoadItemsByMonth_WithCategoryFilter_IncludesMatchingCategory()
        {
            // Arrange
            var (calendar, db) = Helper.CreateTempCalendar(Array.Empty<(DateTime, double, int, string)>());
            var categories = calendar.categories.GetCategoriesList();
            int catId1 = categories[0].Id;
            int catId2 = categories[1].Id;
            calendar.events.Add(new DateTime(2025, 3, 10), catId1, 60, "Cat1 event");
            calendar.events.Add(new DateTime(2025, 3, 15), catId2, 90, "Cat2 event");
            var view = new FakeCalendarWindowView();
            var presenter = new CalendarWindowPresenter(view, calendar);

            // Act
            presenter.LoadItemsByMonth(filterByCategory: true, categoryId: catId1);

            // Assert
            Assert.Single(view.LastLoadedMonthItems);
            Assert.Equal(60, view.LastLoadedMonthItems[0].TotalBusyTime);
            Assert.False(view.CalledShowError);
            Helper.Cleanup(db);
        }


        // -----------------------------------------------------------------------
        // UpdateEvent 
        // -----------------------------------------------------------------------

        [Fact]
        public void UpdateEvent_ValidParams_CallsLoadItemsOnView()
        {
            // Arrange
            var (calendar, db) = Helper.CreateTempCalendar(new[]
            {
                (new DateTime(2025, 5, 1), 60.0, DefaultCategoryId, "Before")
            });
            var view = new FakeCalendarWindowView();
            var presenter = new CalendarWindowPresenter(view, calendar);
            int eventId = calendar.events.GetEventsList()[0].Id;

            // Act
            presenter.UpdateEvent(eventId, new DateTime(2025, 5, 2, 10, 0, 0), 90, "Updated", DefaultCategoryId);

            // Assert
            Assert.True(view.CalledLoadItems);
            Helper.Cleanup(db);
        }

        
        [Fact]
        public void UpdateEvent_ValidParams_DescriptionIsUpdatedInCalendar()
        {
            // Arrange
            var (calendar, db) = Helper.CreateTempCalendar(new[]
            {
                (new DateTime(2025, 5, 1), 60.0, DefaultCategoryId, "Before")
            });
            var view = new FakeCalendarWindowView();
            var presenter = new CalendarWindowPresenter(view, calendar);
            int eventId = calendar.events.GetEventsList()[0].Id;

            // Act
            presenter.UpdateEvent(eventId, new DateTime(2025, 5, 1), 60, "Updated description", DefaultCategoryId);

            // Assert
            Assert.Contains(view.LastLoadedItems, item => item.ShortDescription == "Updated description");
            Assert.DoesNotContain(view.LastLoadedItems, item => item.ShortDescription == "Before");
            Helper.Cleanup(db);
        }

        [Fact]
        public void UpdateEvent_ValidParams_DurationIsUpdatedInCalendar()
        {
            // Arrange
            var (calendar, db) = Helper.CreateTempCalendar(new[]
            {
                (new DateTime(2025, 5, 1), 60.0, DefaultCategoryId, "Before")
            });
            var view = new FakeCalendarWindowView();
            var presenter = new CalendarWindowPresenter(view, calendar);
            int eventId = calendar.events.GetEventsList()[0].Id;

            // Act
            presenter.UpdateEvent(eventId, new DateTime(2025, 5, 1), 120, "Before", DefaultCategoryId);

            // Assert
            Assert.Contains(view.LastLoadedItems, item => item.DurationInMinutes == 120);
            Helper.Cleanup(db);
        }

        [Fact]
        public void UpdateEvent_ValidParams_StartDateIsUpdatedInCalendar()
        {
            // Arrange
            var (calendar, db) = Helper.CreateTempCalendar(new[]
            {
                (new DateTime(2025, 5, 1), 60.0, DefaultCategoryId, "Before")
            });
            var view = new FakeCalendarWindowView();
            var presenter = new CalendarWindowPresenter(view, calendar);
            int eventId = calendar.events.GetEventsList()[0].Id;
            DateTime newDate = new DateTime(2025, 6, 15, 9, 30, 0);

            // Act
            presenter.UpdateEvent(eventId, newDate, 60, "Before", DefaultCategoryId);

            // Assert
            Assert.Contains(view.LastLoadedItems, item => item.StartDateTime == newDate);
            Helper.Cleanup(db);
        }

        [Fact]
        public void UpdateEvent_ValidParams_CategoryIsUpdatedInCalendar()
        {
            // Arrange
            var (calendar, db) = Helper.CreateTempCalendar(Array.Empty<(DateTime, double, int, string)>());
            var categories = calendar.categories.GetCategoriesList();
            int catId1 = categories[0].Id;
            int catId2 = categories[1].Id;
            calendar.events.Add(new DateTime(2025, 5, 1), catId1, 60, "Before");
            var view = new FakeCalendarWindowView();
            var presenter = new CalendarWindowPresenter(view, calendar);
            int eventId = calendar.events.GetEventsList()[0].Id;

            // Act
            presenter.UpdateEvent(eventId, new DateTime(2025, 5, 1), 60, "Before", catId2);

            // Assert
            Assert.Contains(view.LastLoadedItems, item => item.CategoryID == catId2);
            Helper.Cleanup(db);
        }


        [Fact]
        public void UpdateEvent_MultipleEvents_OnlyModifiedEventChanges()
        {
            // Arrange
            var (calendar, db) = Helper.CreateTempCalendar(new[]
            {
                (new DateTime(2025, 5, 1), 60.0, DefaultCategoryId, "Event One"),
                (new DateTime(2025, 5, 2), 30.0, DefaultCategoryId, "Event Two")
            });
            var view = new FakeCalendarWindowView();
            var presenter = new CalendarWindowPresenter(view, calendar);
            int eventOneId = calendar.events.GetEventsList()[0].Id;

            // Act
            presenter.UpdateEvent(eventOneId, new DateTime(2025, 5, 1), 60, "Event One Updated", DefaultCategoryId);

            // Assert
            Assert.Contains(view.LastLoadedItems, item => item.ShortDescription == "Event Two");
            Helper.Cleanup(db);
        }
    }
}
