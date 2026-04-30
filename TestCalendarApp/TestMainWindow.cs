using Calendar_App_MVP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestCalendarApp
{
    public class TestMainWindow
    {
        public class TestView : MainWindowViewInterface
        {
            public bool calledShowError;
            public bool calledOpenEventsWindow;
            public bool calledDisplayConfirmationMessage;

            //---- VIEW INTERFACE METHODS ----
            public void ShowError(string message)
            {
                calledShowError = true;
            }

            public void OpenEventsWindow()
            {
                calledOpenEventsWindow = true;
            }

            public void DisplayConfirmationMessage(string message)
            {
                calledDisplayConfirmationMessage = true;
            }
        }

        public class TestMainWindowPresenter
        {
            public EventCreationViewInterface eventCreationView;
            public CategoryWindowViewInterface categoryWindowView;

            [Fact]
            public void Create_MainWindowPresenter_ShouldBeAMainWindowPresenterClass()
            {
                //Arrange
                TestView view = new TestView();

                //Act
                MainWindowPresenter presenter = new MainWindowPresenter(view);

                //Assert
                Assert.IsType<MainWindowPresenter>(presenter);
            }

            [Fact]
            public void InputNewFileAndFolder_ShouldSuccessfullyCreateCalendar()
            {
                //Arrange
                TestView view = new TestView();
                string folder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\..\\"));
                string file = "newDB";
                string database = $"{folder}\\{file}.db";

                if (File.Exists(database))
                    File.Delete(database);

                MainWindowPresenter presenter = new MainWindowPresenter(view);
                view.calledDisplayConfirmationMessage = false;
                view.calledOpenEventsWindow = false;

                //Act
                presenter.LoadOrCreateCalendar(folder, file);

                //Assert
                Assert.True(view.calledDisplayConfirmationMessage);
                Assert.True(view.calledOpenEventsWindow);
            }

            [Fact]
            public void InputExistantFileAndFolder_ShouldSuccessfullyImportCalendar()
            {
                //Arrange
                TestView view = new TestView();
                string folder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\..\\"));
                string file = "TestCalendar";


                MainWindowPresenter presenter = new MainWindowPresenter(view);
                view.calledDisplayConfirmationMessage = false;
                view.calledOpenEventsWindow = false;

                //Act
                presenter.LoadOrCreateCalendar(folder, file);

                //Assert
                Assert.True(view.calledDisplayConfirmationMessage);
                Assert.True(view.calledOpenEventsWindow);
            }

            [Fact]
            public void InputExistantFileAndNewFolder_ShouldSuccessfullyCreateCalendar()
            {
                //Arrange
                TestView view = new TestView();
                string folder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\..\\"));
                string file = "TestCalendar";


                MainWindowPresenter presenter = new MainWindowPresenter(view);
                view.calledDisplayConfirmationMessage = false;
                view.calledOpenEventsWindow = false;

                //Act
                presenter.LoadOrCreateCalendar(folder, file);

                //Assert
                Assert.True(view.calledDisplayConfirmationMessage);
                Assert.True(view.calledOpenEventsWindow);
            }

            [Fact]
            public void InputInvalidFolder_ShouldDisplayErrorMessage()
            {
                //Arrange
                TestView view = new TestView();
                string folder = "folder..!!..";
                string file = "TestCalendar";

                MainWindowPresenter presenter = new MainWindowPresenter(view);
                view.calledShowError = false;

                //Act
                presenter.LoadOrCreateCalendar(folder, file);

                //Assert
                Assert.True(view.calledShowError);
            }

            [Fact]
            public void InputInvalidFile_ShouldDisplayErrorMessage()
            {
                //Arrange
                TestView view = new TestView();
                string folder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\..\\"));
                string file = "";

                MainWindowPresenter presenter = new MainWindowPresenter(view);
                view.calledShowError = false;

                //Act
                presenter.LoadOrCreateCalendar(folder, file);

                //Assert
                Assert.True(view.calledShowError);
            }

            [Fact]
            public void Calling_CreateEventPresenter_CreatesNewEventsPresenter()
            {
                //Arrange
                TestView view = new TestView();
                MainWindowPresenter presenter = new MainWindowPresenter(view);


                //Act
                var newPresenter = presenter.CreateEventsPresenter(eventCreationView);

                //Assert
                Assert.IsType<EventCreationPresenter>(newPresenter);
            }

            [Fact]
            public void Calling_CreateCategoryPresenter_CreatesNewCategoryWindowPresenter()
            {
                //Arrange
                TestView view = new TestView();
                MainWindowPresenter presenter = new MainWindowPresenter(view);


                //Act
                var newPresenter = presenter.CreateCategoryPresenter(categoryWindowView);

                //Assert
                Assert.IsType<CategoryWindowPresenter>(newPresenter);
            }
        }
    }
}
