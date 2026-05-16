using Calendar;
using Calendar_App_MVP;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calendar_App_MVP
{

    public class MainWindowPresenter
    {
        private readonly MainWindowViewInterface view;
        private HomeCalendar? hc;

        public MainWindowPresenter(MainWindowViewInterface v)
        {
            view = v;
        }

        /// <summary>
        /// Handles the creation or loading of a Home Calendar.
        /// </summary>
        /// <param name="folderName">The provided folder name.</param>
        /// <param name="databaseName">The provided database file name.</param>
        public void LoadOrCreateCalendar(string folderName, string databaseName)
        {
            if(string.IsNullOrEmpty(folderName) || string.IsNullOrEmpty(databaseName))
            {
                view.ShowError("Please provide a valid folder and file name.");
                return;
            }
                
            try
            {
                string database = $"{folderName}\\{databaseName}.db";

                //If the file exists, we will load the calendar:
                if (File.Exists(database))
                {
                    view.DisplayConfirmationMessage("Calendar has been successfully imported.");
                    hc = new HomeCalendar(database, false);
                }

                //If the file does not exist, we will create a new calendar:
                else
                {
                    if (!Directory.Exists(folderName))
                        Directory.CreateDirectory(folderName);

                    view.DisplayConfirmationMessage("Calendar has been successfully created.");
                    hc = new HomeCalendar(database, true);
                }


                view.OpenEventsWindow();
            }
            catch (Exception ex)
            {

                view.ShowError(ex.Message);
            }
        }

        public EventCreationPresenter CreateEventsPresenter(EventCreationViewInterface view)
        {
            return new EventCreationPresenter(view, hc);
        }

        public CategoryWindowPresenter CreateCategoryPresenter(CategoryWindowViewInterface view)
        {
            return new CategoryWindowPresenter(view, hc);
        }
        public CalendarWindowPresenter CreateCalendarWindowPresenter(ICalendarWindowPresenter view)
        {
            return new CalendarWindowPresenter(view, hc);
        }
    }
}
