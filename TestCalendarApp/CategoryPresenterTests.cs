using Calendar;
using Calendar_App_MVP;
using System.Numerics;

namespace TestCalendarApp
{
    public class CategoryPresenterTests
    {
        private FakeCategoryView _view;
        private CategoryWindowPresenter _presenter;
        private HomeCalendar? hc;


        public CategoryPresenterTests()
        {
            _view = new FakeCategoryView();
            _presenter = new CategoryWindowPresenter(_view, hc);
        }

        [Fact]
        public void OpenCategoryWindow()
        {

        }

        [Fact] 
        public void AddCategory_Correct_ShouldShowSuccess()
        {
            // Arrange
            _view.Reset();
            _presenter = new CategoryWindowPresenter(_view, hc); 

            // Act
            _presenter.AddCategory("Work", 0);

            // Assert
            Assert.True(_view.ShowMessageCalled);
            Assert.Equal("Category \"Work\" added successfully.", _view.LastMessage);
        }

        [Fact]
        public void AddCategory_EmptyDescription_ShouldShowError()
        {
            // Arrange
            _view.Reset();
            _presenter = new CategoryWindowPresenter(_view, hc);

            // Act
            _presenter.AddCategory("", 0);

            // Assert
            Assert.True(_view.ShowErrorCalled);
            Assert.Equal("Please enter a category description.", _view.LastError);
        }

        [Fact]
        public void AddCategory_SameDescription_ShouldShowError()
        {

        }

    }
}