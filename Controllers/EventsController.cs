using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EventManager.Data;
using EventManager.Models;
using System.Linq;

namespace EventManager.Controllers
{
    [Authorize] // This fulfills your "Authentication" requirement
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. GET: Events (View All)
        public IActionResult Index()
        {
            var eventList = _context.Events.ToList();
            return View(eventList);
        }

        // 2. GET: Events/Create (Show Form)
        public IActionResult Create()
        {
            return View();
        }

        // 3. POST: Events/Create (Save Data)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Event ev)
        {
            if (ModelState.IsValid)
            {
                _context.Events.Add(ev);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(ev);
        }

        // 4. POST: Events/Delete/5
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var ev = _context.Events.Find(id);
            if (ev != null)
            {
                _context.Events.Remove(ev);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Events/Edit/5
        public IActionResult Edit(int id)
        {
            var ev = _context.Events.Find(id);
            if (ev == null) return NotFound();
            return View(ev);
        }

        // POST: Events/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Event ev)
        {
            if (id != ev.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(ev);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(ev);
        }
    }
}