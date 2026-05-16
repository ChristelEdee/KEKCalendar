//using Calendar;
//using Calendar_App_MVP;
//using System.Numerics;

//namespace TestCalendarApp
//{
//    [Collection("Sequential")]
//    public class CategoryPresenterTests
//    {
//        private FakeCategoryView _view;
//        private CategoryWindowPresenter _presenter;
//        private HomeCalendar hc;
//        private string _databasePath;

//        static CategoryPresenterTests()
//        {
//            string folder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\..\\testFolder"));

//            if (!Directory.Exists(folder))
//                Directory.CreateDirectory(folder);

//            string templateDB = Path.Combine(folder, "TemplateDB.db");

//            if (!File.Exists(templateDB))
//            {
//                var temp = new HomeCalendar(templateDB, true);
//            }
//        }



//        private void Setup()
//        {
//            string folder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\..\\testFolder"));

//            // unique database 
//            _databasePath = Path.Combine(folder, $"testDB_{Guid.NewGuid()}.db");

//            File.Copy(Path.Combine(folder, "TemplateDB.db"), _databasePath, true);

//            hc = new HomeCalendar(_databasePath, false);

//            _view = new FakeCategoryView();
//            _presenter = new CategoryWindowPresenter(_view, hc);
//        }

       

//        [Fact]
//        public void OpenCategoryWindow()
//        {
//            // Arrange
//            Setup();

//            // Assert
//            Assert.IsType<CategoryWindowPresenter>(_presenter);
//        }

        //[Fact] 
        //public void AddCategory_Correct_ShouldShowSuccess()
        //{
        //    // Arrange
        //    Setup();

        //    // Act
        //    _presenter.AddCategory("Work", 0);

        //    // Assert
        //    Assert.True(_view.ShowMessageCalled);
        //    Assert.Equal("Category \"Work\" added successfully.", _view.LastMessage);
        //}

        //[Fact]
        //public void AddCategory_EmptyDescription_ShouldShowError()
        //{
        //    // Arrange
        //    Setup();

        //    // Act
        //    _presenter.AddCategory("", 0);

        //    // Assert
        //    Assert.True(_view.ShowErrorCalled);
        //    Assert.Equal("Please enter a category description.", _view.LastError);
        //}

        //[Fact]
        //public void AddCategory_NullDescription_ShouldShowError()
        //{
        //    // Arrange
        //    Setup();

        //    // Act
        //    _presenter.AddCategory(null, 0);

        //    // Assert
        //    Assert.True(_view.ShowErrorCalled);
        //    Assert.Equal("Please enter a category description.", _view.LastError);
        //}
        


        //[Fact]
        //public void AddCategory_SameDescription_ShouldShowError()
        //{
        //    // Arrange 
        //    Setup();

        //    // Act
        //    _presenter.AddCategory("Party", 0); // succeed
        //    _presenter.AddCategory("Party", 0); // fail

        //    // Assert
        //    Assert.True(_view.ShowErrorCalled);
        //    Assert.Equal("A category with the description \"Party\" already exists.", _view.LastError);
        //}

        //[Fact]
        //public void AddCategory_InvalidTypeIndex_ShouldShowError()
        //{
        //    // Arrange
        //    Setup();

        //    // Act
        //    _presenter.AddCategory("Meeting", 99); // invalid

        //    // Assert
        //    Assert.True(_view.ShowErrorCalled);
        //    Assert.Equal("Invalid category type selected.", _view.LastError);
        //}

        //[Fact]
        //public void AddCategory_MultipleDifferentCategories_AllShouldSucceed()
        //{
        //    // Arrange
        //    Setup();

        //    // Act
        //    _presenter.AddCategory("Work", 0);
        //    _presenter.AddCategory("Personal", 1);
        //    _presenter.AddCategory("Holiday", 2);

        //    // Assert
        //    Assert.True(_view.ShowMessageCalled); // Last one
        //    var categories = hc.categories.GetCategoriesList();
        //    Assert.Equal(3, categories.Count);
        //    Assert.Contains(categories, c => c.Description == "Work");
        //    Assert.Contains(categories, c => c.Description == "Personal");
        //    Assert.Contains(categories, c => c.Description == "Holiday");
        //}

        //[Fact]
        //public void AddCategory_AfterFailedAttempt_ShouldSucceed()
        //{
        //    // Arrange
        //    Setup();

        //    // Act
        //    _presenter.AddCategory("", 0); // Fails
        //    _presenter.AddCategory("Valid Category", 0); // Should succeed

        //    // Assert
        //    Assert.True(_view.ShowMessageCalled);
        //    Assert.Equal("Category \"Valid Category\" added successfully.", _view.LastMessage);

        //    var categories = hc.categories.GetCategoriesList();
        //    Assert.Single(categories); // one element
        //    Assert.Equal("Valid Category", categories[0].Description);
        //}
//    }
//}