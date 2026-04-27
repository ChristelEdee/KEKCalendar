using Calendar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calendar_App_MVP
{
    internal interface EventCreationViewInterface
    {
        void ShowError(string message);
        void ShowMessage(string message);

        void OpenCategoryWindow();
        void LoadCategories(List<Category> categories);
    }
}
