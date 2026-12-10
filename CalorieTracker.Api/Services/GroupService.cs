using System.Security.Cryptography;
using CalorieTracker.Api.Data;
using CalorieTracker.Api.DTOs;
using CalorieTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CalorieTracker.Api.Services
{
    // Business rules for groups: invite codes, joining, and what the owner is allowed to do.
    public class GroupService : IGroupService
    {
        private readonly AppDbContext _context;

        // We reuse the food log service to get each member's daily totals,
        // so the percentage math is written in one place only
        private readonly IFoodLogService _foodLogService;
        private readonly IGoalService _goalService;

        public GroupService(AppDbContext context, IFoodLogService foodLogService, IGoalService goalService)
        {
            _context = context;
            _foodLogService = foodLogService;
            _goalService = goalService;
        }

        public async Task<GroupDto> CreateAsync(CreateGroupDto dto)
        {
            // Business rule: the user must exist
            bool userExists = await _context.Users.AnyAsync(u => u.Id == dto.UserId);
            if (!userExists)
            {
                throw new ArgumentException("User does not exist.");
            }

            // Business rule: an owner can't have two groups with the same name
            bool nameTaken = await _context.Groups.AnyAsync(g => g.OwnerId == dto.UserId && g.Name == dto.Name);
            if (nameTaken)
            {
                throw new InvalidOperationException("You already own a group with the same name.");
            }

            // The server makes the invite code, the client never chooses it
            string inviteCode = await GenerateUniqueInviteCodeAsync();

            var group = new Group
            {
                Name = dto.Name,
                InviteCode = inviteCode,
                OwnerId = dto.UserId
            };

            // The owner is also a member of their own group
            group.Members.Add(new GroupMember
            {
                UserId = dto.UserId,
                JoinedAt = DateTime.Now
            });

            _context.Groups.Add(group);
            await _context.SaveChangesAsync();

            // Read the group back as a DTO (so we get the owner name and member count)
            return await GroupDtos().FirstAsync(g => g.Id == group.Id);
        }

        public async Task<GroupDto> JoinAsync(JoinGroupDto dto)
        {
            // Business rule: the user must exist
            bool userExists = await _context.Users.AnyAsync(u => u.Id == dto.UserId);
            if (!userExists)
            {
                throw new ArgumentException("User does not exist.");
            }

            // Business rule: you need a valid invite code to join
            // Codes are all capitals, so we make the typed code capitals too
            string code = dto.InviteCode.Trim().ToUpper();
            var group = await _context.Groups.FirstOrDefaultAsync(g => g.InviteCode == code);
            if (group == null)
            {
                throw new ArgumentException("Invite code is not valid.");
            }

            // Business rule: you can't join the same group twice
            bool alreadyMember = await _context.GroupMembers
                .AnyAsync(gm => gm.GroupId == group.Id && gm.UserId == dto.UserId);
            if (alreadyMember)
            {
                throw new InvalidOperationException("You are already a member of this group.");
            }

            _context.GroupMembers.Add(new GroupMember
            {
                GroupId = group.Id,
                UserId = dto.UserId,
                JoinedAt = DateTime.Now
            });
            await _context.SaveChangesAsync();

            return await GroupDtos().FirstAsync(g => g.Id == group.Id);
        }

        public async Task<List<GroupDto>?> GetByUserAsync(int userId)
        {
            var groups = await GetGroupsOfUserAsync(userId);
            if (groups == null)
            {
                return null;
            }

            // Mark which one is the primary group
            int? primaryId = await GetPrimaryGroupIdAsync(userId);
            foreach (var group in groups)
            {
                group.IsPrimary = group.Id == primaryId;
            }

            return groups;
        }

        // Helper: the groups a user belongs to, sorted by name (without the primary mark)
        private async Task<List<GroupDto>?> GetGroupsOfUserAsync(int userId)
        {
            bool userExists = await _context.Users.AnyAsync(u => u.Id == userId);
            if (!userExists)
            {
                return null;
            }

            // The ids of every group this user is a member of
            var groupIds = _context.GroupMembers
                .Where(gm => gm.UserId == userId)
                .Select(gm => gm.GroupId);

            return await GroupDtos()
                .Where(g => groupIds.Contains(g.Id))
                .OrderBy(g => g.Name)
                .ToListAsync();
        }

        public async Task<GroupDto?> GetByIdAsync(int groupId, int requestingUserId)
        {
            var group = await GroupDtos().FirstOrDefaultAsync(g => g.Id == groupId);
            if (group == null)
            {
                return null;
            }

            // Business rule: only members can see a group
            await EnsureIsMemberAsync(groupId, requestingUserId);

            return group;
        }

        public async Task<List<GroupMemberDto>?> GetMembersAsync(int groupId, int requestingUserId)
        {
            bool groupExists = await _context.Groups.AnyAsync(g => g.Id == groupId);
            if (!groupExists)
            {
                return null;
            }

            await EnsureIsMemberAsync(groupId, requestingUserId);

            return await _context.GroupMembers
                .Where(gm => gm.GroupId == groupId)
                .OrderBy(gm => gm.JoinedAt)
                .Select(gm => new GroupMemberDto
                {
                    UserId = gm.UserId,
                    Name = gm.User.Name,
                    IsOwner = gm.UserId == gm.Group.OwnerId,
                    JoinedAt = gm.JoinedAt
                })
                .ToListAsync();
        }

        public async Task<List<MemberIntakeDto>?> GetIntakeAsync(int groupId, int requestingUserId, DateTime date)
        {
            bool groupExists = await _context.Groups.AnyAsync(g => g.Id == groupId);
            if (!groupExists)
            {
                return null;
            }

            // Business rule: only members can see what the group ate
            await EnsureIsMemberAsync(groupId, requestingUserId);

            var members = await _context.GroupMembers
                .Where(gm => gm.GroupId == groupId)
                .OrderBy(gm => gm.User.Name)
                .Select(gm => new
                {
                    gm.UserId,
                    gm.User.Name,
                    IsOwner = gm.UserId == gm.Group.OwnerId
                })
                .ToListAsync();

            // For each member, ask the food log service for their totals and their foods for that day
            var result = new List<MemberIntakeDto>();
            foreach (var member in members)
            {
                var summary = await _foodLogService.GetDailySummaryAsync(member.UserId, date);
                var logs = await _foodLogService.GetByDateAsync(member.UserId, date);

                result.Add(new MemberIntakeDto
                {
                    UserId = member.UserId,
                    Name = member.Name,
                    IsOwner = member.IsOwner,
                    Summary = summary ?? new DailySummaryDto(),
                    Logs = logs ?? new List<FoodLogDto>()
                });
            }

            return result;
        }

        public async Task<bool> RemoveMemberAsync(int groupId, int memberUserId, int requestingUserId)
        {
            var group = await _context.Groups.FindAsync(groupId);
            if (group == null)
            {
                return false;
            }

            var membership = await _context.GroupMembers
                .FirstOrDefaultAsync(gm => gm.GroupId == groupId && gm.UserId == memberUserId);
            if (membership == null)
            {
                return false;
            }

            // Business rule: the owner can't leave or be removed
            // (the group needs a leader, so the owner deletes the group instead)
            if (memberUserId == group.OwnerId)
            {
                throw new InvalidOperationException("The owner can't be removed or leave the group. Delete the group instead.");
            }

            // Business rule: a member can remove themselves (leave the group),
            // but only the owner can remove somebody else
            if (requestingUserId != memberUserId && requestingUserId != group.OwnerId)
            {
                throw new UnauthorizedAccessException("Only the group owner can remove other members.");
            }

            _context.GroupMembers.Remove(membership);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<GroupDto?> GetPrimaryAsync(int userId)
        {
            int? groupId = await GetPrimaryGroupIdAsync(userId);
            if (groupId == null)
            {
                return null;
            }

            var group = await GroupDtos().FirstAsync(g => g.Id == groupId.Value);
            group.IsPrimary = true;
            return group;
        }

        public async Task<bool> SetPrimaryAsync(int groupId, int userId)
        {
            bool groupExists = await _context.Groups.AnyAsync(g => g.Id == groupId);
            if (!groupExists)
            {
                return false;
            }

            // Business rule: you can only make a group primary if you are a member of it
            await EnsureIsMemberAsync(groupId, userId);

            // Only one group can be primary, so every membership of this user is updated at once
            var memberships = await _context.GroupMembers
                .Where(gm => gm.UserId == userId)
                .ToListAsync();

            foreach (var membership in memberships)
            {
                membership.IsPrimary = membership.GroupId == groupId;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<MemberDashboardDto?> GetMemberDashboardAsync(int groupId, int memberUserId, int requestingUserId, DateTime date)
        {
            bool groupExists = await _context.Groups.AnyAsync(g => g.Id == groupId);
            if (!groupExists)
            {
                return null;
            }

            // Business rule: only members of the group can look at another member's dashboard
            await EnsureIsMemberAsync(groupId, requestingUserId);

            // The person being looked at must be in the same group
            var member = await _context.GroupMembers
                .Where(gm => gm.GroupId == groupId && gm.UserId == memberUserId)
                .Select(gm => new { gm.UserId, gm.User.Name })
                .FirstOrDefaultAsync();

            if (member == null)
            {
                return null;
            }

            // Reuse the food log and goal services, so the numbers are the same ones the member sees
            var summary = await _foodLogService.GetDailySummaryAsync(memberUserId, date);
            var logs = await _foodLogService.GetByDateAsync(memberUserId, date);
            var week = await _foodLogService.GetWeekAsync(memberUserId);
            var goal = await _goalService.GetActiveByUserAsync(memberUserId);

            return new MemberDashboardDto
            {
                UserId = member.UserId,
                Name = member.Name,
                Summary = summary ?? new DailySummaryDto(),
                Logs = logs ?? new List<FoodLogDto>(),
                Week = week ?? new List<DailySummaryDto>(),
                GoalType = goal?.Type,
                TargetProtein = goal?.TargetProtein
            };
        }

        // Helper: finds the id of a users primary group.
        // It is the group they marked as primary. If none is marked (or the marked one is gone),
        // it is the first group they joined, so a user with one group always has that one.
        private async Task<int?> GetPrimaryGroupIdAsync(int userId)
        {
            var memberships = await _context.GroupMembers
                .Where(gm => gm.UserId == userId)
                .OrderBy(gm => gm.JoinedAt)
                .Select(gm => new { gm.GroupId, gm.IsPrimary })
                .ToListAsync();

            if (memberships.Count == 0)
            {
                return null;
            }

            var marked = memberships.FirstOrDefault(m => m.IsPrimary);
            return marked != null ? marked.GroupId : memberships[0].GroupId;
        }

        public async Task<bool> DeleteAsync(int groupId, int requestingUserId)
        {
            var group = await _context.Groups.FindAsync(groupId);
            if (group == null)
            {
                return false;
            }

            // Business rule: only the owner can delete the group
            if (group.OwnerId != requestingUserId)
            {
                throw new UnauthorizedAccessException("Only the group owner can delete the group.");
            }

            // The groups members are deleted with it (the database does this automatically) like cascade
            _context.Groups.Remove(group);
            await _context.SaveChangesAsync();
            return true;
        }

        // Helper: a query that builds GroupDtos straight from the database
        // Select() works out the owner name and the member count in the database,
        // so we don't need to load the whole owner or the whole member list
        private IQueryable<GroupDto> GroupDtos()
        {
            return _context.Groups.Select(g => new GroupDto
            {
                Id = g.Id,
                Name = g.Name,
                InviteCode = g.InviteCode,
                OwnerId = g.OwnerId,
                OwnerName = g.Owner.Name,
                MemberCount = g.Members.Count
            });
        }

        // Helper: stops the request if the user is not a member of the group
        // The controller turns this into a 403 Forbidden
        private async Task EnsureIsMemberAsync(int groupId, int userId)
        {
            bool isMember = await _context.GroupMembers
                .AnyAsync(gm => gm.GroupId == groupId && gm.UserId == userId);
            if (!isMember)
            {
                throw new UnauthorizedAccessException("You are not a member of this group.");
            }
        }

        // Helper: makes a random 8 character invite code
        // It leaves out the letters I and O and the numbers 0 and 1, because they are easy to mix up
        // RandomNumberGenerator is a secure random source, so codes are hard to guess/ brute force
        // It keeps trying until it finds a code nobody else has
        private async Task<string> GenerateUniqueInviteCodeAsync()
        {
            const string characters = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

            while (true)
            {
                var letters = new char[8];
                for (int i = 0; i < letters.Length; i++)
                {
                    letters[i] = characters[RandomNumberGenerator.GetInt32(characters.Length)];
                }

                string code = new string(letters);

                bool exists = await _context.Groups.AnyAsync(g => g.InviteCode == code);
                if (!exists)
                {
                    return code;
                }
            }
        }
    }
}