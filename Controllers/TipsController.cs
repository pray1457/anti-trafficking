using HotspotAndTips.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HotspotAndTips.Models;
using System.Diagnostics;

namespace HotspotAndTips.Controllers
{
    public class TipsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TipsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> UserTips()
        {
            var tips = await _context.UserTips.Include(t => t.State).ToListAsync();
            return View(tips);
        }

        public IActionResult Add()
        {
            // Fetch states from the database
            ViewBag.States = new SelectList(_context.States.ToList(), "StateId", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(UserTips userTip)
        {
            Console.WriteLine("Add action called!"); // First line

            if (userTip == null)
            {
                Console.WriteLine("userTip is null!");
            }
            else
            {
                Console.WriteLine($"StateId: {userTip.StateId}, TipContent: {userTip.TipContent}");
            }

            if (ModelState.IsValid)
            {
                Console.WriteLine("ModelState is valid!");
                Debug.WriteLine($"{userTip.StateId} {userTip.TipContent}"); // Debug line
                try
                {
                    _context.Add(userTip);
                    await _context.SaveChangesAsync();
                    Console.WriteLine("Tip saved successfully!");
                    return RedirectToAction(nameof(UserTips));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error saving tip: {ex}");
                    ModelState.AddModelError("", "An error occurred while saving. Please try again.");
                }
            }
            else
            {
                Console.WriteLine("ModelState is NOT valid!");
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine($"  - {error.ErrorMessage}");
                }
            }

            ViewBag.States = new SelectList(_context.States, "StateId", "Name", userTip.StateId);
            return View(userTip);
        }
        


        public async Task<IActionResult> Edit(int id)
        {
            var userTip = await _context.UserTips.FindAsync(id);
            if (userTip == null)
            {
                return NotFound();
            }
            // Fetch states from the database
            ViewBag.States = new SelectList(_context.States.ToList(), "StateId", "Name", userTip.StateId);
            return View(userTip);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UserTips userTip)
        {
            // ... (your existing Edit post logic)

            // Fetch states from the database for the ViewBag in case of errors
            ViewBag.States = new SelectList(_context.States.ToList(), "StateId", "Name", userTip.StateId);
            return View(userTip);
        }

        // ... (your other action methods)
    }
}