using Calendar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calendar_App_MVP
{

    internal class MainWindowPresenter
    {
        private readonly MainWindowViewInterface view;

        public MainWindowPresenter(MainWindowViewInterface v)
        {
            view = v;
        }


    }
}
