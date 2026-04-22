using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Calendar;


namespace Calendar_App_MVP.EventCreation
{
    class EventCreationPresenter
    {
        private readonly EventCreationViewInterface _view;
        private HomeCalendar _calendar;

        public EventCreationPresenter(EventCreationViewInterface view, HomeCalendar calendar)
        {
            _view = view;
            _calendar = calendar;
        }
        private int id = 

        public void AddEvent(int id, DateTime startDateTime, Double durationInMinutes, String details, int category)
        {
            if (id == null)
            {
                _view.ShowError(
            }
        }
    }
}
