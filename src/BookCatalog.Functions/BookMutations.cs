using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace BookCatalog.Functions;

public sealed class BookValidationException(IReadOnlyDictionary<string, string[]> errors)
    : ValidationException("Book validation failed.")
{
    public IReadOnlyDictionary<string, string[]> Errors { get; } = errors;
}

internal static class BookRequestJson
{
    public static async Task<(T? Input, Dictionary<string, string[]> Errors)> ReadAsync<T>(
        Stream body, CancellationToken cancellationToken)
    {
        using var document = await JsonDocument.ParseAsync(body, cancellationToken: cancellationToken);
        var errors = new Dictionary<string, string[]>();
        if (document.RootElement.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in document.RootElement.EnumerateObject())
            {
                var (key, displayName, type) = property.Name.ToLowerInvariant() switch
                {
                    "title" => ("title", "Title", typeof(string)),
                    "author" => ("author", "Author", typeof(string)),
                    "isbn" => ("isbn", "ISBN", typeof(string)),
                    "publishedyear" => ("publishedYear", "Published Year", typeof(int?)),
                    "isactive" => ("isActive", "Active", typeof(bool)),
                    _ => (null, null, null)
                };
                if (type is null)
                {
                    continue;
                }

                try
                {
                    property.Value.Deserialize(type, JsonSerializerOptions.Web);
                }
                catch (JsonException)
                {
                    var value = property.Value;
                    var attempted = value.ValueKind == JsonValueKind.String ? value.GetString() : value.GetRawText();
                    errors[key!] = [$"The value '{attempted}' is not valid for {displayName}."];
                }
            }
        }

        return errors.Count == 0
            ? (document.RootElement.Deserialize<T>(JsonSerializerOptions.Web), errors)
            : (default, errors);
    }
}

public sealed class BookMutations(BookCatalogDbContext db)
{
    public async Task<Book> CreateAsync(Book book, CancellationToken cancellationToken = default)
    {
        Validate(book);
        book.Id = 0;
        book.CreatedDate = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
        db.Books.Add(book);
        await db.SaveChangesAsync(cancellationToken);
        return book;
    }

    public async Task<Book?> UpdateAsync(int id, Book changes, CancellationToken cancellationToken = default)
    {
        Validate(changes);
        var book = await db.Books.FindAsync([id], cancellationToken);
        if (book is null)
        {
            return null;
        }

        book.Title = changes.Title;
        book.Author = changes.Author;
        book.ISBN = changes.ISBN;
        book.PublishedYear = changes.PublishedYear;
        book.IsActive = changes.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        return book;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var book = await db.Books.FindAsync([id], cancellationToken);
        if (book is null)
        {
            return false;
        }

        db.Books.Remove(book);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static void Validate(Book book)
    {
        var results = new List<ValidationResult>();
        if (!Validator.TryValidateObject(book, new ValidationContext(book), results, validateAllProperties: true))
        {
            var errors = results
                .SelectMany(result => result.MemberNames.Select(name => (name, result.ErrorMessage)))
                .GroupBy(result => JsonNamingPolicy.CamelCase.ConvertName(result.name))
                .ToDictionary(group => group.Key, group => group.Select(result => result.ErrorMessage!).ToArray());
            throw new BookValidationException(errors);
        }
    }
}
