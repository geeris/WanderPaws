namespace WanderPaws.Application.DTOs
{
    public class PetLookupDto
    {
        public List<PetTypeDto> PetTypes { get; set; }
        public List<BreedDto> Breeds { get; set; }
        public List<PetSizeDto> Sizes { get; set; }
        public List<PetGenderDto> Genders { get; set; }
        public List<PetAgeDto> Ages { get; set; }
    }

    public class BaseLookupDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class PetTypeDto : BaseLookupDto
    {

    }

    public class BreedDto : BaseLookupDto
    {

    }

    public class PetSizeDto : BaseLookupDto
    {

    }

    public class PetGenderDto : BaseLookupDto
    {

    }

    public class PetAgeDto : BaseLookupDto
    {

    }
}
