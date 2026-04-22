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
            //"Refreshing" the buttons:
            foreach (Button btn in colorThemesGrid.Children)
                btn.BorderBrush = Brushes.Transparent;

            //Make the clicked button appear selected:
            blueThemeBtn.BorderBrush = Brushes.White;

            //Changing main background color:
            backgroundGradient.GradientStops[1].Color = Colors.CornflowerBlue;

            //Changing font colors:
            titleTxtB.Foreground = Brushes.DarkBlue;
            stackTxt.Foreground = Brushes.DarkBlue;

            //Changing button styles:
            existantCalendarBtn.Background = Brushes.CornflowerBlue;
            existantCalendarBtn.BorderBrush = Brushes.DarkBlue;
            newCalendarBtn.Background = Brushes.CornflowerBlue;
            newCalendarBtn.BorderBrush = Brushes.DarkBlue;

        }

        private void greenThemeBtn_Click(object sender, RoutedEventArgs e)
        {
            //"Refreshing" the buttons:
            foreach (Button btn in colorThemesGrid.Children)
                btn.BorderBrush = Brushes.Transparent;

            //Make the clicked button appear selected:
            greenThemeBtn.BorderBrush = Brushes.White;

            //Changing main background color:
            backgroundGradient.GradientStops[1].Color = Colors.LawnGreen;

            //Changing font colors:
            titleTxtB.Foreground = Brushes.DarkGreen;
            stackTxt.Foreground = Brushes.DarkGreen;

            //Changing button styles:
            existantCalendarBtn.Background = Brushes.Green;
            existantCalendarBtn.BorderBrush = Brushes.DarkGreen;
            newCalendarBtn.Background = Brushes.Green;
            newCalendarBtn.BorderBrush = Brushes.DarkGreen;
        }

        private void purpleThemeBtn_Click(object sender, RoutedEventArgs e)
        {
            //"Refreshing" the buttons:
            foreach (Button btn in colorThemesGrid.Children)
                btn.BorderBrush = Brushes.Transparent;

            //Make the clicked button appear selected:
            purpleThemeBtn.BorderBrush = Brushes.White;

            //Changing main background color:
            backgroundGradient.GradientStops[1].Color = Colors.BlueViolet;

            //Changing font colors:
            titleTxtB.Foreground = Brushes.DarkOrchid;
            stackTxt.Foreground = Brushes.DarkOrchid;

            //Changing button styles:
            existantCalendarBtn.Background = Brushes.BlueViolet;
            existantCalendarBtn.BorderBrush = Brushes.DarkOrchid;
            newCalendarBtn.Background = Brushes.BlueViolet;
            newCalendarBtn.BorderBrush = Brushes.DarkOrchid;
        }

        private void blackThemeBtn_Click(object sender, RoutedEventArgs e)
        {
            //"Refreshing" the buttons:
            foreach (Button btn in colorThemesGrid.Children)
                btn.BorderBrush = Brushes.Transparent;

            //Make the clicked button appear selected:
            grayThemeBtn.BorderBrush = Brushes.White;

            //Changing main background color:
            backgroundGradient.GradientStops[1].Color = Colors.BlueViolet;

            //Changing font colors:
            titleTxtB.Foreground = Brushes.DarkOrchid;
            stackTxt.Foreground = Brushes.DarkOrchid;

            //Changing button styles:
            existantCalendarBtn.Background = Brushes.BlueViolet;
            existantCalendarBtn.BorderBrush = Brushes.DarkOrchid;
            newCalendarBtn.Background = Brushes.BlueViolet;
            newCalendarBtn.BorderBrush = Brushes.DarkOrchid;
        }
    }
}