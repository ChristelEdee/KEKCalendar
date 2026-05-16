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
        }
        public void LoadItems(List<CalendarItem> items)
        {
            ItemsGrid.ItemsSource = items;
        }
        public void ShowError(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        public void OpenCategoryWindow()
        {
            CategoryWindow categoryWindow = new CategoryWindow(_mainPresenter);
            this.Close();
            categoryWindow.Show();
        }
        public void OpenEventCreation()
        {
            EventCreation eventCreation = new EventCreation(_mainPresenter);
            this.Close();
            eventCreation.Show();
        }

        // event handlers
        private void CategoryButton_Click(object sender, RoutedEventArgs e)
        {
            _presenter.OpenCategoryWindow();
        }
        private void EventButton_Click(object sender, RoutedEventArgs e)
        {
            _presenter.OpenEventCreation();
        }
    }
}
