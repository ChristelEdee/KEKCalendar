using Calendar;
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
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Calendar_App_MVP
{
    /// <summary>
    /// Interaction logic for EditEventWindow.xaml
    /// </summary>
    public partial class EditEventWindow : Window
    {
        private readonly CalendarItem _originalItem;
        private readonly CalendarWindowPresenter _presenter;
        private readonly List<Category> _categories;

        public EditEventWindow(CalendarItem item, CalendarWindowPresenter presenter, List<Category> categories)
        {
            InitializeComponent();

            _originalItem = item;
            _presenter = presenter;
            _categories = categories;

            LoadEventData();
            PopulateTimeComboBoxes();

            // Handle Enter key to save, Escape to cancel
            this.KeyDown += (s, e) =>
            {
                if (e.Key == Key.Enter)
                    SaveButton_Click(null, null);
                else if (e.Key == Key.Escape)
                    CancelButton_Click(null, null);
            };

            //Color theming:
            backgroundGradient.GradientStops[1].Color = ColorThemeManager.backgroundColor;

            headerBar.Background = ColorThemeManager.btnColor;

            shadowEffect.Color = ColorThemeManager.backgroundColor;
            formBackground.Background = ColorThemeManager.btnColor;

            foreach (var child in formGrid.Children)
            {

                if (child is Button btn)
                    btn.Background = ColorThemeManager.textColor;
            }
        }

        private void LoadEventData()
        {
            descriptionInput.Text = _originalItem.ShortDescription;
            dateInput.SelectedDate = _originalItem.StartDateTime;
            durationInMinutesInput.Text = _originalItem.DurationInMinutes.ToString();

            int hour = _originalItem.StartDateTime.Hour;
            int minute = _originalItem.StartDateTime.Minute;

            hourCB.SelectedItem = hour.ToString("D2");
            minuteCB.SelectedItem = minute.ToString("D2");

            categorySelect.ItemsSource = _categories;
            categorySelect.DisplayMemberPath = "Description";
            categorySelect.SelectedValuePath = "Id";
            categorySelect.SelectedValue = _originalItem.CategoryID;
        }

        private void PopulateTimeComboBoxes()
        {
            List<string> hours = new List<string>()
            {
                "00", "01", "02", "03", "04", "05", "06", "07", "08", "09", "10", "11", "12",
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

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Validate date
            if (dateInput.SelectedDate == null)
            {
                MessageBox.Show("Please select a date.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            
            if (!double.TryParse(durationInMinutesInput.Text, out double duration) || duration <= 0)
            {
                MessageBox.Show("Duration must be a positive number.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

           
            if (string.IsNullOrWhiteSpace(descriptionInput.Text))
            {
                MessageBox.Show("Description cannot be empty.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            
            if (categorySelect.SelectedValue == null)
            {
                MessageBox.Show("Please select a category.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateTime selectedDateTime = dateInput.SelectedDate.Value;
            selectedDateTime = selectedDateTime.AddHours(int.Parse(hourCB.SelectedItem.ToString()));
            selectedDateTime = selectedDateTime.AddMinutes(int.Parse(minuteCB.SelectedItem.ToString()));


            int categoryId = (int)categorySelect.SelectedValue;
            
            _presenter.UpdateEvent(
                _originalItem.EventID,
                selectedDateTime,
                duration,
                descriptionInput.Text,
                categoryId
            );

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
