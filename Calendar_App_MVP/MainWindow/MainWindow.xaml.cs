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
    /// 
    public partial class MainWindow : Window
    {


        public MainWindow()
        {
            InitializeComponent();

            // Keeping the color theme (in case of change in other windows) everytime this window opens:
            backgroundGradient.GradientStops[1].Color = ColorThemeManager.backgroundColor;

            foreach (var child in menu.Children)
            {
                if(child is Button btn)
                {
                    btn.Background = ColorThemeManager.btnColor;
                    btn.BorderBrush = ColorThemeManager.textColor;
                }
           
            }

            titleTxtB.Foreground = ColorThemeManager.textColor;
            stackTxt.Foreground = ColorThemeManager.textColor;

        }


        private void blueThemeBtn_Click(object sender, RoutedEventArgs e)
        {
            //"Refreshing" the selected button:
            foreach (Button btn in colorThemesGrid.Children)
            {
                if (btn.BorderBrush != Brushes.Transparent)
                {
                    btn.BorderBrush = Brushes.Transparent;
                    break;
                }
            }
              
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


            //Updating fields:
            ColorThemeManager.backgroundColor = Colors.CornflowerBlue;
            ColorThemeManager.textColor = Brushes.DarkBlue;
            ColorThemeManager.btnColor = Brushes.CornflowerBlue;
        }

        private void greenThemeBtn_Click(object sender, RoutedEventArgs e)
        {
            //"Refreshing" the selected button:
            foreach (Button btn in colorThemesGrid.Children)
            {
                if (btn.BorderBrush != Brushes.Transparent)
                {
                    btn.BorderBrush = Brushes.Transparent;
                    break;
                }
            }

            //Make the clicked button appear selected:
            greenThemeBtn.BorderBrush = Brushes.White;

            //Changing main background color:
            backgroundGradient.GradientStops[1].Color = Colors.Green;

            //Changing font colors:
            titleTxtB.Foreground = Brushes.DarkGreen;
            stackTxt.Foreground = Brushes.DarkGreen;

            //Changing button styles:
            existantCalendarBtn.Background = Brushes.Green;
            existantCalendarBtn.BorderBrush = Brushes.DarkGreen;
            newCalendarBtn.Background = Brushes.Green;
            newCalendarBtn.BorderBrush = Brushes.DarkGreen;

            //Updating fields:
            ColorThemeManager.backgroundColor = Colors.Green;
            ColorThemeManager.textColor = Brushes.DarkGreen;
            ColorThemeManager.btnColor = Brushes.Green;
        }

        private void purpleThemeBtn_Click(object sender, RoutedEventArgs e)
        {
            //"Refreshing" the selected button:
            foreach (Button btn in colorThemesGrid.Children)
            {
                if (btn.BorderBrush != Brushes.Transparent)
                {
                    btn.BorderBrush = Brushes.Transparent;
                    break;
                }
            }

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

            //Updating fields:
            ColorThemeManager.backgroundColor = Colors.BlueViolet;
            ColorThemeManager.textColor = Brushes.DarkOrchid;
            ColorThemeManager.btnColor = Brushes.BlueViolet;
        }

        private void redThemeBtn_Click(object sender, RoutedEventArgs e)
        {
            //"Refreshing" the selected button:
            foreach (Button btn in colorThemesGrid.Children)
            {
                if (btn.BorderBrush != Brushes.Transparent)
                {
                    btn.BorderBrush = Brushes.Transparent;
                    break;
                }
            }

            //Make the clicked button appear selected:
            redThemeBtn.BorderBrush = Brushes.White;

            //Changing main background color:
            backgroundGradient.GradientStops[1].Color = Colors.IndianRed;

            //Changing font colors:
            titleTxtB.Foreground = Brushes.DarkRed;
            stackTxt.Foreground = Brushes.DarkRed;

            //Changing button styles:
            existantCalendarBtn.Background = Brushes.Red;
            existantCalendarBtn.BorderBrush = Brushes.DarkRed;
            newCalendarBtn.Background = Brushes.Red;
            newCalendarBtn.BorderBrush = Brushes.DarkRed;

            //Updating fields:
            ColorThemeManager.backgroundColor = Colors.IndianRed;
            ColorThemeManager.textColor = Brushes.DarkRed;
            ColorThemeManager.btnColor = Brushes.Red;
        }

        private void existantCalendarBtn_Click(object sender, RoutedEventArgs e)
        {
            ExistantCalendar existantCalendarWindow = new ExistantCalendar();
            this.Close();
            existantCalendarWindow.Show();
        }

        private void newCalendarBtn_Click(object sender, RoutedEventArgs e)
        {
            NewCalendarWindow newCalendarWindow = new NewCalendarWindow();
            this.Close();
            newCalendarWindow.Show();
        }
    }
}