using Calendar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Calendar_App_MVP;

namespace TestCalendarApp
{
    internal class FakeCategoryView: CategoryWindowViewInterface
    {
        public string LastError { get; private set; }

        public string LastMessage { get; private set; }

        // traclk methods called
        public bool ShowErrorCalled { get; private set; }

        public bool ShowMessageCalled { get; private set; }

        public void ShowError(string msg)
        {

        }

        public void ShowMessage(string msg)
        {

        }

        public void Reset()
        {

        }
    }
}
