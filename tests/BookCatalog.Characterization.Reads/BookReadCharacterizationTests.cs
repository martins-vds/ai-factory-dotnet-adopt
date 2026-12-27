using BookCatalog.Web.Controllers;
using BookCatalog.Web.Models;
using System.Web;
using System.Web.Mvc;

namespace BookCatalog.Characterization.Reads;

public sealed class BookReadCharacterizationTests
{
    [Fact]
    public void Index_ExcludesInactiveBooksAndOrdersActiveBooksByTitle()
    {
        ApplicationDbContext.Reset(
            new Book { Id = 1, Title = "Zulu", IsActive = true },
            new Book { Id = 2, Title = "Hidden", IsActive = false },
            new Book { Id = 3, Title = "Alpha", IsActive = true });
        var controller = NewController();

        var observed = Assert.IsType<ViewResult>(controller.Index());
        var books = Assert.IsAssignableFrom<IEnumerable<Book>>(observed.Model).ToArray();

        Assert.Equal(new[] { "Alpha", "Zulu" }, books.Select(book => book.Title));
        Assert.All(books, book => Assert.True(book.IsActive));
    }

    [Fact]
    public void Index_WithNoActiveBooks_ReturnsAnEmptyList()
    {
        ApplicationDbContext.Reset(new Book { Id = 1, Title = "Hidden", IsActive = false });
        var controller = NewController();

        var observed = Assert.IsType<ViewResult>(controller.Index());

        Assert.Empty(Assert.IsAssignableFrom<IEnumerable<Book>>(observed.Model));
    }

    [Fact]
    public void Details_ReturnsAnInactiveBookById()
    {
        var inactive = new Book { Id = 7, Title = "Hidden", IsActive = false };
        ApplicationDbContext.Reset(inactive);
        var controller = NewController();

        var observed = Assert.IsType<ViewResult>(controller.Details(inactive.Id));

        Assert.Same(inactive, observed.Model);
    }

    [Fact]
    public void Details_MissingIdReturnsNotFound()
    {
        ApplicationDbContext.Reset(new Book { Id = 1, Title = "Present", IsActive = true });
        var controller = NewController();

        var observed = controller.Details(int.MaxValue);

        Assert.IsType<HttpNotFoundResult>(observed);
    }

    private static BooksController NewController() => new()
    {
        HttpContext = new HttpContextBase { Request = new HttpRequestBase() }
    };
}
