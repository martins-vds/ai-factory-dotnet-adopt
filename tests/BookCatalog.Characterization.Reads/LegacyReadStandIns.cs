using System.Dynamic;
using BookCatalog.Web.Models;

namespace System.Web
{
    public sealed class HttpRequestBase
    {
        public string UserAgent { get; set; }
    }

    public sealed class HttpContextBase
    {
        public HttpRequestBase Request { get; set; } = new();
    }
}

namespace System.Web.Mvc
{
    using System.Web;

    [AttributeUsage(AttributeTargets.Method)]
    public sealed class HttpPostAttribute : Attribute;

    [AttributeUsage(AttributeTargets.Method)]
    public sealed class ValidateAntiForgeryTokenAttribute : Attribute;

    [AttributeUsage(AttributeTargets.Method)]
    public sealed class ActionNameAttribute(string name) : Attribute;

    public abstract class ActionResult;

    public sealed class ViewResult(object model) : ActionResult
    {
        public object Model { get; } = model;
    }

    public sealed class HttpNotFoundResult : ActionResult;

    public sealed class RedirectToRouteResult : ActionResult;

    public sealed class ModelStateDictionary
    {
        public bool IsValid { get; set; } = true;
    }

    public class Controller
    {
        protected ModelStateDictionary ModelState { get; } = new();

        public HttpContextBase HttpContext { get; set; }

        public dynamic ViewBag { get; } = new ExpandoObject();

        protected ActionResult View() => new ViewResult(null);

        protected ActionResult View(object model) => new ViewResult(model);

        protected ActionResult HttpNotFound() => new HttpNotFoundResult();

        protected ActionResult RedirectToAction(string actionName) => new RedirectToRouteResult();

        protected virtual void Dispose(bool disposing)
        {
        }
    }
}

namespace BookCatalog.Web.Models
{
    public sealed class ApplicationDbContext : IDisposable
    {
        private static readonly BookCollection records = new();

        public BookCollection Books => records;

        public static void Reset(params Book[] books)
        {
            records.Clear();
            records.AddRange(books);
        }

        public int SaveChanges() => 0;

        public void Dispose()
        {
        }
    }

    public sealed class BookCollection : List<Book>
    {
        public Book Find(int id) => this.SingleOrDefault(book => book.Id == id);
    }
}
