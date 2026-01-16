using Microsoft.AspNetCore.Identity;

namespace Simulation_Ticket_16.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; }
    }
}
