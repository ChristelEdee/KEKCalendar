using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Calendar;
using Calendar_App_MVP;

namespace TestCalendarApp
{
    public class FakeEventView : EventCreationViewInterface
    {
        public List<Category> LoadedCategories { get; private set; }
        public bool CategoryWindowOpened { get; private set; }
        public bool CalendarWindowOpened { get; private set; }
        public string LastError { get; private set; }
        public string LastMessage { get; private set; }
        public void LoadCategories(List<Category> categories)
        {
            LoadedCategories = categories;
        }

        public void OpenCategoryWindow()
        {
            CategoryWindowOpened = true;
        }
        public void OpenCalendarWindow()
        {
            CalendarWindowOpened = true;
        }


        public void ShowError(string message)
        {
            LastError = message;
        }  
        
        public void ShowMessage(string message)
        {
            LastMessage = message;
        }
    }
}
