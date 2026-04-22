using Calendar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Calendar_App_MVP.CategoryWindow
{
    class CategoryWindowPresenter
    {
        private readonly CategoryWindowViewInterface _view;
        private HomeCalendar _hc;

        public CategoryWindowPresenter(CategoryWindowViewInterface view, HomeCalendar hc)
        {
            _view = view;
            _hc = hc;

        }

        /// <summary>
        /// Called by the View when the user clicks "Add Category".
        /// </summary>
        /// <param name="description">Text entered in the CategoryDescription TextBox.</param>
        /// <param name="typeIndex"> 0 based index of the selected ComboBox item.</param>
        public void AddCategory(string description, int typeIndex)
        {
            if (string.IsNullOrWhiteSpace(description))
            {
                _view.ShowError("Please enter a category description.");
            }

            List<Category> categories = _hc.categories.GetCategoriesList();

            bool descIsInvalid = false;

            foreach (Category category in categories)
            {
                if (category.Description == description)
                {
                    descIsInvalid = true;
                    break;
                }
            }

            if (descIsInvalid)
                _view.ShowError($"That category description already exists!");

            Category.CategoryType type;
            switch (typeIndex)
            {
                case 0: type = Category.CategoryType.Event; break;
                case 1: type = Category.CategoryType.AllDayEvent; break;
                case 2: type = Category.CategoryType.Holiday; break;
                case 3: type = Category.CategoryType.Availability; break;
                default:
                    _view.ShowError("Invalid category type selected.");
                    return;
            }

            try
            {
                _hc.categories.Add(description, type);
                _view.ShowMessage($"Category \"{description}\" added successfully.");
            }
            catch (Exception ex)
            {
                _view.ShowError($"Failed to add category: {ex.Message}");
            }
        }
    }
}
