using Microsoft.EntityFrameworkCore;
using P43FirstMinimalAPI.model;
using P43FirstMinimalAPI.repository;

namespace P43FirstMinimalAPI.service;

public class TodoService
{
    private readonly TodoDb _context;

    public TodoService(TodoDb context)
    {
        _context = context;
    }

    public async Task<List<Todo>> GetAllAsync()
    {
        var todos  = await _context.Todos.ToListAsync();
        return todos;
    }

    public async Task<Todo> GetByIdAsync(int id)
    {
        var todo =  await _context.Todos.FindAsync(id);
        if (todo == null)
        {
            return null;
        }

        return todo;
    }

    public async Task<Todo> PostTodoAsync(string title,bool isDone)
    {
        var newTodo = new Todo
        {
            Title = title,
            IsDone = isDone,
        };
        await _context.Todos.AddAsync(newTodo);
        await _context.SaveChangesAsync();
        return newTodo;
    }

    public async Task DeleteTodoAsync(int id)
    {
        var deletedRows = await _context.Todos.Where(t => t.Id == id).ExecuteDeleteAsync();
        if (deletedRows == 0)
        {
            throw new KeyNotFoundException();
        }
    }
}