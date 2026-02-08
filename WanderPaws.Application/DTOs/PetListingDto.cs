namespace WanderPaws.Application.DTOs
{
    public class PetListingDto
    {
        public int Id { get; set; }
        public int TypeId { get; set; }
        public string TypeName { get; set; }
        public UserDto UserDetails { get; set; }
        public PetDto PetDetails { get; set; }
        public string Title { get; set; }
        public string Desription { get; set; }
        public int StatusId { get; set; }
        public string StatusName { get; set; }
        public string ImageUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }
    }
}
