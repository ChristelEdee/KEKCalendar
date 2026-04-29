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

            // Handling color theming:
            backgroundGradient.GradientStops[1].Color = ColorThemeManager.backgroundColor;

            navigationBar.Background = ColorThemeManager.btnColor;

            eventsBtnColor.GradientStops[0].Color = ColorThemeManager.backgroundColor;
            categoryBtn.Background = ColorThemeManager.btnColor;


            shadowEffect.Color = ColorThemeManager.backgroundColor;
            formBackground.Background = ColorThemeManager.btnColor;

            foreach (var child in formGrid.Children)
            {

                if (child is Button btn)
                    btn.Background = ColorThemeManager.textColor;
            }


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

            RefreshForm();
        }

        private void RefreshForm()
        {
            foreach (var child in formGrid.Children)
            {
                if (child is TextBox txtBox)
                    txtBox.Text = "";

            }

            categorySelect.SelectedIndex = -1;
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
            greenThemeBtn.BorderBrush = Brushes.White;

            //Changing main background color:
            backgroundGradient.GradientStops[1].Color = Colors.CornflowerBlue;


            navigationBar.Background = Brushes.CornflowerBlue;

            //Changing button styles:
            eventsBtnColor.GradientStops[0].Color = Colors.CornflowerBlue;
            categoryBtn.Background = Brushes.DarkBlue;

            foreach (var child in formGrid.Children)
            {
                if (child is Button btn)
                    btn.Background = Brushes.DarkBlue;
            }

            shadowEffect.Color = Colors.CornflowerBlue;
            formBackground.Background = Brushes.CornflowerBlue;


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
            navigationBar.Background = Brushes.Green;

            //Changing button styles:
            eventsBtnColor.GradientStops[0].Color = Colors.Green;
            categoryBtn.Background = Brushes.DarkGreen;

            foreach (var child in formGrid.Children)
            {

                if (child is Button btn)
                    btn.Background = Brushes.DarkGreen;
            }

            shadowEffect.Color = Colors.Green;
            formBackground.Background = Brushes.Green;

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
            greenThemeBtn.BorderBrush = Brushes.White;

            //Changing main background color:
            backgroundGradient.GradientStops[1].Color = Colors.BlueViolet;

            //Changing font colors:
            navigationBar.Background = Brushes.BlueViolet;

            //Changing button styles:
            eventsBtnColor.GradientStops[0].Color = Colors.BlueViolet;
            categoryBtn.Background = Brushes.DarkOrchid;

            foreach (var child in formGrid.Children)
            {
                if (child is Button btn)
                    btn.Background = Brushes.DarkOrchid;
            }

            shadowEffect.Color = Colors.BlueViolet;
            formBackground.Background = Brushes.BlueViolet;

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
            greenThemeBtn.BorderBrush = Brushes.White;

            //Changing main background color:
            backgroundGradient.GradientStops[1].Color = Colors.IndianRed;

            //Changing font colors:
            navigationBar.Background = Brushes.Red;

            //Changing button styles:
            eventsBtnColor.GradientStops[0].Color = Colors.IndianRed;
            categoryBtn.Background = Brushes.DarkRed;

            foreach (var child in formGrid.Children)
            {

                if (child is Button btn)
                    btn.Background = Brushes.DarkRed;
            }

            shadowEffect.Color = Colors.Red;
            formBackground.Background = Brushes.Red;


            //Updating fields:
            ColorThemeManager.backgroundColor = Colors.IndianRed;
            ColorThemeManager.textColor = Brushes.DarkRed;
            ColorThemeManager.btnColor = Brushes.Red;
        }


    }
}
