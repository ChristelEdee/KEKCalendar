using Calendar;
using Calendar_App_MVP;
using System;
using System.Collections.Concurrent;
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
    /// Interaction logic for ExistantCalendar.xaml
    /// </summary>
    public partial class ExistantCalendar : Window, MainWindowViewInterface
    {
        private readonly MainWindowPresenter presenter;

        public ExistantCalendar()
        {
            InitializeComponent();

            //Applying the color theme:
            backgroundGradient.GradientStops[1].Color = ColorThemeManager.backgroundColor;

            previousBtn.Background = ColorThemeManager.btnColor;
            previousBtn.BorderBrush = ColorThemeManager.textColor;

            submitBtn.Background = ColorThemeManager.btnColor;
            submitBtn.BorderBrush = ColorThemeManager.textColor;

            foreach(var child in stckPannel.Children)
            {
                if (child is TextBlock tB)
                    tB.Foreground = ColorThemeManager.textColor;
            }


            //The presenter:
            presenter = new MainWindowPresenter(this);

        }

        /// <summary>
        /// Displays an error message to the user when an invalid input is provided.
        /// </summary>
        /// <param name="message">The error message to be displayed.</param>
        public void ShowError(string message)
        {
            errorMessage.Text = message;
        }

        private void previousBtn_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            this.Close();
            main.Show();
        }

        private void submitBtn_Click(object sender, RoutedEventArgs e)
        {
            //Making sure that the user actually enters something:
            if (folderInput.Text.Length == 0 || fileInput.Text.Length == 0)
            {
                ShowError("You must provide a folder and file name.");
            }
            else
            {
                presenter.LoadExistantCalendar(folderInput.Text, fileInput.Text);
                //EventsWindow eventsWindow = new EventsWindow();
                //this.Close();
                //eventsWindow.Show(); 

            }

        }

        //public void OpenEventsWindow()
        //{
        //    EventsWindow eventsWindow = new EventsWindow(presenter);
        //    this.Close();
        //    eventsWindow.Show(); 

        //}

    }
}
