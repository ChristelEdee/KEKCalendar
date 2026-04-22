using Calendar;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calendar_App_MVP
{

    internal class MainWindowPresenter
    {
        private readonly MainWindowViewInterface view;
        private readonly HomeCalendar? hc;

        public MainWindowPresenter(MainWindowViewInterface v)
        {
            view = v;
        }

        public void LoadExistantCalendar(string folderName, string databaseName)
        {
            string database = $"{folderName}\\{databaseName}.db";

            if (File.Exists(databaseName))
                hc = new HomeCalendar(database, false);
            else
                view.ShowError("File does not exist!");

        }
    }
}
