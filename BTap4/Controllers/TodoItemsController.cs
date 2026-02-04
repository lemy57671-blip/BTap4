using Microsoft.AspNetCore.Mvc;
using BTap4.Data;
using BTap4.Models;

namespace BTap4.Controllers
{
    public class TodoItemsController : Controller
    {
        public IActionResult Index()
        {
            var list = TodoStore.Items.OrderBy(x => x.Id).ToList();
            return View(list);
        }
        public IActionResult Details(int id)
        {
            var item = TodoStore.Items.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        
        public IActionResult Create()
        {
            return View();
        }

        
        [HttpPost]
        public IActionResult Create(TodoItem todo)
        {
            if (TodoStore.Items.Any(x => x.Id == todo.Id))
            {
                ModelState.AddModelError("Id", "Mã công việc đã tồn tại!");
                return View(todo);
            }

            TodoStore.Items.Add(todo);
            return RedirectToAction("Index");
        }

        
        public IActionResult Edit(int id)
        {
            var item = TodoStore.Items.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        
        [HttpPost]
        public IActionResult Edit(int id, TodoItem todo)
        {
            var item = TodoStore.Items.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();

            item.Name = todo.Name;
            item.IsDone = todo.IsDone;

            return RedirectToAction("Index");
        }

        // 5) Xoá - GET
        public IActionResult Delete(int id)
        {
            var item = TodoStore.Items.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var item = TodoStore.Items.FirstOrDefault(x => x.Id == id);
            if (item != null) TodoStore.Items.Remove(item);

            return RedirectToAction("Index");
        }
    }
}
