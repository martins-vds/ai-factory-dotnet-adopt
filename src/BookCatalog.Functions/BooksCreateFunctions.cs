using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;

namespace BookCatalog.Functions;

public sealed class BooksCreateFunctions(BookMutations mutations)
{
    [Function(nameof(CreateBook))]
    public async Task<IActionResult> CreateBook(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = "books")] HttpRequest request,
        CancellationToken cancellationToken)
    {
        CreateBookRequest? input;
        Dictionary<string, string[]> bindingErrors;
        try
        {
            var parsed = await BookRequestJson.ReadAsync<CreateBookRequest>(request.Body, cancellationToken);
            input = parsed.Input;
            bindingErrors = parsed.Errors;
        }
        catch (JsonException)
        {
            return InvalidJson();
        }

        if (input is null)
        {
            return InvalidJson();
        }

        try
        {
            var book = new Book
            {
                Title = input.Title!,
                Author = input.Author!,
                ISBN = input.ISBN,
                PublishedYear = input.PublishedYear,
                IsActive = input.IsActive
            };
            if (bindingErrors.Count > 0)
            {
                try
                {
                    BookMutations.Validate(book);
                }
                catch (BookValidationException validationException)
                {
                    foreach (var (name, errors) in validationException.Errors)
                    {
                        bindingErrors.TryAdd(JsonNamingPolicy.CamelCase.ConvertName(name), errors);
                    }
                }
                throw new BookValidationException(bindingErrors);
            }
            var created = await mutations.CreateAsync(book, cancellationToken);
            return new CreatedResult($"/api/books/{created.Id}", created);
        }
        catch (BookValidationException exception)
        {
            var problem = new ValidationProblemDetails(exception.Errors.ToDictionary(
                error => JsonNamingPolicy.CamelCase.ConvertName(error.Key), error => error.Value))
            {
                Status = StatusCodes.Status400BadRequest
            };
            return new ProblemResult(problem);
        }
    }

    private static BadRequestObjectResult InvalidJson()
    {
        return new ProblemResult(new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Invalid JSON request body."
        });
    }

    private sealed class ProblemResult : BadRequestObjectResult
    {
        private readonly ProblemDetails problem;

        public ProblemResult(ProblemDetails problem) : base(problem)
        {
            this.problem = problem;
            ContentTypes.Add("application/problem+json");
        }

        public override async Task ExecuteResultAsync(ActionContext context)
        {
            var response = context.HttpContext.Response;
            response.StatusCode = StatusCodes.Status400BadRequest;
            response.ContentType = "application/problem+json";
            await JsonSerializer.SerializeAsync(response.Body, problem, problem.GetType(),
                JsonSerializerOptions.Web, context.HttpContext.RequestAborted);
        }
    }

    private sealed class CreateBookRequest
    {
        public string? Title { get; set; }
        public string? Author { get; set; }
        public string? ISBN { get; set; }
        public int? PublishedYear { get; set; }
        public bool IsActive { get; set; }
    }
}
