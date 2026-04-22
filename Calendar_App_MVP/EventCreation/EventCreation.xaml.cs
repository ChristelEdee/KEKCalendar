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
    public partial class EventCreation : Window, EventCreationViewInterface
    {
        private readonly EventCreationPresenter _presenter;
        private readonly HomeCalendar _calendar;

        public EventCreation(HomeCalendar calendar)
        {
            _calendar = calendar;
            InitializeComponent();
            _presenter = new EventCreationPresenter(this, calendar);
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
        private void AddEventButton_click(object sender, RoutedEventArgs e)
        {
            int id = int.Parse(idInput.Text);
            DateTime startDateTime = DateTime.Parse(startDateTimeInput.Text);
            double Duration = double.Parse(durationInMinutesInput.Text);
            String details = detailsInput.Text;
        }
    }
}
