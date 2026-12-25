namespace ACTS.API.Business.Dtos
{
    public class AstronautDutyDTO
    {
        public required string Name { get; set; }
        public required string Rank { get; set; }
        public required string DutyTitle { get; set; }
        public DateTime DutyStartDate { get; set; }
        public DateTime? DutyEndDate { get; set; }
    }
}
