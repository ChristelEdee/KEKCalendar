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

        /// <summary>
        /// Filters calendar items to only those starting within the given month.
        /// Results are sorted by date (earliest first)
        /// </summary>
        /// <param name="monthName"> Month name matching the ComboBox item </param>
        public void FilterByMonth(int month, int? startYear = null, int? endYear = null)
        {
            try
            {
                // Use current year if not specified
                int actualStartYear = startYear ?? DateTime.Now.Year;
                int actualEndYear = endYear ?? DateTime.Now.Year;   

                List<CalendarItem> allItems = _calendar.GetCalendarItems(
                    new DateTime(actualStartYear, 1, 1),
                    new DateTime(actualEndYear, 12, 31, 23, 59, 59),
                    false, 0);

                List<CalendarItem> filtered = allItems
                    .Where(item => item.StartDateTime.Month == month)
                    .ToList();

                _view.LoadItems(filtered);
            }
            catch (Exception ex)
            {
                _view.ShowError($"Failed to load calendar items: {ex.Message}");
            }

        }


    }
}
