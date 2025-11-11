namespace WanderPaws.Application.DTOs
{
    public class PetDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? OwnerId { get; set; }
        public string OwnerName { get; set; }
        public int PetTypeId { get; set; }
        public string PetType { get; set; }
        public int BreedId { get; set; }
        public string Breed { get; set; }
        public int GenderId { get; set; }
        public string Gender { get; set; }
        public int AgeId { get; set; }
        public string Age { get; set; }
        public int SizeId { get; set; }
        public string Size { get; set; }
        public string ImageUrl { get; set; }
        public string QrCodeBase64 { get; set; }
    }
}
