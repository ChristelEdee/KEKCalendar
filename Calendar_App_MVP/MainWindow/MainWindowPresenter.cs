using Calendar;
using Calendar_App_MVP.EventCreation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calendar_App_MVP
{

    class MainWindowPresenter
    {
        private readonly MainWindowViewInterface view;
        private HomeCalendar? hc;

        public string databasePath = "";

        public MainWindowPresenter(MainWindowViewInterface v)
        {
            view = v;
        }

        /// <summary>
        /// Handles the loading up of an existant calendar.
        /// </summary>
        /// <param name="folderName">The provided folder name.</param>
        /// <param name="databaseName">The provided file name.</param>
        public void LoadExistantCalendar(string folderName, string databaseName)
        {
            string database = $"{folderName}\\{databaseName}.db";

            if (File.Exists(database))
            {
                hc = new HomeCalendar(database, false);
                databasePath = database;
                view.OpenEventsWindow();
            }
            else
                view.ShowError("File does not exist!");

        }

        /// <summary>
        /// Handles the creation of a new calendar.
        /// </summary>
        /// <param name="folderName">The provided folder name.</param>
        /// <param name="databaseName">The provided file name.</param>
        public void CreateNewCalendar(string folderName, string databaseName)
        {
            //Creating the provided folder if it doesn't exist:
            if (!Directory.Exists(folderName))
                Directory.CreateDirectory(folderName);

            string database = $"{folderName}\\{databaseName}.db";
            hc = new HomeCalendar(database, true);
        }

        public EventCreationPresenter CreateEventsPresenter(EventCreationViewInterface view)
        {
            return new EventCreationPresenter(view, hc);
        }

        public CategoryWindowPresenter CreateCategoryPresenter(CategoryWindowViewInterface view)
        {
            return new CategoryWindowPresenter(view, hc);
        }
    }
}
