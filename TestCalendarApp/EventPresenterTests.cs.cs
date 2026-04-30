using Calendar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Calendar_App_MVP;

namespace TestCalendarApp
{
    [Collection("Sequential")]
    public class EventPresenterTests
    {
        private string _dbPath;
        private HomeCalendar _calendar;
        private FakeEventView _view;
        private EventCreationPresenter _presenter;

        public EventPresenterTests()
        {
            _dbPath = Path.GetTempFileName();
            _calendar = new HomeCalendar(_dbPath, newDB: true);
            _view = new FakeEventView();
            _presenter = new EventCreationPresenter(_view, _calendar);
        }


        [Fact]
        public void AddEvent_InvalidDate_ShowsError()
        {
            _presenter.AddEvent("date", "22", "Cool event", 0);
            Assert.Equal("Invalid start date and time format.", _view.LastError);
        }

        [Fact]
        public void AddEvent_InvalidDuration_ShowsError()
        {
            _presenter.AddEvent("2022-02-02", "duration", "Cool event", 0);
            Assert.Equal("Duration must be a valid number.", _view.LastError);
        }

        [Fact]
        public void AddEvent_ZeroDuration_ShowsError()
        {
            _presenter.AddEvent("2022-02-02", "0", "Cool event", 0);
            Assert.Equal("Duration must be a positive number.", _view.LastError);
        }

        [Fact]
        public void AddEvent_NegativeDuration_ShowsError()
        {
            _presenter.AddEvent("2022-02-02", "-22", "Cool event", 0);
            Assert.Equal("Duration must be a positive number.", _view.LastError);
        }

        [Fact]
        public void AddEvent_NegativeCategory_ShowsError()
        {
            _presenter.AddEvent("2022-02-02", "22", "Cool event", -1);
            Assert.Equal("Category must be a non-negative integer.", _view.LastError);
        }

        [Fact]
        public void AddEvent_EmptyDetails_ShowsError()
        {
            _presenter.AddEvent("2022-02-02", "22", "", 0);
            Assert.Equal("Details must be filled out.", _view.LastError);
        }

        [Fact]
        public void AddEvent_WhitespaceDetails_ShowsError()
        {
            _presenter.AddEvent("2022-02-02", "22", "   ", 0);
            Assert.Equal("Details must be filled out.", _view.LastError);
        }

        [Fact]
        public void AddEvent_InvalidCategory_ShowsError()
        {
            _presenter.AddEvent("2022-02-02", "22", "Cool event", 999);
            Assert.StartsWith("Failed to add event:", _view.LastError);
        }
        [Fact]
        public void AddEvent_ValidInput_ShowsSuccess()
        {
            _presenter.AddEvent("2022-02-02", "22", "Cool event", 0);
            Assert.Equal("Event added successfully.", _view.LastMessage);
        }
        [Fact]
        public void AddEvent_ValidInput_EventInCalendar()
        {
            _presenter.AddEvent("2022-02-02 10:00", "60", "Cool event", 0);
            List<Event> events = _calendar.events.GetEventsList();
            Assert.Single(events);
            Assert.Equal("Cool event", events[0].Details);
        }
        [Fact]
        public void OpenCategoryWindow_OpensWindow()
        {
            _presenter.OpenCategoryWindow();
            Assert.True(_view.CategoryWindowOpened);
        }

        [Fact]
        public void LoadCategories_DefaultDB_ListIsNotEmpty()
        {
            _presenter.LoadCategories();
            Assert.True(_view.LoadedCategories.Count > 0);
        }
    }
}
