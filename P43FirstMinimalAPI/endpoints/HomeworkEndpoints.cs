using P43FirstMinimalAPI.service;

namespace P43FirstMinimalAPI.endpoints;

public class HomeworkEndpoints
{

    public static IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/homework");

        group.MapGet("/task1",GetTodos);
        group.MapGet("/task2",GetTodo);
        group.MapPost("/task3",PostTodo);
        group.MapDelete("/task4",DeleteTodo);
        
        
        return endpoints;
    }

    private static async Task<IResult> GetTodos(TodoService todoService)
    {
        var todos = await todoService.GetAllAsync();
        return Results.Ok(todos);
    }

    private static async Task<IResult> GetTodo(TodoService todoService, int id)
    {
        var todo = await todoService.GetByIdAsync(id);
        
        
        
        return Results.Ok(todo);
    }

    private static async Task<IResult> PostTodo(TodoService todoService, string title, bool isDone)
    {
        var newTodo = await todoService.PostTodoAsync(title, isDone);
        return Results.Created($"/homework/task2?id={newTodo.Id}", newTodo); 
    }

    private static async Task<IResult> DeleteTodo(TodoService todoService, int id)
    {
         await todoService.DeleteTodoAsync(id);
        return Results.NoContent();
    }
    
}