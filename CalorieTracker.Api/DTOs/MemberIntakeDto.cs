namespace CalorieTracker.Api.DTOs
{
    // OUTPUT DTO: what one group member ate on a day
    // Summary has the totals (calories, protein, etc), and Logs has each food they ate
    public class MemberIntakeDto
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsOwner { get; set; }

        public DailySummaryDto Summary { get; set; } = new DailySummaryDto();
        public List<FoodLogDto> Logs { get; set; } = new List<FoodLogDto>();
    }
}