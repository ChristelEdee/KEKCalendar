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
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Calendar_App_MVP.CategoryWindow
{
    /// <summary>
    /// Interaction logic for CategoryWindow.xaml
    /// </summary>
    public partial class CategoryWindow : Window, CategoryWindowViewInterface
    {
        private readonly CategoryWindowPresenter _presenter;
        private readonly HomeCalendar _hc;

        public CategoryWindow(HomeCalendar hc)
        {
            _hc = hc; // store it for the toggle button event handler
            InitializeComponent();
            _presenter = new CategoryWindowPresenter(this, hc);
        }

        // Category Window View Interface Implementation
        public void ShowError(string message)
        {
            MessageBlock.Text = message;
            MessageBlock.Foreground = System.Windows.Media.Brushes.Red;
        }

        public void ShowMessage(string message)
        {
            MessageBlock.Text = message;
            MessageBlock.Foreground = Brushes.DarkGreen;
            CategoryDescription.Clear();
        }

        // Event Handlers
        private void EventsButton_Click(object sender, RoutedEventArgs e)
        {
            
            //EventsWindow eventsWindow = new EventsWindow(hc);
            //this.Close();
            //eventsWindow.Show();
        }

        private void CategoryDescription_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (MessageBlock != null)
                MessageBlock.Text = string.Empty;
        }

        private void AddCategoryButton_Click(object sender, RoutedEventArgs e)
        {
            string description = CategoryDescription.Text;
            int typeIndex = CategoryTypeComboBox.SelectedIndex;
            _presenter.AddCategory(description, typeIndex);
        }

    }
}
