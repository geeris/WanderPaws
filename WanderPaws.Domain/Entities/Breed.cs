namespace WanderPaws.Domain.Entities
{
    public class Breed : BaseActiveEntity
    {
        public string Name { get; set; }
        public int PetTypeId { get; set; }

        public virtual PetType PetType { get; set; }
        public virtual ICollection<Pet> Pets { get; set; }
    }
}
