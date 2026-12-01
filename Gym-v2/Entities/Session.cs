namespace Gym_v2.Entities
{
    public class Session : BaseEntity
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Description { get; set; } = default!;
        public int TrainerId { get; set; }
        public Trainer Trainer { get; set; } = default!;
        public int Capacity { get; set; }
    }
}
