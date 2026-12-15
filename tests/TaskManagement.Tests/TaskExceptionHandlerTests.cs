using Microsoft.AspNetCore.Http;
using TaskManagement.Api.Tasks;

namespace TaskManagement.Tests;

public sealed class TaskExceptionHandlerTests
{
    [Fact]
    public async Task RecognizedErrorKeepsItsStatusWhenTheWriterDeclines()
    {
        var context = new DefaultHttpContext();
        var handler = new TaskExceptionHandler(new DecliningWriter());

        var handled = await handler.TryHandleAsync(context,
            new TaskProblem(StatusCodes.Status404NotFound, "Task could not be found."), CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(StatusCodes.Status404NotFound, context.Response.StatusCode);
    }

    private sealed class DecliningWriter : IProblemDetailsService
    {
        public ValueTask WriteAsync(ProblemDetailsContext context) => throw new NotSupportedException();

        public ValueTask<bool> TryWriteAsync(ProblemDetailsContext context) => ValueTask.FromResult(false);
    }
}
