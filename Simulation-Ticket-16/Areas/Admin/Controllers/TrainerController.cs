using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Simulation_Ticket_16.Areas.Admin.ViewModels;
using Simulation_Ticket_16.DAL;
using Simulation_Ticket_16.Utilities.Extensions;
using Simulation_Ticket_16.Utilities.Enums;
using System.Threading.Tasks;
using Simulation_Ticket_16.Models;

namespace Simulation_Ticket_16.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TrainerController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        public TrainerController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            /*List<TrainerVM> trainerVM = await _context.Trainers.Select(t=>new TrainerVM
            {
                Name = t.Name,
                Job = t.Job,
                Description = t.Description,
                Image = t.Image
            }) .ToListAsync();*/
            List<Trainer> trainers = await _context.Trainers.ToListAsync();
            return View(trainers);
        }
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerVM createTrainerVM)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            if (!createTrainerVM.Photo.ValidateType("image/"))
            {
                ModelState.AddModelError("Photo", "Faylın tipi şəkil olmalıdır!");
                return View();
            }
            if (createTrainerVM.Photo.ValidateSize(10, FileSize.MB))
            {
                ModelState.AddModelError("Photo", "Faylın ölçüsü maksimum 2MB olmalıdır!");
                return View();
            }
            Trainer trainer = new Trainer()
            {
                Name=createTrainerVM.Name,
                Job = createTrainerVM.Job,
                Description = createTrainerVM.Description,
                Image = await createTrainerVM.Photo.CreateFile(_env.WebRootPath,"images"),
            };
            await _context.Trainers.AddAsync(trainer);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Update(int? id)
        {
            if(id==null || id < 1)
            {
                return BadRequest();
            }
            Trainer trainer = await _context.Trainers.FirstOrDefaultAsync(t => t.Id == id);
            if(trainer == null)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                return View(trainer);
            }
            UpdateTrainerVM updateTrainerVM = new UpdateTrainerVM()
            {
                Name = trainer.Name,
                Job = trainer.Job,
                Description = trainer.Description,
                Image = trainer.Image
            };
            return View(updateTrainerVM);
        }
        [HttpPost]
        public async Task<IActionResult> Update(int? id, UpdateTrainerVM updateTrainerVM)
        {
            if (!ModelState.IsValid)
            {
                return View(updateTrainerVM);
            }
            Trainer trainer = await _context.Trainers.FirstOrDefaultAsync(t => t.Id == id);
            if(updateTrainerVM.Photo is not  null)
            {
                if (!updateTrainerVM.Photo.ValidateType("image/"))
                {
                    ModelState.AddModelError("Photo", "Faylın tipi şəkil olmalıdır!");
                    return View();
                }
                if (updateTrainerVM.Photo.ValidateSize(10, FileSize.MB))
                {
                    ModelState.AddModelError("Photo", "Faylın ölçüsü maksimum 2MB olmalıdır!");
                    return View();
                }
                string fileName = await updateTrainerVM.Photo.CreateFile(_env.WebRootPath, "images");
                trainer.Image = fileName;
            }
            trainer.Name=updateTrainerVM.Name;
            trainer.Job=updateTrainerVM.Job;
            trainer.Description=updateTrainerVM.Description;
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }
            Trainer trainer = await _context.Trainers.FirstOrDefaultAsync(t => t.Id == id);
            if (trainer == null)
            {
                return NotFound();
            }
            return View(trainer);
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }
            Trainer trainer = await _context.Trainers.FirstOrDefaultAsync(t => t.Id == id);
            if (trainer == null)
            {
                return NotFound();
            }
            trainer.Image.DeleteFile(_env.WebRootPath,"images");
            _context.Trainers.Remove(trainer);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
