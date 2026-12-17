using ClinicalTrialTrackingPortal.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicalTrialTrackingPortal.Controllers
{
    [Authorize]
    public class HomeController(AppDbContext db) : Controller
    {
        public async Task<IActionResult> Index() =>
            View(await db.Patients.AsNoTracking().ToListAsync());

        // Demo: triggers an error to show the error page.
        public IActionResult Crash() => throw new InvalidOperationException("Demo error");

        [AllowAnonymous, IgnoreAntiforgeryToken]
        public IActionResult Error() => View();
    }
}
