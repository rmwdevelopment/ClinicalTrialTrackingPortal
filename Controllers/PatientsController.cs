using ClinicalTrialTrackingPortal.Data;
using ClinicalTrialTrackingPortal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicalTrialTrackingPortal.Controllers;

[Authorize]
public class PatientsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search)
    {
        var term = search?.Trim() ?? "";
        ViewBag.Search = term;
        return View(await db.Patients.AsNoTracking()
            .Where(p => EF.Functions.Like(
                p.PatientId + " " + p.FirstName + " " + p.LastName + " " + p.Trial + " " + p.Status,
                $"%{term}%"))
            .ToListAsync());
    }

    public IActionResult Create() => View("Form", new Patient());

    [HttpPost]
    public async Task<IActionResult> Create(Patient patient)
    {
        if (await db.Patients.AnyAsync(p => p.PatientId == patient.PatientId))
            ModelState.AddModelError("PatientId", "That ID is already in use.");
        if (!ModelState.IsValid) return View("Form", patient);

        db.Patients.Add(patient);
        await db.SaveChangesAsync();
        TempData["Message"] = "Patient registered.";
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Edit(string id)
    {
        var patient = await db.Patients.FindAsync(id);
        if (patient == null) return NotFound();
        ViewBag.IsEdit = true;
        return View("Form", patient);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(string id, Patient patient)
    {
        var existing = await db.Patients.FindAsync(id);
        if (existing == null) return NotFound();
        ViewBag.IsEdit = true;
        if (!ModelState.IsValid) return View("Form", patient);

        patient.PatientId = existing.PatientId;
        patient.CreatedDate = existing.CreatedDate;
        db.Entry(existing).CurrentValues.SetValues(patient);
        await db.SaveChangesAsync();
        TempData["Message"] = "Patient updated.";
        return RedirectToAction("Index");
    }
}