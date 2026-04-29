using System;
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
    public partial class MainWindow : Window, MainWindowViewInterface
    {

        private MainWindowPresenter presenter;

        public MainWindow()
        {
            InitializeComponent();

            // Keeping the color theme (in case of change in other windows) everytime this window opens:
            backgroundGradient.GradientStops[1].Color = ColorThemeManager.backgroundColor;

            foreach (var child in stckPannel.Children)
            {
                if (child is TextBlock block)
                    block.Foreground = ColorThemeManager.textColor;

                if(child is Button btn)
                {
                    btn.Background = ColorThemeManager.btnColor;
                    btn.BorderBrush = ColorThemeManager.textColor;
                }
           
            }

            titleTxtB.Foreground = ColorThemeManager.textColor;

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


        /// <summary>
        /// Opens the Event creation window.
        /// </summary>
        public void OpenEventsWindow()
        {
            EventCreation eventWindow = new EventCreation(presenter);
            eventWindow.Show();
            this.Close();
        }

        public void DisplaySuccessfullImportMessage(string message)
        {
            MessageBox.Show(message, "Success", MessageBoxButton.OK);
        }

        public void DisplaySuccessfullCreationMessage(string message)
        {
            MessageBox.Show(message, "Success", MessageBoxButton.OK);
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

            //Changing font colors and buttons:
            titleTxtB.Foreground = Brushes.DarkBlue;

            foreach(var child in stckPannel.Children)
            {
                if (child is TextBlock txt)
                    txt.Foreground = Brushes.DarkBlue;

                if (child is Button btn)
                {
                    btn.Background = Brushes.CornflowerBlue;
                    btn.BorderBrush = Brushes.DarkBlue;
                }
            }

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

            //Changing font colors and buttons:
            titleTxtB.Foreground = Brushes.DarkGreen;

            foreach (var child in stckPannel.Children)
            {
                if (child is TextBlock txt)
                    txt.Foreground = Brushes.DarkGreen;

                if (child is Button btn)
                {
                    btn.Background = Brushes.Green;
                    btn.BorderBrush = Brushes.DarkGreen;
                }
            }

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

            foreach (var child in stckPannel.Children)
            {
                if (child is TextBlock txt)
                    txt.Foreground = Brushes.DarkOrchid;

                if (child is Button btn)
                {
                    btn.Background = Brushes.BlueViolet;
                    btn.BorderBrush = Brushes.DarkOrchid;
                }
            }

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

            //Changing font colors and buttons:
            titleTxtB.Foreground = Brushes.DarkRed;

            foreach (var child in stckPannel.Children)
            {
                if (child is TextBlock txt)
                    txt.Foreground = Brushes.DarkRed;

                if (child is Button btn)
                {
                    btn.Background = Brushes.Red;
                    btn.BorderBrush = Brushes.DarkRed;
                }
            }

            //Updating fields:
            ColorThemeManager.backgroundColor = Colors.IndianRed;
            ColorThemeManager.textColor = Brushes.DarkRed;
            ColorThemeManager.btnColor = Brushes.Red;
        }

        private void submitBtn_Click(object sender, RoutedEventArgs e)
        {
            //Making sure that the user actually enters something:
            if (folderInput.Text.Length == 0 || fileInput.Text.Length == 0)
            {
                ShowError("You must provide a folder and file name.");
            }
            else
                presenter.LoadOrCreateCalendar(folderInput.Text, fileInput.Text);
        }
    }
}