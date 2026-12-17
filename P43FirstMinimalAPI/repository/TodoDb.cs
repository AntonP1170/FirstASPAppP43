using Microsoft.EntityFrameworkCore;
using P43FirstMinimalAPI.model;

namespace P43FirstMinimalAPI.repository;

public class TodoDb:DbContext
{
    public TodoDb(DbContextOptions<TodoDb> options):base(options){}
    
    public DbSet<Todo> Todos => Set<Todo>();
}