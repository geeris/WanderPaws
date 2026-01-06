namespace WanderPaws.Application.DTOs
{
    public class UpsertPetListingDto
    {
        public int? Id { get; set; }
        public int TypeId { get; set; }
        public int UserId { get; set; }
        public int PetId { get; set; }
        public string Title { get; set; }
        public string Desription { get; set; }
        public int StatusId { get; set; }
        public string ImageUrl { get; set; }
    }
}
