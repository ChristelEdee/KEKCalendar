using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calendar_App_MVP.EventCreation
{
    internal interface EventCreationViewInterface
    {
        void ShowError(string message);
        void ShowMessage(string message);
    }
}
