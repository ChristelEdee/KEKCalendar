using Calendar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Calendar_App_MVP
{
    public class CalendarWindowPresenter
    {
        private readonly ICalendarWindowPresenter _view;
        private readonly HomeCalendar _calendar;
    

        public CalendarWindowPresenter(ICalendarWindowPresenter view, HomeCalendar calendar)
        {
            _view = view;
            _calendar = calendar;
        }

        public void LoadCategories()
        {
            List<Category> categories = _calendar.categories.GetCategoriesList();
            _view.LoadCategories(categories);
        }

        public void LoadItems(DateTime? start = null, DateTime? end = null, bool filterByCategory = false, int categoryId = 0)
        {
            try
            { 
                List<CalendarItem> items = _calendar.GetCalendarItems(start, end, filterByCategory, categoryId);
                _view.LoadItems(items);
            }
            catch (Exception ex)
            {
                _view.ShowError($"Failed to load calendar items: {ex.Message}");
            }
        }
        public void OpenCategoryWindow()
        {
            _view.OpenCategoryWindow();
        }
        public void OpenEventCreation()
        {
            _view.OpenEventCreation();
        }


    }
}
