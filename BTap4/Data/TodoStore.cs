using BTap4.Models;

namespace BTap4.Data
{
    public class TodoStore
    {
        public static List<TodoItem> Items = new List<TodoItem>()
        {
            new TodoItem { Id = 1, Name = "Đi chợ", IsDone = true },
            new TodoItem { Id = 2, Name = "Chơi thể thao", IsDone = false },
            new TodoItem { Id = 3, Name = "Chơi game", IsDone = false },
            new TodoItem { Id = 4, Name = "Học bài", IsDone = true },
        };
    }
}
