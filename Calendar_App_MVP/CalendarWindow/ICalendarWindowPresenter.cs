using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Calendar;

namespace Calendar_App_MVP
{
    public interface ICalendarWindowPresenter
    {
        void LoadItems(List<CalendarItem> entries);
        void LoadCategories(List<Category> categories);
        void ShowError(string message);

        void OpenCategoryWindow();
        void OpenEventCreation();

        void LoadMonthItems(List<CalendarItemsByMonth> monthItems);

        void LoadCategoryItems(List<CalendarItemsByCategory> categoryItems);

        void LoadMonthAndCategoryItems(List<Dictionary<string, object>> items, List<Category> allCategories);
    }
}
