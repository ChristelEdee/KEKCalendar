using Calendar_App_MVP;
using Calendar;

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

        }

        [Fact]
        public void AddCategory_SameDescription_ShouldShowError()
        {

        }

    }
}