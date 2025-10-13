namespace WanderPaws.Domain.Entities
{
    public class PetSize : BaseActiveEntity
    {
        public string Name { get; set; }

        public virtual ICollection<Pet> Pets { get; set; }
    }
}
