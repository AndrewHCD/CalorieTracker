namespace CalorieTracker.Api.DTOs
{
    // OUTPUT DTO: a group, as the API sends it back
    // OwnerName and MemberCount are flat fields, so we don't send the whole User or the member list
    public class GroupDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // Members can share this code so other people can join
        public string InviteCode { get; set; } = string.Empty;

        public int OwnerId { get; set; }
        public string OwnerName { get; set; } = string.Empty;
        public int MemberCount { get; set; }

        // true = this is the primary group of the user who asked
        public bool IsPrimary { get; set; }
    }
}