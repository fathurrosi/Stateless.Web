using Microsoft.AspNetCore.Mvc;
using Stateless.Web.Enums;
using Stateless.Web.Models;
using Stateless.Web.Services;
using System;
using System.Reflection.Metadata;
using Stateless;
namespace Stateless.Web.Controllers
{
    public class DocumentsController : Controller
    {
        private readonly AppDbContext _db;
        private readonly DocumentWorkflowService _workflow;
        private readonly IWebHostEnvironment _env;

        public DocumentsController(AppDbContext db, DocumentWorkflowService workflow, IWebHostEnvironment env)
        {
            _db = db;
            _workflow = workflow;
            _env = env;
        }

        public IActionResult Index()
        {
            return View(_db.Documents.ToList());
        }

        public IActionResult Details(int id)
        {
            var doc = _db.Documents.Find(id);

            var history = _db.DocumentStateHistories
                .Where(x => x.DocumentId == id)
                .OrderByDescending(x => x.ChangedAt)
                .ToList();

            ViewBag.History = history;

            return View(doc);
        }

        // GET: /Documents/Edit/1
        public IActionResult Edit(int id)
        {
            var doc = _db.Documents.FirstOrDefault(x => x.Id == id);
            if (doc == null) return NotFound();

            return View(doc);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Models.Document model, IFormFile file)
        {
            var doc = _db.Documents.FirstOrDefault(x => x.Id == id);
            if (doc == null) return NotFound();

            doc.Title = model.Title;
            doc.Content = model.Content;
            doc.UpdatedAt = DateTime.Now;

            if (file != null)
            {
                string uploadFolder = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploadFolder))
                    Directory.CreateDirectory(uploadFolder);

                string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                string filePath = Path.Combine(uploadFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                doc.FileName = file.FileName;
                doc.FilePath = "/uploads/" + fileName;
                doc.FileContentType = file.ContentType;
            }

            _db.SaveChanges();
            _workflow.MoveAsync(id, DocumentTrigger.SubmitForReview, User.Identity.Name);
            return RedirectToAction("Index");
        }

        public IActionResult Create() => View();

        // POST: Documents/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Models.Document model, IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                string uploadFolder = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploadFolder))
                    Directory.CreateDirectory(uploadFolder);

                string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                string filePath = Path.Combine(uploadFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                model.FileName = file.FileName;
                model.FilePath = "/uploads/" + fileName;
                model.FileContentType = file.ContentType;
            }

            model.CreatedAt = DateTime.Now;
            model.UpdatedAt = DateTime.Now;

            _db.Documents.Add(model);
            await _db.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // ---- WORKFLOW ACTIONS ----
        public async Task<IActionResult> Submit(int id)
        {
            await _workflow.MoveAsync(id, DocumentTrigger.SubmitForReview, User.Identity.Name);
            return RedirectToAction("Details", new { id });
        }

        public async Task<IActionResult> Approve(int id)
        {
            await _workflow.MoveAsync(id, DocumentTrigger.Approve, User.Identity.Name);
            return RedirectToAction("Details", new { id });
        }

        public async Task<IActionResult> Reject(int id)
        {
            await _workflow.MoveAsync(id, DocumentTrigger.Reject, User.Identity.Name);
            return RedirectToAction("Details", new { id });
        }

        public async Task<IActionResult> Revise(int id)
        {
            await _workflow.MoveAsync(id, DocumentTrigger.Revise, User.Identity.Name);
            return RedirectToAction("Details", new { id });
        }
    }
}
