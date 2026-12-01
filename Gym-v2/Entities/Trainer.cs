using Gym_v2.Entities.Enums;

namespace Gym_v2.Entities
{
    public class Trainer : GymUser
    {
        public Specialities Speciality { get; set; } 
        public ICollection<Session> Sessions { get; set; } = default!;
    }
}
