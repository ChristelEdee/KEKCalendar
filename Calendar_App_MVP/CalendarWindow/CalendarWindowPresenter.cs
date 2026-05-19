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

        /// <summary>
        /// Gets a list of all the categories in the app.
        /// </summary>
        public void LoadCategories()
        {
            List<Category> categories = _calendar.categories.GetCategoriesList();
            _view.LoadCategories(categories);
        }

        /// <summary>
        /// Gets a list of all the items in the user's calendar.
        /// </summary>
        /// <param name="start">A possible starting date for filtering.</param>
        /// <param name="end">A possible ending date for filtering.</param>
        /// <param name="filterByCategory">True if the user wants to filter the calendar by category, flase otherwise. </param>
        /// <param name="categoryId">The ID of the category the user wants to filter the calendar with.</param>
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

        /// <summary>
        /// Closes the current window to open the category window.
        /// </summary>
        public void OpenCategoryWindow()
        {
            _view.OpenCategoryWindow();
        }

        /// <summary>
        /// Closes the current window to open the events window.
        /// </summary>
        public void OpenEventCreation()
        {
            _view.OpenEventCreation();
        }


        /// <summary>
        /// Filters calendar items to only those starting within the given month of the current year.
        /// Results are sorted by date (earliest first)
        /// </summary>
        /// <param name="monthName"> Month name matching the ComboBox item </param>
        public void FilterByMonth(string monthName)
        {
            int monthNumber;
            try
            {
                monthNumber = DateTime.ParseExact(monthName, "MMMM",
                    System.Globalization.CultureInfo.InvariantCulture).Month;
            }
            catch
            {
                _view.ShowError("Please select a valid month.");
                return;
            }

            int year = DateTime.Now.Year;
            DateTime start = new DateTime(year, monthNumber, 1);
            DateTime end = start.AddMonths(1).AddSeconds(-1);

            LoadItems(start, end);
        }


        /// <summary>
        /// Deletes an event from the calendar.
        /// </summary>
        /// <param name="eventId">The ID of the event to be deleted.</param>
        public void DeleteEvent(int eventId)
        {
            try
            {
                _calendar.events.Delete(eventId);
                LoadItems();
            }
            catch (Exception)
            {
                _view.ShowError("Event could not be deleted.");
            }
        }


        public void LoadItemsByMonth(DateTime? start = null, DateTime? end = null, bool filterByCategory = false, int categoryId = 0)
        {
            try
            {
                List<CalendarItemsByMonth> items = _calendar.GetCalendarItemsByMonth(start, end, filterByCategory, categoryId);
                _view.LoadItemsByMonths(items);
            }
            catch (Exception ex)
            {
                _view.ShowError($"Failed to load calendar items by month: {ex.Message}");
            }
        }

        public void OpenUpdateEventWindow(CalendarItem item)
        {
            _view.OpenUpdateEventWindow(item);
        }

    }
}
