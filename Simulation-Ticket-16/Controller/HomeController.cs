using Microsoft.AspNetCore.Mvc;
using Simulation_Ticket_16.DAL;
using Simulation_Ticket_16.Models;

namespace Simulation_Ticket_16.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            List<Trainer> trainers =  _context.Trainers.ToList();
            return View(trainers);
        }
    }
}
