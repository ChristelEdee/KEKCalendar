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
using Calendar_App_MVP;

namespace Calendar_App_MVP.CalendarWindow
{
    /// <summary>
    /// Interaction logic for UpdateEventWindow.xaml
    /// </summary>
    public partial class UpdateEventWindow : Window
    {
        private readonly UpdateEventPresenter _presenter;
        private readonly int _eventId;

        public UpdateEventWindow(MainWindowPresenter mainPresenter, Calendar.CalendarItem item)
        {
            InitializeComponent();

            _eventId = item.EventID;

            backgroundGradient.GradientStops[1].Color = ColorThemeManager.backgroundColor;
            formBackground.Background = ColorThemeManager.btnColor;
            shadowEffect.Color = ColorThemeManager.backgroundColor;

            foreach (var child in formGrid.Children)
            {
                if (child is Button btn)
                    btn.Background = ColorThemeManager.textColor;
            }

            _presenter = mainPresenter.CreateUpdateEventPresenter(this);
            _presenter.LoadCategories();

            PopulateTimeComboBoxes();
            PreFillForm(item);
        }

        public void ShowError(string message)
        {
            messageDisplay.Text = message;
            messageDisplay.Foreground = Brushes.LightCoral;
        }

        public void ShowMessage(string message)
        {
            messageDisplay.Text = message;
            messageDisplay.Foreground = Brushes.White;
        }

        public void LoadCategories(List<Category> categories)
        {
            categorySelect.ItemsSource = categories;
            categorySelect.DisplayMemberPath = "Description";
            categorySelect.SelectedValuePath = "Id";
        }

        public void CloseWindow()
        {
            this.DialogResult = true;
            this.Close();
        }

        private void PreFillForm(Calendar.CalendarItem item)
        {
            dateInput.SelectedDate = item.StartDateTime.Date;
            hourCB.SelectedItem = item.StartDateTime.Hour.ToString("D2");
            minuteCB.SelectedItem = item.StartDateTime.Minute.ToString("D2");
            durationInput.Text = item.DurationInMinutes.ToString();
            detailsInput.Text = item.ShortDescription;
            categorySelect.SelectedValue = item.CategoryID;
        }

        private void PopulateTimeComboBoxes()
        {
            var hours = new List<string>();
            for (int h = 0; h < 24; h++)
                hours.Add(h.ToString("D2"));

            var minutes = new List<string>();
            for (int m = 0; m < 60; m++)
                minutes.Add(m.ToString("D2"));

            hourCB.ItemsSource = hours;
            minuteCB.ItemsSource = minutes;
        }

        private void saveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (dateInput.SelectedDate == null)
            {
                ShowError("Please select a date.");
                return;
            }

            if (categorySelect.SelectedValue == null)
            {
                ShowError("Please select a category.");
                return;
            }

            string startDateTimeString = $"{dateInput.SelectedDate:yyyy-MM-dd} {hourCB.SelectedItem}:{minuteCB.SelectedItem}";
            int categoryId = (int)categorySelect.SelectedValue;

            _presenter.UpdateEvent(_eventId, startDateTimeString, durationInput.Text, detailsInput.Text, categoryId);
        }

        private void cancelBtn_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
