using Simulation_Ticket_16.Models.Base;

namespace Simulation_Ticket_16.Models
{
    public class Trainer: BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Job {  get; set; }
        public string? Image {  get; set; }
    }
}
