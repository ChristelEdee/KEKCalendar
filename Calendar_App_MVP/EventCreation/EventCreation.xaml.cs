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

namespace Calendar_App_MVP .EventCreation
{
    /// <summary>
    /// Interaction logic for EventCreation.xaml
    /// </summary>
    public internal class EventCreation : Window, EventCreationViewInterface
    {
        private readonly EventCreationPresenter _presenter;
        private readonly HomeCalendar _calendar;

        public EventCreation(HomeCalendar calendar, MainWindowPresenter presenter)
        {
            _calendar = calendar;
            InitializeComponent();
            _presenter = presenter.CreateEventsPresenter(this);
        }
        public void ShowError(string message)
        {
            MessageDisplay.Text = message;
            MessageDisplay.Foreground = Brushes.Red;
        }
        public void ShowMessage(string message)
        {
            MessageDisplay.Text = message;
            MessageDisplay.Foreground = Brushes.Green;
        }
        // event handlers
        private void CategoryButton_Click(object sender, RoutedEventArgs e)
        {
            //CategoryWindow categoryWindow = new CategoryWindow(_calendar);
            //this.Close();
            //categoryWindow.Show();
        }
        private void AddEventButton_Click(object sender, RoutedEventArgs e)
        {
            if (!DateTime.TryParse(startDateTimeInput.Text, out DateTime startDateTime))
            {
                ShowError("Start date time must be a valid date time."); return;
            }
            if (!double.TryParse(durationInMinutesInput.Text, out double duration))
            {
                ShowError("Duration must be a valid number."); return;
            }
            
            String details = detailsInput.Text;
            int category = 1; // temporary , will be replaced by a ComboBox in the future
            _presenter.AddEvent(startDateTime,duration,details,category);
        }
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            startDateTimeInput.Text = "";
            durationInMinutesInput.Text = "";
            detailsInput.Text = "";
            categorySelect.SelectedIndex = -1;

            MessageDisplay.Text = "";
        }
    }
}
