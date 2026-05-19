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
                view.ShowError("You must provide a folder and file name.");
                return;
            }
                
            try
            {
                string downloadsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", "TeamKEKCalendar");

                string calendarFolder = Path.Combine(downloadsPath, folderName);

                string databasePath = $"{calendarFolder}\\{databaseName}.db";

                //If the file exists, we will load the calendar:
                if (File.Exists(databasePath))
                {
                    hc = new HomeCalendar(databasePath, false);
                    view.DisplayConfirmationMessage($"Calendar has been successfully imported.");
                }

                //If the file does not exist, we will create a new calendar:
                else
                {
                    if (!Directory.Exists(calendarFolder))
                        Directory.CreateDirectory(calendarFolder);

                    hc = new HomeCalendar(databasePath, true);
                    view.DisplayConfirmationMessage("Calendar has been successfully created.");
                }

                view.OpenEventsWindow();
            }
            catch (Exception)
            {

                view.ShowError("Folder or/and file name cannot be accepted. Please try again.");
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
