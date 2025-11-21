using Microsoft.AspNetCore.Mvc;
using ToDoApp.Models;
using System.Collections.Generic;
using System.Linq;
using ToDoApp.Models;

namespace ToDoApp.Controllers
{
    public class ToDoController : Controller
    {
        private static List<ToDoItem> _tasks = new List<ToDoItem>();

        public IActionResult Index()
        {
            return View(_tasks);
        }

        [HttpPost]
        public IActionResult Add(string title)
        {
            if (!string.IsNullOrWhiteSpace(title))
            {
                int newId = _tasks.Count > 0 ? _tasks.Max(t => t.Id) + 1 : 1;
                _tasks.Add(new ToDoItem { Id = newId, Title = title, IsDone = false });
            }
            return RedirectToAction("Index");
        }

        public IActionResult MarkDone(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
                task.IsDone = !task.IsDone;
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
                _tasks.Remove(task);
            return RedirectToAction("Index");
        }
    }
}
