using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Calendar;

namespace Calendar_App_MVP
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

        }

        private void blueThemeBtn_Click(object sender, RoutedEventArgs e)
        {

            //Changing the look of the button (make it appear selected):
            blueThemeBtn.BorderBrush = Brushes.White;

            //Changing main background color:
            backgroundGradient.GradientStops[1].Color = Colors.CornflowerBlue;

            //Changing font colors:
            titleTxtB.Foreground = Brushes.DarkBlue;
            stackTxt.Foreground = Brushes.DarkBlue;

            //Changing button styles:
            existantCalendarBtn.Foreground = Brushes.CornflowerBlue;
            existantCalendarBtn.BorderBrush = Brushes.DarkBlue;
            newCalendarBtn.Foreground = Brushes.CornflowerBlue;
            newCalendarBtn.BorderBrush = Brushes.DarkBlue;

        }

        private void greenThemeBtn_Click(object sender, RoutedEventArgs e)
        {
            foreach(Button btn in colorThemesGrid)

            //Changing the look of the button (make it appear selected):
            greenThemeBtn.BorderBrush = Brushes.White;

            //Changing main background color:
            backgroundGradient.GradientStops[1].Color = Colors.CornflowerBlue;

            //Changing font colors:
            titleTxtB.Foreground = Brushes.DarkBlue;
            stackTxt.Foreground = Brushes.DarkBlue;

            //Changing button styles:
            existantCalendarBtn.Foreground = Brushes.CornflowerBlue;
            existantCalendarBtn.BorderBrush = Brushes.DarkBlue;
            newCalendarBtn.Foreground = Brushes.CornflowerBlue;
            newCalendarBtn.BorderBrush = Brushes.DarkBlue;
        }

        private void purpleThemeBtn_Click(object sender, RoutedEventArgs e)
        {

        }

        private void blackThemeBtn_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}