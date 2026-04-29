using Calendar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calendar_App_MVP
{
    public interface MainWindowViewInterface
    {
        void ShowError(string msg);

        void OpenEventsWindow();

        void DisplaySuccessfullImportMessage(string msg);

        void DisplaySuccessfullCreationMessage(string msg);
    }
}
