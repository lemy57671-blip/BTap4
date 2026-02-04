using System.ComponentModel.DataAnnotations;

namespace BTap4.Models
{
    public class TodoItem
    {
        public int Id { get; set; }          // Mã công việc
        public string Name { get; set; } = ""; // Tên công việc
        public bool IsDone { get; set; }     // Trạng thái hoàn thành
    }
}
