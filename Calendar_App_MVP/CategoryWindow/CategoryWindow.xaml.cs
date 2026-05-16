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

namespace Calendar_App_MVP
{
    /// <summary>
    /// Interaction logic for CategoryWindow.xaml
    /// </summary>
    public partial class CategoryWindow : Window, CategoryWindowViewInterface
    {
        private readonly CategoryWindowPresenter _presenter;
        private readonly MainWindowPresenter _mainPresenter;

        internal CategoryWindow(MainWindowPresenter mainPresenter)
        {
            InitializeComponent();
            _mainPresenter = mainPresenter;
            _presenter = mainPresenter.CreateCategoryPresenter(this);

            //Handling the color theming
            backgroundGradient.GradientStops[1].Color = ColorThemeManager.backgroundColor;

            windowTitle.Foreground = ColorThemeManager.textColor;

            CategoriesButton.Background = ColorThemeManager.btnColor;
            CategoriesButton.BorderBrush = ColorThemeManager.textColor;

            EventsButton.Background = ColorThemeManager.btnColor;
            EventsButton.BorderBrush = ColorThemeManager.textColor;

            foreach(var child in categoriesFormGrid.Children)
            {
                if(child is Label lbl)
                {
                    lbl.Foreground = ColorThemeManager.textColor;
                }
            }

            AddCategoryButton.Background = ColorThemeManager.btnColor;
            AddCategoryButton.BorderBrush= ColorThemeManager.textColor;

            MessageBlock.Foreground = ColorThemeManager.textColor;

        }

        // Category Window View Interface Implementation
        public void ShowError(string message)
        {
            MessageBlock.Visibility = Visibility.Visible;
            MessageBlock.Text = message;
            MessageBlock.Foreground = Brushes.Black;
        }

        public void ShowMessage(string message)
        {
            MessageBlock.Visibility = Visibility.Visible;
            MessageBlock.Text = message;
            MessageBlock.Foreground = Brushes.Black;
            CategoryDescription.Clear();
        }

        private void EventsButton_Click(object sender, RoutedEventArgs e)
        {
            EventCreation eventCreation = new EventCreation(_mainPresenter);
            this.Close();
            eventCreation.Show();
        }

        private void CalendarButton_Click(object sender, RoutedEventArgs e)
        {
            CalendarWindow calendarWindow = new CalendarWindow(_mainPresenter);
            this.Close();
            calendarWindow.Show();
        }


        private void AddCategoryButton_Click(object sender, RoutedEventArgs e)
        {
            string description = CategoryDescription.Text;
            int typeIndex = CategoryTypeComboBox.SelectedIndex;
            _presenter.AddCategory(description, typeIndex);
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
            windowTitle.Foreground = Brushes.DarkBlue;

            foreach (var child in categoriesFormGrid.Children)
            {
                if (child is Label lbl)
                {
                    lbl.Foreground = Brushes.DarkBlue;
                }
            }

            //Changing button styles:
            CategoriesButton.Background = Brushes.CornflowerBlue;
            CategoriesButton.BorderBrush = Brushes.DarkBlue;

            EventsButton.Background = Brushes.CornflowerBlue;
            EventsButton.BorderBrush = Brushes.DarkBlue;

            AddCategoryButton.Background = Brushes.CornflowerBlue;
            AddCategoryButton.BorderBrush = Brushes.DarkBlue;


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
            windowTitle.Foreground = Brushes.DarkGreen;

            foreach (var child in categoriesFormGrid.Children)
            {
                if (child is Label lbl)
                {
                    lbl.Foreground = Brushes.DarkGreen;
                }
            }

            //Changing button styles:
            CategoriesButton.Background = Brushes.Green;
            CategoriesButton.BorderBrush = Brushes.DarkGreen;

            EventsButton.Background = Brushes.Green;
            EventsButton.BorderBrush = Brushes.DarkGreen;

            AddCategoryButton.Background = Brushes.Green;
            AddCategoryButton.BorderBrush = Brushes.DarkGreen;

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
            windowTitle.Foreground = Brushes.DarkOrchid;

            foreach (var child in categoriesFormGrid.Children)
            {
                if (child is Label lbl)
                {
                    lbl.Foreground = Brushes.DarkOrchid;
                }
            }

            //Changing button styles:
            CategoriesButton.Background = Brushes.BlueViolet;
            CategoriesButton.BorderBrush = Brushes.DarkOrchid;

            EventsButton.Background = Brushes.BlueViolet;
            EventsButton.BorderBrush = Brushes.DarkOrchid;

            AddCategoryButton.Background = Brushes.BlueViolet;
            AddCategoryButton.BorderBrush = Brushes.DarkOrchid;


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
            windowTitle.Foreground = Brushes.DarkRed;

            foreach (var child in categoriesFormGrid.Children)
            {
                if (child is Label lbl)
                {
                    lbl.Foreground = Brushes.DarkRed;
                }
            }

            //Changing button styles:
            CategoriesButton.Background = Brushes.Red;
            CategoriesButton.BorderBrush = Brushes.DarkRed;

            EventsButton.Background = Brushes.Red;
            EventsButton.BorderBrush = Brushes.DarkRed;

            AddCategoryButton.Background = Brushes.Red;
            AddCategoryButton.BorderBrush = Brushes.DarkRed;


            //Updating fields:
            ColorThemeManager.backgroundColor = Colors.IndianRed;
            ColorThemeManager.textColor = Brushes.DarkRed;
            ColorThemeManager.btnColor = Brushes.Red;
        }

    }
}
