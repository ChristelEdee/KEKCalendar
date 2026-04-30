using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Calendar;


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

        public void AddEvent(DateTime startDateTime, Double durationInMinutes, String details, int category)
        {
            if (durationInMinutes <= 0)
            {
                _view.ShowError("Duration must be a positive number.");
                return;
            }
            if (category < 0)
            {
                _view.ShowError("Category must be a non-negative integer.");
                return;
            }
            if (string.IsNullOrWhiteSpace(details))
            {
                _view.ShowError("Details must be filled out.");
                return;
            }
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
        public void LoadCategories()
        {
            List<Category> categories = _calendar.categories.GetCategoriesList();
            _view.LoadCategories(categories);
        }
    }
}
