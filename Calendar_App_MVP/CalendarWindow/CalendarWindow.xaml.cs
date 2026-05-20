using Calendar;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Calendar_App_MVP
{
    /// <summary>
    /// Interaction logic for CalendarWindow.xaml
    /// </summary>
    partial class CalendarWindow : Window, ICalendarWindowPresenter
    {
        private readonly CalendarWindowPresenter _presenter;
        private readonly MainWindowPresenter _mainPresenter;

        public CalendarWindow(MainWindowPresenter presenter)
        {
            InitializeComponent();
            _mainPresenter = presenter;
            _presenter = presenter.CreateCalendarWindowPresenter(this);

            _presenter.LoadItems();
            _presenter.LoadCategories();

            //Handling the color theming
            backgroundGradient.GradientStops[1].Color = ColorThemeManager.backgroundColor;

            ItemsGrid.HorizontalGridLinesBrush = ColorThemeManager.textColor;
            ItemsGrid.VerticalGridLinesBrush = ColorThemeManager.textColor;

            MonthSummaryGrid.VerticalGridLinesBrush = ColorThemeManager.textColor;
            MonthSummaryGrid.HorizontalGridLinesBrush = ColorThemeManager.textColor;

            foreach (Button btn in navigationBtnsStack.Children)
            {
                btn.Background = ColorThemeManager.btnColor;
                btn.BorderBrush = ColorThemeManager.textColor;
            }

            applyBtn.Background = ColorThemeManager.btnColor;
            cancelBtn.Background = ColorThemeManager.btnColor;
        }

        /// <summary>
        /// Loads the items in the user's calendar into the data grid.
        /// </summary>
        /// <param name="items">A list of calendar items.</param>
        public void LoadItems(List<Calendar.CalendarItem> items)
        {
            MonthSummaryGrid.Visibility = Visibility.Collapsed;
            CategorySummaryGrid.Visibility = Visibility.Collapsed;
            MonthCategorySummaryGrid.Visibility = Visibility.Collapsed;
            ItemsGrid.Visibility = Visibility.Visible;
            ItemsGrid.ItemsSource = items;
        }

        public void LoadMonthItems(List<CalendarItemsByMonth> monthItems)
        {
            ItemsGrid.Visibility = Visibility.Collapsed;
            CategorySummaryGrid.Visibility = Visibility.Collapsed;
            MonthCategorySummaryGrid.Visibility = Visibility.Collapsed;
            MonthSummaryGrid.Visibility = Visibility.Visible;
            MonthSummaryGrid.ItemsSource = monthItems;
        }

        public void LoadCategoryItems(List<CalendarItemsByCategory> categoryItems)
        {
            ItemsGrid.Visibility = Visibility.Collapsed;
            MonthSummaryGrid.Visibility = Visibility.Collapsed;
            MonthCategorySummaryGrid.Visibility = Visibility.Collapsed;
            CategorySummaryGrid.Visibility = Visibility.Visible;
            CategorySummaryGrid.ItemsSource = categoryItems;
        }

        public void LoadMonthAndCategoryItems(List<Dictionary<string, object>> items)
        {
            ItemsGrid.Visibility = Visibility.Collapsed;
            MonthSummaryGrid.Visibility = Visibility.Collapsed;
            CategorySummaryGrid.Visibility = Visibility.Collapsed;
            MonthCategorySummaryGrid.Visibility = Visibility.Visible;

            DataTable table = new DataTable();

            // getting the all the keys
            List<string> allKeys = new List<string>();
            foreach (Dictionary<string, object> record in items)
            {
                foreach (string key in record.Keys)
                {
                    if (!key.StartsWith("items:") && !allKeys.Contains(key))
                        allKeys.Add(key);
                }
            }

            allKeys.Remove("TotalBusyTime");
            allKeys.Add("TotalBusyTime");

            foreach (string key in allKeys)
                table.Columns.Add(key, typeof(object));

            // filling the rows
            foreach (Dictionary<string, object> record in items)
            {
                DataRow row = table.NewRow();
                foreach (string key in allKeys)
                {
                    if (record.ContainsKey(key))
                        row[key] = record[key];
                }
                table.Rows.Add(row);
            }

            MonthCategorySummaryGrid.ItemsSource = table.DefaultView;
        }
        /// <summary>
        /// Populated the categories combobox with all the existant categories in the app.
        /// </summary>
        /// <param name="categories">A list of categories.</param>
        public void LoadCategories(List<Category> categories)
        {
            categoryCmBox.ItemsSource = categories;
            categoryCmBox.DisplayMemberPath = "Description";
            categoryCmBox.SelectedValuePath = "Id";
        }

        /// <summary>
        /// Displays a message box error to the user.
        /// </summary>
        /// <param name="message">An error message to be displayed.</param>
        public void ShowError(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        /// <summary>
        /// Closes the current window and opens the category window.
        /// </summary>
        public void OpenCategoryWindow()
        {
            CategoryWindow categoryWindow = new CategoryWindow(_mainPresenter);
            this.Close();
            categoryWindow.Show();
        }

        /// <summary>
        /// Closes the current window and opens the events window.
        /// </summary>
        public void OpenEventCreation()
        {
            EventCreation eventCreation = new EventCreation(_mainPresenter);
            this.Close();
            eventCreation.Show();
        }

        // ---------------- EVENT HANDLERS --------------------------------
        private void CategoryButton_Click(object sender, RoutedEventArgs e)
        {
            _presenter.OpenCategoryWindow();
        }
        private void EventButton_Click(object sender, RoutedEventArgs e)
        {
            _presenter.OpenEventCreation();
        }


        //---------------- COLOR THEMES MANAGER ----------------------------
        private void blueThemeBtn_Click(object sender, RoutedEventArgs e)
        {
            //"Refreshing" the selected button:
            foreach (Button btn in colorThemesGrid.Children)
            {
                if (btn.BorderBrush != Brushes.Transparent)
                {
                    btn.BorderBrush = Brushes.Transparent;
                    break;
                }
            }

            //Make the clicked button appear selected:
            blueThemeBtn.BorderBrush = Brushes.White;

            //Changing main background color:
            backgroundGradient.GradientStops[1].Color = Colors.CornflowerBlue;

            ItemsGrid.HorizontalGridLinesBrush = Brushes.DarkBlue;
            ItemsGrid.VerticalGridLinesBrush = Brushes.DarkBlue;

            MonthSummaryGrid.VerticalGridLinesBrush = Brushes.DarkBlue;
            MonthSummaryGrid.HorizontalGridLinesBrush = Brushes.DarkBlue;


            //Changing button styles:
            foreach (Button btn in navigationBtnsStack.Children)
            {
                btn.Background = Brushes.CornflowerBlue;
                btn.BorderBrush = Brushes.DarkBlue;
            }

            applyBtn.Background = Brushes.CornflowerBlue;
            cancelBtn.Background = Brushes.CornflowerBlue;



            //Updating fields:
            ColorThemeManager.backgroundColor = Colors.CornflowerBlue;
            ColorThemeManager.textColor = Brushes.DarkBlue;
            ColorThemeManager.btnColor = Brushes.CornflowerBlue;
        }

        private void greenThemeBtn_Click(object sender, RoutedEventArgs e)
        {
            //"Refreshing" the selected button:
            foreach (Button btn in colorThemesGrid.Children)
            {
                if (btn.BorderBrush != Brushes.Transparent)
                {
                    btn.BorderBrush = Brushes.Transparent;
                    break;
                }
            }

            //Make the clicked button appear selected:
            greenThemeBtn.BorderBrush = Brushes.White;

            //Changing main background color:
            backgroundGradient.GradientStops[1].Color = Colors.Green;

            ItemsGrid.HorizontalGridLinesBrush = Brushes.DarkGreen;
            ItemsGrid.VerticalGridLinesBrush = Brushes.DarkGreen;

            MonthSummaryGrid.VerticalGridLinesBrush = Brushes.DarkGreen;
            MonthSummaryGrid.HorizontalGridLinesBrush = Brushes.DarkGreen;

            //Changing button styles:
            foreach (Button btn in navigationBtnsStack.Children)
            {
                btn.Background = Brushes.Green;
                btn.BorderBrush = Brushes.DarkGreen;
            }

            applyBtn.Background = Brushes.Green;
            cancelBtn.Background = Brushes.Green;


            //Updating fields:
            ColorThemeManager.backgroundColor = Colors.Green;
            ColorThemeManager.textColor = Brushes.DarkGreen;
            ColorThemeManager.btnColor = Brushes.Green;
        }

        private void purpleThemeBtn_Click(object sender, RoutedEventArgs e)
        {
            //"Refreshing" the selected button:
            foreach (Button btn in colorThemesGrid.Children)
            {
                if (btn.BorderBrush != Brushes.Transparent)
                {
                    btn.BorderBrush = Brushes.Transparent;
                    break;
                }
            }

            //Make the clicked button appear selected:
            purpleThemeBtn.BorderBrush = Brushes.White;

            //Changing main background color:
            backgroundGradient.GradientStops[1].Color = Colors.BlueViolet;

            ItemsGrid.HorizontalGridLinesBrush = Brushes.DarkOrchid;
            ItemsGrid.VerticalGridLinesBrush = Brushes.DarkOrchid;

            MonthSummaryGrid.VerticalGridLinesBrush = Brushes.DarkOrchid;
            MonthSummaryGrid.HorizontalGridLinesBrush = Brushes.DarkOrchid;

            //Changing button styles:
            foreach (Button btn in navigationBtnsStack.Children)
            {
                btn.Background = Brushes.BlueViolet;
                btn.BorderBrush = Brushes.DarkOrchid;
            }

            applyBtn.Background = Brushes.DarkOrchid;
            cancelBtn.Background = Brushes.DarkOrchid;



            //Updating fields:
            ColorThemeManager.backgroundColor = Colors.BlueViolet;
            ColorThemeManager.textColor = Brushes.DarkOrchid;
            ColorThemeManager.btnColor = Brushes.BlueViolet;
        }

        private void redThemeBtn_Click(object sender, RoutedEventArgs e)
        {
            //"Refreshing" the selected button:
            foreach (Button btn in colorThemesGrid.Children)
            {
                if (btn.BorderBrush != Brushes.Transparent)
                {
                    btn.BorderBrush = Brushes.Transparent;
                    break;
                }
            }

            //Make the clicked button appear selected:
            redThemeBtn.BorderBrush = Brushes.White;

            //Changing main background color:
            backgroundGradient.GradientStops[1].Color = Colors.IndianRed;

            ItemsGrid.HorizontalGridLinesBrush = Brushes.DarkRed;
            ItemsGrid.VerticalGridLinesBrush = Brushes.DarkRed;

            MonthSummaryGrid.VerticalGridLinesBrush = Brushes.DarkRed;
            MonthSummaryGrid.HorizontalGridLinesBrush = Brushes.DarkRed;

            //Changing button styles:
            foreach (Button btn in navigationBtnsStack.Children)
            {
                btn.Background = Brushes.Red;
                btn.BorderBrush = Brushes.DarkRed;
            }

            applyBtn.Background = Brushes.Red;
            cancelBtn.Background = Brushes.Red;



            //Updating fields:
            ColorThemeManager.backgroundColor = Colors.IndianRed;
            ColorThemeManager.textColor = Brushes.DarkRed;
            ColorThemeManager.btnColor = Brushes.Red;
        }


        //---------------- FILTERING AND MENU ITEMS ---------------------------
        private void cancelBtn_Click(object sender, RoutedEventArgs e)
        {
            startDateInput.SelectedDate = null;
            endDateInput.SelectedDate = null;
            monthSummaryCheckBox.IsChecked = false;
            categorySummaryCheckbox.IsChecked = false;
            categoryFilterCheckBox.IsChecked = false;
            categoryCmBox.SelectedIndex = -1;

            _presenter.LoadItems();
        }

        private void applyBtn_Click(object sender, RoutedEventArgs e)
        {
            DateTime? start = startDateInput.SelectedDate;
            DateTime? end = endDateInput.SelectedDate;
            bool filterByCategory = categoryFilterCheckBox.IsChecked == true;

            int categoryId = filterByCategory && categoryCmBox.SelectedValue != null
                ? (int)categoryCmBox.SelectedValue
                : 0;

            if (monthSummaryCheckBox.IsChecked == true && categorySummaryCheckbox.IsChecked == true)
                _presenter.LoadItemsByMonthAndCategory(start, end, filterByCategory, categoryId);
            else if (monthSummaryCheckBox.IsChecked == true)
            {
                _presenter.LoadItemsByMonth(start, end, filterByCategory, categoryId);
            }
            else if (categorySummaryCheckbox.IsChecked == true)
            {
                _presenter.LoadItemsByCategory(start, end, filterByCategory, categoryId);
            }
            else
            {
                _presenter.LoadItems(start, end, filterByCategory, categoryId);
            }
        }

        private void MenuItem_Modify_Clicked(object sender, RoutedEventArgs e)
        {
            var selected = ItemsGrid.SelectedItem as Calendar.CalendarItem;
            if (selected != null)
                ShowEditWindow(selected);
        }

        private void MenuItem_Delete_Clicked(object sender, RoutedEventArgs e)
        {
            var selected = ItemsGrid.SelectedItem as Calendar.CalendarItem;
      
            if (selected != null)
            {
                MessageBoxResult result = MessageBox.Show($"Are you sure you want to delete the following event: '{selected.ShortDescription}'? This action cannot be undone.", "Delete event", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                int index = ItemsGrid.SelectedIndex;

                if (result == MessageBoxResult.Yes)
                {
                    _presenter.DeleteEvent(selected.EventID);


                    //Selecting the next row:
                    if (ItemsGrid.Items.Count > 0)
                    {
                        if (index >= ItemsGrid.Items.Count)
                            index = ItemsGrid.Items.Count - 1;

                        var nextItem = ItemsGrid.Items[index];

                        ItemsGrid.SelectedItem = nextItem;
                        ItemsGrid.Focus();
                    }
                }
                    
            }
        }

        private void ItemsGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var selected = ItemsGrid.SelectedItem as Calendar.CalendarItem;

            if (selected == null)
                return;

            ShowEditWindow(selected);
        }

        private void ShowEditWindow(Calendar.CalendarItem item)
        {
            var categories = _presenter.GetCategories();
            EditEventWindow editWindow = new EditEventWindow(item, _presenter, categories);
            editWindow.Owner = this;
            editWindow.ShowDialog();
        }

    }
}
