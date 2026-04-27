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
            _mainPresenter = presenter;
            _presenter = presenter.CreateEventsPresenter(this);
            startDateTimeInput.Text = DateTime.Now.ToShortDateString();
            _presenter.LoadCategories();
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

        public void OpenCategoryWindow()
        {
            CategoryWindow categoryWindow = new CategoryWindow(_mainPresenter);
            this.Close();
            categoryWindow.Show();
        }

        // event handlers
        private void CategoryButton_Click(object sender, RoutedEventArgs e)
        {
            CategoryWindow categoryWindow = new CategoryWindow(_mainPresenter);
            this.Close();
            categoryWindow.Show();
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
            if (categorySelect.SelectedValue == null)
            {
                ShowError("Please select a category."); return;
            }
            int category = (int)categorySelect.SelectedValue;
            _presenter.AddEvent(startDateTime,duration,details,category);
        }
        private void CancelEventButton_Click(object sender, RoutedEventArgs e)
        {
            startDateTimeInput.Text = "";
            durationInMinutesInput.Text = "";
            detailsInput.Text = "";
            categorySelect.SelectedIndex = -1;

            MessageDisplay.Text = "";
        }
        public void LoadCategories(List<Category> categories)
        {
            categorySelect.ItemsSource = categories;
            categorySelect.DisplayMemberPath = "Description";
            categorySelect.SelectedValuePath = "Id";
        }
    }
}
