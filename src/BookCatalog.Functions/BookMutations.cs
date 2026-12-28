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
    public static void ThrowIfBindingErrors(Book book, Dictionary<string, string[]> bindingErrors)
    {
        if (bindingErrors.Count == 0)
        {
            return;
        }

        try
        {
            BookMutations.Validate(book);
        }
        catch (BookValidationException exception)
        {
            foreach (var (name, errors) in exception.Errors)
            {
                bindingErrors.TryAdd(JsonNamingPolicy.CamelCase.ConvertName(name), errors);
            }
        }
        throw new BookValidationException(bindingErrors);
    }

    public static Dictionary<string, string[]> ToJsonErrors(
        IReadOnlyDictionary<string, string[]> errors) =>
        errors.ToDictionary(error => JsonNamingPolicy.CamelCase.ConvertName(error.Key), error => error.Value);

    public static async Task<(T? Input, Dictionary<string, string[]> Errors)> ReadAsync<T>(
        Stream body, CancellationToken cancellationToken)
    {
        using var document = await JsonDocument.ParseAsync(body, cancellationToken: cancellationToken);
        var errors = new Dictionary<string, string[]>();
        var invalidFields = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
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
                    invalidFields.Add(property.Name);
                }
            }
        }

        if (errors.Count == 0)
        {
            return (document.RootElement.Deserialize<T>(JsonSerializerOptions.Web), errors);
        }

        using var buffer = new MemoryStream();
        using (var writer = new Utf8JsonWriter(buffer))
        {
            writer.WriteStartObject();
            foreach (var property in document.RootElement.EnumerateObject())
            {
                if (!invalidFields.Contains(property.Name))
                {
                    property.WriteTo(writer);
                }
            }
            writer.WriteEndObject();
        }
        return (JsonSerializer.Deserialize<T>(buffer.ToArray(), JsonSerializerOptions.Web), errors);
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

    internal static void Validate(Book book)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(book, new ValidationContext(book), results, validateAllProperties: true);
        var errors = new Dictionary<string, string[]>();
        foreach (var group in results
            .SelectMany(result => result.MemberNames.Select(name => (name, result.ErrorMessage)))
            .GroupBy(result => result.name))
        {
            errors.TryAdd(group.Key, group.Select(result => result.ErrorMessage!).ToArray());
        }
        if (errors.Count > 0)
        {
            throw new BookValidationException(errors);
        }
    }
}
