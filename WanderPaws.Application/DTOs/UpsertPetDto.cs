namespace WanderPaws.Application.DTOs
{
    public class UpsertPetDto
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public int OwnerId { get; set; }
        public int PetTypeId { get; set; }
        public int BreedId { get; set; }
        public int GenderId { get; set; }
        public int AgeId { get; set; }
        public int SizeId { get; set; }
        public string ImageUrl { get; set; }
    }
}
