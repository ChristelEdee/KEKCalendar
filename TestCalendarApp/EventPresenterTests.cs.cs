using Calendar;
using Calendar_App_MVP;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestCalendarApp
{
    [Collection("Sequential")]
    public class EventPresenterTests
    {


        [Fact]
        public void AddEvent_InvalidDate_ShowsError()
        {
            // Arrange
            string folder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\..\\"));
            string goodDB = $"{folder}\\TestEventsDB.db";
            string messyDB = $"{folder}\\messyEvents.db";

            File.Copy(goodDB, messyDB, true);
            Database.existingDatabase(messyDB);
            var calendar = new HomeCalendar(messyDB, false);
            var view = new FakeEventView();
            var presenter = new EventCreationPresenter(view, calendar);

            // Act
            presenter.AddEvent("date", "22", "Cool event", 1);
            // Assert
            Assert.Equal("Invalid start date and time format.", view.LastError);
        }

        [Fact]
        public void AddEvent_InvalidDuration_ShowsError()
        {
            // Arrange
            string folder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\..\\"));
            string goodDB = $"{folder}\\TestEventsDB.db";
            string messyDB = $"{folder}\\messyEvents.db";

            File.Copy(goodDB, messyDB, true);
            Database.existingDatabase(messyDB);
            var calendar = new HomeCalendar(messyDB, false);
            var view = new FakeEventView();
            var presenter = new EventCreationPresenter(view, calendar);

            // Act
            presenter.AddEvent("2022-02-02", "duration", "Cool event", 1);
            // Assert
            Assert.Equal("Duration must be a valid number.", view.LastError);
        }

        [Fact]
        public void AddEvent_ZeroDuration_ShowsError()
        {
            // Arrange
            string folder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\..\\"));
            string goodDB = $"{folder}\\TestEventsDB.db";
            string messyDB = $"{folder}\\messyEvents.db";

            File.Copy(goodDB, messyDB, true);
            Database.existingDatabase(messyDB);
            var calendar = new HomeCalendar(messyDB, false);
            var view = new FakeEventView();
            var presenter = new EventCreationPresenter(view, calendar);

            // Act
            presenter.AddEvent("2022-02-02", "0", "Cool event", 1);
            // Assert
            Assert.Equal("Duration must be a positive number.", view.LastError);
        }

        [Fact]
        public void AddEvent_NegativeDuration_ShowsError()
        {
            // Arrange
            string folder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\..\\"));
            string goodDB = $"{folder}\\TestEventsDB.db";
            string messyDB = $"{folder}\\messyEvents.db";

            File.Copy(goodDB, messyDB, true);
            Database.existingDatabase(messyDB);
            var calendar = new HomeCalendar(messyDB, false);
            var view = new FakeEventView();
            var presenter = new EventCreationPresenter(view, calendar);

            // Act
            presenter.AddEvent("2022-02-02", "-22", "Cool event", 1);
            // Assert
            Assert.Equal("Duration must be a positive number.", view.LastError);
        }

        [Fact]
        public void AddEvent_NegativeCategory_ShowsError()
        {
            // Arrange
            string folder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\..\\"));
            string goodDB = $"{folder}\\TestEventsDB.db";
            string messyDB = $"{folder}\\messyEvents.db";

            File.Copy(goodDB, messyDB, true);
            Database.existingDatabase(messyDB);
            var calendar = new HomeCalendar(messyDB, false);
            var view = new FakeEventView();
            var presenter = new EventCreationPresenter(view, calendar);

            // Act
            presenter.AddEvent("2022-02-02", "22", "Cool event", -1);
            // Assert
            Assert.Equal("Category must be a non-negative integer.", view.LastError);
        }

        [Fact]
        public void AddEvent_EmptyDetails_ShowsError()
        {
            // Arrange
            string folder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\..\\"));
            string goodDB = $"{folder}\\TestEventsDB.db";
            string messyDB = $"{folder}\\messyEvents.db";

            File.Copy(goodDB, messyDB, true);
            Database.existingDatabase(messyDB);
            var calendar = new HomeCalendar(messyDB, false);
            var view = new FakeEventView();
            var presenter = new EventCreationPresenter(view, calendar);

            // Act
            presenter.AddEvent("2022-02-02", "22", "", 1);
            // Assert
            Assert.Equal("Details must be filled out.", view.LastError);
        }

        [Fact]
        public void AddEvent_WhitespaceDetails_ShowsError()
        {
            // Arrange
            string folder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\..\\"));
            string goodDB = $"{folder}\\TestEventsDB.db";
            string messyDB = $"{folder}\\messyEvents.db";

            File.Copy(goodDB, messyDB, true);
            Database.existingDatabase(messyDB);
            var calendar = new HomeCalendar(messyDB, false);
            var view = new FakeEventView();
            var presenter = new EventCreationPresenter(view, calendar);

            // Act
            presenter.AddEvent("2022-02-02", "22", "    ", 1);
            // Assert
            Assert.Equal("Details must be filled out.", view.LastError);
        }

        [Fact]
        public void AddEvent_InvalidCategory_ShowsError()
        {
            // Arrange
            string folder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\..\\"));
            string goodDB = $"{folder}\\TestEventsDB.db";
            string messyDB = $"{folder}\\messyEvents.db";

            File.Copy(goodDB, messyDB, true);
            Database.existingDatabase(messyDB);
            var calendar = new HomeCalendar(messyDB, false);
            var view = new FakeEventView();
            var presenter = new EventCreationPresenter(view, calendar);

            // Act
            presenter.AddEvent("2022-02-02", "22", "Cool event", 999);
            // Assert
            Assert.StartsWith("Failed to add event:", view.LastError);
        }
        [Fact]
        public void AddEvent_ValidInput_ShowsSuccess()
        {
            // Arrange
            string folder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\..\\"));
            string goodDB = $"{folder}\\TestEventsDB.db";
            string messyDB = $"{folder}\\messyEvents.db";

            File.Copy(goodDB, messyDB, true);
            Database.existingDatabase(messyDB);
            var calendar = new HomeCalendar(messyDB, false);
            var view = new FakeEventView();
            var presenter = new EventCreationPresenter(view, calendar);

            // Act
            presenter.AddEvent("2022-02-02", "22", "Cool event", 7);
            // Assert
            Assert.Equal("Event added successfully.", view.LastMessage);
        }
        [Fact]
        public void AddEvent_ValidInput_EventInCalendar()
        {
            // Arrange
            string folder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\..\\"));
            string goodDB = $"{folder}\\TestEventsDB.db";
            string messyDB = $"{folder}\\messyEvents.db";

            File.Copy(goodDB, messyDB, true);
            Database.existingDatabase(messyDB);
            var calendar = new HomeCalendar(messyDB, false);
            var view = new FakeEventView();
            var presenter = new EventCreationPresenter(view, calendar);

            // Act
            presenter.AddEvent("2022-02-02", "22", "Cool event", 1);
            // Assert
            var events = calendar.events.GetEventsList();
            Assert.Single(events);
            Assert.Equal("Cool event", events[0].Details);
        }
        [Fact]
        public void OpenCategoryWindow_OpensWindow()
        {
            // Arrange
            string folder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\..\\"));
            string goodDB = $"{folder}\\TestEventsDB.db";
            string messyDB = $"{folder}\\messyEvents.db";

            File.Copy(goodDB, messyDB, true);
            Database.existingDatabase(messyDB);
            var calendar = new HomeCalendar(messyDB, false);
            var view = new FakeEventView();
            var presenter = new EventCreationPresenter(view, calendar);

            // Act
            presenter.OpenCategoryWindow();

            // Assert
            Assert.True(view.CategoryWindowOpened);
        }

        [Fact]
        public void OpenCalendarWindow_OpensWindow()
        {
            // Arrange
            string folder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\..\\"));
            string goodDB = $"{folder}\\TestEventsDB.db";
            string messyDB = $"{folder}\\messyEvents.db";

            File.Copy(goodDB, messyDB, true);
            Database.existingDatabase(messyDB);
            var calendar = new HomeCalendar(messyDB, false);
            var view = new FakeEventView();
            var presenter = new EventCreationPresenter(view, calendar);

            // Act
            presenter.OpenCalendarWindow();

            // Assert
            Assert.True(view.CalendarWindowOpened);
        }

        [Fact]
        public void LoadCategories_DefaultDB_ListIsNotEmpty()
        {
            // Arrange
            string folder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\..\\"));
            string goodDB = $"{folder}\\TestEventsDB.db";
            string messyDB = $"{folder}\\messyEvents.db";

            File.Copy(goodDB, messyDB, true);
            Database.existingDatabase(messyDB);
            var calendar = new HomeCalendar(messyDB, false);
            var view = new FakeEventView();
            var presenter = new EventCreationPresenter(view, calendar);

            // Act
            presenter.LoadCategories();

            // Assert
            Assert.True(view.LoadedCategories.Count > 0);
        }
    }
}
