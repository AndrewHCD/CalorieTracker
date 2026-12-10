using CalorieTracker.Api.DTOs;

namespace CalorieTracker.Api.Services
{
    // The list of what the group service can do (the controller only knows about this list)
    // When a rule fails the service throws an error, and the controller turns it into a status code:
    // ArgumentException = 400, InvalidOperationException = 409, UnauthorizedAccessException = 403
    // A "requestingUserId" is the user who is asking, used to check they are allowed
    public interface IGroupService
    {
        Task<GroupDto> CreateAsync(CreateGroupDto dto);
        Task<GroupDto> JoinAsync(JoinGroupDto dto);
        Task<List<GroupDto>?> GetByUserAsync(int userId);                                              // null = user not found
        Task<GroupDto?> GetByIdAsync(int groupId, int requestingUserId);                               // null = group not found
        Task<List<GroupMemberDto>?> GetMembersAsync(int groupId, int requestingUserId);                // null = group not found
        Task<List<MemberIntakeDto>?> GetIntakeAsync(int groupId, int requestingUserId, DateTime date); // null = group not found
        Task<bool> RemoveMemberAsync(int groupId, int memberUserId, int requestingUserId);                // false = group or member not found
        Task<GroupDto?> GetPrimaryAsync(int userId);                                // null = the user is in no groups
        Task<bool> SetPrimaryAsync(int groupId, int userId);                        // false = group not found
        Task<MemberDashboardDto?> GetMemberDashboardAsync(int groupId, int memberUserId, int requestingUserId, DateTime date); // null = group or member not found
        Task<bool> DeleteAsync(int groupId, int requestingUserId);                                     // false = group not found
    }
}