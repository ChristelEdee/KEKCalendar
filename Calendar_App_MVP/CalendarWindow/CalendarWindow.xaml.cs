using CalendarItem = Calendar.CalendarItem;
using Calendar;
using System;
using System.Collections.Generic;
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
using Calendar_App_MVP.CalendarWindow;

namespace Calendar_App_MVP
{
    /// <summary>
    /// Interaction logic for CalendarWindow.xaml
    /// </summary>
    partial class CalendarWindow : Window, ICalendarWindowPresenter
    {
        private readonly CalendarWindowPresenter _presenter;
        private readonly MainWindowPresenter _mainPresenter;
        private bool _isMonthView = false;

        public CalendarWindow(MainWindowPresenter presenter)
        {
            InitializeComponent();
            _mainPresenter = presenter;
            _presenter = presenter.CreateCalendarWindowPresenter(this);

            _presenter.LoadItems();
            _presenter.LoadCategories();

            //Handling the color theming
            backgroundGradient.GradientStops[1].Color = ColorThemeManager.backgroundColor;

            foreach(Button btn in navigationBtnsStack.Children)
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
            _isMonthView = false;
            ShowCalendarItemColumns();
            ItemsGrid.ItemsSource = items;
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
            ApplyCurrentFilter();
        }

        private void MenuItem_Modify_Clicked(object sender, RoutedEventArgs e)
        {
            OpenModifyForSelected();
        }

        private void MenuItem_Delete_Clicked(object sender, RoutedEventArgs e)
        {
            if (_isMonthView)
            {
                MessageBox.Show("Switch to the default view to delete individual events.", "Not available", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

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

        public void LoadItemsByMonths(List<CalendarItemsByMonth> entries)
        {
            _isMonthView = true;
            ShowMonthSummaryColumns();
            ItemsGrid.ItemsSource = entries;
        }

        public void OpenUpdateDialog(CalendarItem item)
        {
            var dialog = new Calendar_App_MVP.CalendarWindow.UpdateEventWindow(item, _presenter, _mainPresenter);
            dialog.Owner = this;
            if (dialog.ShowDialog() == true)
                _presenter.LoadItems();
        }

        public class CalendarItemsByMonth
        {
            public string Month { get; set; }
            public int TotalBusyTime { get; set; }
        }

        public void OpenUpdateEventWindow(CalendarItem item)
        {
            int eventId = item.EventID;

            var updateWindow = new Calendar_App_MVP.CalendarWindow.UpdateEventWindow(_mainPresenter, item) { Owner = this };
            bool? result = updateWindow.ShowDialog();

            if (result == true)
            {
                ApplyCurrentFilter();

                foreach (var gridItem in ItemsGrid.Items)
                {
                    if (gridItem is CalendarItem ci && ci.EventID == eventId)
                    {
                        ItemsGrid.SelectedItem = ci;
                        ItemsGrid.ScrollIntoView(ci);
                        ItemsGrid.Focus();
                        break;
                    }
                }
            }
        }

        private void ApplyCurrentFilter()
        {
            DateTime? start = startDateInput.SelectedDate;
            DateTime? end = endDateInput.SelectedDate;
            bool filterByCategory = categoryFilterCheckBox.IsChecked == true;
            int categoryId = filterByCategory && categoryCmBox.SelectedValue != null
                ? (int)categoryCmBox.SelectedValue
                : 0;

            if (monthSummaryCheckBox.IsChecked == true)
                _presenter.LoadItemsByMonth(start, end, filterByCategory, categoryId);
            else
                _presenter.LoadItems(start, end, filterByCategory, categoryId);
        }

        private void ShowCalendarItemColumns()
        {
            ItemsGrid.Columns.Clear();
            ItemsGrid.Columns.Add(new DataGridTextColumn { Header = "Event", Binding = new System.Windows.Data.Binding("ShortDescription"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
            ItemsGrid.Columns.Add(new DataGridTextColumn { Header = "Date", Binding = new System.Windows.Data.Binding("StartDateTime") { StringFormat = "d" }, Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
            ItemsGrid.Columns.Add(new DataGridTextColumn { Header = "Time", Binding = new System.Windows.Data.Binding("StartDateTime") { StringFormat = "t" }, Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
            ItemsGrid.Columns.Add(new DataGridTextColumn { Header = "Duration", Binding = new System.Windows.Data.Binding("DurationInMinutes"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
            ItemsGrid.Columns.Add(new DataGridTextColumn { Header = "Category", Binding = new System.Windows.Data.Binding("Category"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
            ItemsGrid.Columns.Add(new DataGridTextColumn { Header = "Busy Time", Binding = new System.Windows.Data.Binding("BusyTime"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
        }

        private void ShowMonthSummaryColumns()
        {
            ItemsGrid.Columns.Clear();
            ItemsGrid.Columns.Add(new DataGridTextColumn { Header = "Month", Binding = new System.Windows.Data.Binding("Month"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
            ItemsGrid.Columns.Add(new DataGridTextColumn { Header = "Total Events", Binding = new System.Windows.Data.Binding("Items.Count"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
            ItemsGrid.Columns.Add(new DataGridTextColumn { Header = "Total Busy Time", Binding = new System.Windows.Data.Binding("TotalBusyTime"), Width = new DataGridLength(2, DataGridLengthUnitType.Star) });
        }

        private void ItemsGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var dep = (DependencyObject)e.OriginalSource;
            while (dep != null && !(dep is DataGridRow))
                dep = VisualTreeHelper.GetParent(dep);

            if (dep is DataGridRow)
                OpenModifyForSelected();
        }

        private void OpenModifyForSelected()
        {
            if (_isMonthView)
            {
                MessageBox.Show("Switch to the standard view to edit individual events.", "Month Summary View", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var selected = ItemsGrid.SelectedItem as CalendarItem;
            if (selected != null)
                _presenter.OpenUpdateEventWindow(selected);
        }
    }
}
