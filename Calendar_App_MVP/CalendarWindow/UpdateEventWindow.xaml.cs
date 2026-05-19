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

namespace Calendar_App_MVP.CalendarWindow
{
    /// <summary>
    /// Interaction logic for UpdateEventWindow.xaml
    /// </summary>
    public partial class UpdateEventWindow : Window
    {
        private Calendar.CalendarItem _item;
        private CalendarWindowPresenter _presenter;
        private MainWindowPresenter _mainPresenter;

        public UpdateEventWindow(Calendar.CalendarItem item, CalendarWindowPresenter presenter, MainWindowPresenter mainPresenter)
        {
            InitializeComponent();
            _item = item;
            _presenter = presenter;
            _mainPresenter = mainPresenter;
        }
    }
}
