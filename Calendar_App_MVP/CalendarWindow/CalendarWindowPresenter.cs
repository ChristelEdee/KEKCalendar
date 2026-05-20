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
                List<CalendarItemsByMonth> monthItems =
                    _calendar.GetCalendarItemsByMonth(start, end, filterByCategory, categoryId);

                _view.LoadMonthItems(monthItems);
            }
            catch (Exception ex)
            {
                _view.ShowError($"Failed to load monthly summary: {ex.Message}");
            }
        }

        public void LoadItemsByCategory(DateTime? start = null, DateTime? end = null, bool filterByCategory = false, int categoryId = 0)
        {
            try
            {
                List<CalendarItemsByCategory> categoryItems =
                    _calendar.GetCalendarItemsByCategory(start, end, filterByCategory, categoryId);
                _view.LoadCategoryItems(categoryItems);
            }
            catch (Exception ex)
            {
                _view.ShowError($"Failed to load category summary: {ex.Message}");
            }
        }
        public void LoadItemsByMonthAndCategory(DateTime? start = null, DateTime? end = null, bool filterByCategory = false, int categoryId = 0)
        {
            try
            {
                List<Dictionary<string, object>> items =
                    _calendar.GetCalendarDictionaryByCategoryAndMonth(start, end, filterByCategory, categoryId);
                List<Category> allCategories = _calendar.categories.GetCategoriesList();
                _view.LoadMonthAndCategoryItems(items, allCategories);
            }
            catch (Exception ex)
            {
                _view.ShowError($"Failed to load month+category summary: {ex.Message}");
            }
        }

        public void UpdateEvent(int eventId, DateTime startDateTime, double durationInMinutes, string details, int categoryId)
        {
            try
            {
                _calendar.events.UpdateProperties(eventId, startDateTime, categoryId, durationInMinutes, details);
                LoadItems();
            }
            catch (Exception ex)
            {
                _view.ShowError($"Failed to update event: {ex.Message}");
            }
        }

        public List<Category> GetCategories()
        {
            return _calendar.categories.GetCategoriesList();
        }
    }
}
