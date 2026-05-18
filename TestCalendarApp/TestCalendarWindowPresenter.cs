using Calendar;
using Calendar_App_MVP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestCalendarApp
{
    public class TestCalendarWindowPresenter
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

    }
}
