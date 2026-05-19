using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Calendar;

namespace Calendar_App_MVP
{
    /// <summary>
    /// Interaction logic for EventCreation.xaml
    /// </summary>
    partial class EventCreation : Window, EventCreationViewInterface
    {
        private readonly EventCreationPresenter _presenter;
        private readonly MainWindowPresenter _mainPresenter;

        internal EventCreation(MainWindowPresenter presenter)
        {
            InitializeComponent();
            PopulateTimeComboBoxes();

            // Handling color theming:
            backgroundGradient.GradientStops[1].Color = ColorThemeManager.backgroundColor;

            navigationBar.Background = ColorThemeManager.btnColor;

            categoryBtn.Background = ColorThemeManager.btnColor;
            categoryBtn.BorderBrush = ColorThemeManager.textColor;

            calendarBtn.Background = ColorThemeManager.btnColor;
            calendarBtn.BorderBrush = ColorThemeManager.textColor;

            shadowEffect.Color = ColorThemeManager.backgroundColor;
            formBackground.Background = ColorThemeManager.btnColor;

            foreach (var child in formGrid.Children)
            {

                if (child is Button btn)
                    btn.Background = ColorThemeManager.textColor;
            }


            _mainPresenter = presenter;
            _presenter = presenter.CreateEventsPresenter(this);
            dateInput.SelectedDate = DateTime.Now;
            hourCB.SelectedItem = "00";
            minuteCB.SelectedItem = "00";
            _presenter.LoadCategories();
        }
        public void ShowError(string message)
        {
            MessageDisplay.Text = message;
            MessageDisplay.Foreground = Brushes.White;
        }
        public void ShowMessage(string message)
        {
            MessageDisplay.Text = message;
            MessageDisplay.Foreground = Brushes.White;
        }

        public void OpenCategoryWindow()
        {
            CategoryWindow categoryWindow = new CategoryWindow(_mainPresenter);
            this.Close();
            categoryWindow.Show();
        }
        public void OpenCalendarWindow()
        {
            CalendarWindow calendarWindow = new CalendarWindow(_mainPresenter);
            this.Close();
            calendarWindow.Show();
        }

        // event handlers
        private void CategoryButton_Click(object sender, RoutedEventArgs e)
        {
            _presenter.OpenCategoryWindow();
        }
        private void CalendarButton_Click(object sender, RoutedEventArgs e)
        {
            _presenter.OpenCalendarWindow();
        }

        private void AddEventButton_Click(object sender, RoutedEventArgs e)
        {

            if (dateInput.SelectedDate == null)
            {
                ShowError("Please select a date."); 
                return;
            }


            string startDateTimeString = $"{dateInput.SelectedDate:yyyy-MM-dd} {hourCB.SelectedItem}:{minuteCB.SelectedItem}";
            string duration = durationInMinutesInput.Text;
            string details = detailsInput.Text;
            if (categorySelect.SelectedValue == null)
            {
                ShowError("Please select a category."); return;
            }
            int category = (int)categorySelect.SelectedValue;
            _presenter.AddEvent(startDateTimeString,duration,details,category);

            RefreshForm();
        }

        private void RefreshForm()
        {
            hourCB.SelectedItem = "00";
            minuteCB.SelectedItem = "00";
            durationInMinutesInput.Text = "";
            detailsInput.Text = "";
        }
        private void CancelEventButton_Click(object sender, RoutedEventArgs e)
        {
            dateInput.SelectedDate = null;
            hourCB.SelectedItem = "00";
            minuteCB.SelectedItem = "00";

            durationInMinutesInput.Text = "";
            detailsInput.Text = "";
            categorySelect.SelectedIndex = -1;

            MessageDisplay.Text = "";
        }

        private void PopulateTimeComboBoxes()
        {
            List<string> hours = new List<string>() 
            { "00", "01", "02", "03", "04", "05", "06", "07", "08", "09", "10", "11", "12", 
              "13", "14", "15", "16", "17", "18", "19", "20", "21", "22", "23"
            };

            List<string> minutes = new List<string>()
            {
                "00", "01", "02", "03", "04", "05", "06", "07", "08", "09",
                "10", "11", "12", "13", "14", "15", "16", "17", "18", "19",
                "20", "21", "22", "23", "24", "25", "26", "27", "28", "29",
                "30", "31", "32", "33", "34", "35", "36", "37", "38", "39",
                "40", "41", "42", "43", "44", "45", "46", "47", "48", "49",
                "50", "51", "52", "53", "54", "55", "56", "57", "58", "59"
            };

            hourCB.ItemsSource = hours;
            minuteCB.ItemsSource = minutes;
        }

        public void LoadCategories(List<Category> categories)
        {
            categorySelect.ItemsSource = categories;
            categorySelect.DisplayMemberPath = "Description";
            categorySelect.SelectedValuePath = "Id";
        }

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


            navigationBar.Background = Brushes.CornflowerBlue;

            //Changing button styles:
            categoryBtn.Background = Brushes.CornflowerBlue;
            categoryBtn.BorderBrush = Brushes.DarkBlue;

            calendarBtn.Background = Brushes.CornflowerBlue;
            calendarBtn.BorderBrush = Brushes.DarkBlue;

            foreach (var child in formGrid.Children)
            {
                if (child is Button btn)
                    btn.Background = Brushes.DarkBlue;
            }

            shadowEffect.Color = Colors.CornflowerBlue;
            formBackground.Background = Brushes.CornflowerBlue;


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

            navigationBar.Background = Brushes.Green;

            //Changing button styles:
            categoryBtn.Background = Brushes.Green;
            categoryBtn.BorderBrush = Brushes.DarkGreen;

            calendarBtn.Background = Brushes.Green;
            calendarBtn.BorderBrush = Brushes.DarkGreen;

            foreach (var child in formGrid.Children)
            {

                if (child is Button btn)
                    btn.Background = Brushes.DarkGreen;
            }

            shadowEffect.Color = Colors.Green;
            formBackground.Background = Brushes.Green;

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

            navigationBar.Background = Brushes.BlueViolet;

            //Changing button styles:
            categoryBtn.Background = Brushes.BlueViolet;
            categoryBtn.BorderBrush = Brushes.DarkOrchid;

            calendarBtn.Background = Brushes.BlueViolet;
            calendarBtn.BorderBrush = Brushes.DarkOrchid;

            foreach (var child in formGrid.Children)
            {
                if (child is Button btn)
                    btn.Background = Brushes.DarkOrchid;
            }

            shadowEffect.Color = Colors.BlueViolet;
            formBackground.Background = Brushes.BlueViolet;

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

            navigationBar.Background = Brushes.Red;

            //Changing button styles:
            categoryBtn.Background = Brushes.Red;
            categoryBtn.BorderBrush = Brushes.DarkRed;

            calendarBtn.Background = Brushes.Red;
            calendarBtn.BorderBrush = Brushes.DarkRed;

            foreach (var child in formGrid.Children)
            {

                if (child is Button btn)
                    btn.Background = Brushes.DarkRed;
            }

            shadowEffect.Color = Colors.Red;
            formBackground.Background = Brushes.Red;


            //Updating fields:
            ColorThemeManager.backgroundColor = Colors.IndianRed;
            ColorThemeManager.textColor = Brushes.DarkRed;
            ColorThemeManager.btnColor = Brushes.Red;
        }


    }
}
