using Calendar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;


namespace Calendar_App_MVP
{
    public class EventCreationPresenter
    {
        private readonly EventCreationViewInterface _view;
        private HomeCalendar _calendar;

        public EventCreationPresenter(EventCreationViewInterface view, HomeCalendar calendar)
        {
            _view = view;
            _calendar = calendar;
        }

        public void AddEvent(string startDateTimeInput, string durationInMinutesString, string details, int category)
        {
            if (!DateTime.TryParse(startDateTimeInput, out DateTime startDateTime))
                _view.ShowError("Invalid start date and time format.");
            if (!double.TryParse(durationInMinutesString,out double durationInMinutes))
                _view.ShowError("Duration must be a valid number.");
            else if (durationInMinutes <= 0)
                _view.ShowError("Duration must be a positive number.");
            else if (category < 0)
                _view.ShowError("Category must be a non-negative integer.");
            else if (string.IsNullOrWhiteSpace(details))
                _view.ShowError("Details must be filled out.");
            else
            try
            {
               
                _calendar.events.Add(startDateTime, category, durationInMinutes, details);
                _view.ShowMessage("Event added successfully.");
            }
            catch (Exception ex)
            {
                _view.ShowError($"Failed to add event: {ex.Message}");
            }
        }

        public void OpenCategoryWindow()
        {
            _view.OpenCategoryWindow();
        }
        public void OpenCalendarWindow()
        {
            _view.OpenCalendarWindow();
        }
        public void LoadCategories()
        {
            List<Category> categories = _calendar.categories.GetCategoriesList();
            _view.LoadCategories(categories);
        }
    }
}
