using Calendar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calendar_App_MVP
{
    public interface EventCreationViewInterface
    {
        void ShowError(string message);
        void ShowMessage(string message);

        void OpenCategoryWindow();
        void OpenCalendarWindow();
        void LoadCategories(List<Category> categories);
    }
}
