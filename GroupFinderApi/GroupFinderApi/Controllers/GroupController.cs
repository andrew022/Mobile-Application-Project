using GroupFinderApi.DTOs.Auth;
using GroupFinderApi.DTOs.Groups;
using GroupFinderApi.DTOs.Users;
using GroupFinderApi.Mappings;
using GroupFinderApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GroupFinderApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GroupController : ControllerBase
    {
        private readonly AppDbContext _context;
        public GroupController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GroupDto>>> GetGroups()
        // IEnumerble since it can be looped and doesn't lock to 1 collection type
        // ActionResult allows http responses
        {
            var groups = await _context.Groups
                .AsNoTracking() // helps with performance
                .OrderByDescending(g => g.createDate)
                .Select(g => new GroupDto(
                    g.groupId,
                    g.createUserId,
                    g.createdBy,
                    g.game,
                    g.title,
                    g.description,
                    g.maxMembers,
                    g.currentMembers,
                    g.region,
                    g.platform,
                    g.active,
                    g.createDate,
                    g.updateDate))
                .ToListAsync();
            if (groups == null || groups.Count == 0) return NotFound();
            return Ok(groups);
        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult<GroupDto>> GetGroup(int id)
        // ActionResult allows http responses
        {
            var group = await _context.Groups
                .AsNoTracking() // helps with performance
                .FirstOrDefaultAsync(g => g.groupId == id);
            if (group == null) return NotFound();
            return Ok(group.ToDto());
        }

        [HttpGet("{id:int}/members")]
        public async Task<ActionResult<GroupMembersDto>> GetGroupMembers(int id)
        // ActionResult allows http responses
        {
            var members = await _context.GroupMembers
                .AsNoTracking() 
                .Where(g => g.groupId == id)
                .Select(g => new GroupMembersDto(
                    g.groupId,
                    g.userName))
                .ToListAsync();
            if (members == null) return NotFound();
            return Ok(members);
        }

        [HttpPost("create")]
        public async Task<ActionResult<GroupDto>> Create(GroupDto dto)
        // ActionResult allows http responses
        {

            var group = new Group // creates new group object
            {
                createUserId = dto.createUserId,
                createdBy = dto.createdBy,
                game = dto.game,
                title = dto.title,
                description = dto.description,
                maxMembers = dto.maxMembers,
                currentMembers = 1,
                region = dto.region,
                platform = dto.platform,
                active = true,
                createDate = DateTime.UtcNow,
                updateDate = DateTime.UtcNow
            };
            _context.Groups.Add(group);
            await _context.SaveChangesAsync();
            return CreatedAtAction(
                actionName: nameof(GroupController.GetGroup),
                controllerName: "Group",
                routeValues: new { id = group.groupId },
                value: group.ToDto()
             );
        }
        [Authorize]
        [HttpPost("{groupId:int}/join")]
        public async Task<ActionResult<GroupDto>> JoinGroup(int groupId)
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var userNameClaim = User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value;
            if (string.IsNullOrWhiteSpace(userIdClaim) || string.IsNullOrWhiteSpace(userNameClaim)) return Unauthorized();
            var userId = int.Parse(userIdClaim);
            var userName = userNameClaim.ToString();

            var group = await _context.Groups
                .FirstOrDefaultAsync(g => g.groupId == groupId);
            if (group == null) return NotFound("Group not found.");
            if (group.currentMembers >= group.maxMembers)
            {
                return BadRequest("Group is full.");
            }
            var alreadyMember = await _context.GroupMembers
                .AnyAsync(gm => gm.groupId == groupId && gm.userId == userId);
            if (alreadyMember)
            {
                return Conflict("User is already a member of this group.");
            }
            var joinGroup = new JoinGroup
            {
                groupId = groupId,
                userId = userId,
                userName = userName
            };
            _context.GroupMembers.Add(joinGroup);
            group.currentMembers += 1;
            group.updateDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return Ok(group.ToDto());
        }
        [Authorize]
        [HttpPut("{groupId:int}/update")]
        public async Task<ActionResult<GroupDto>> UpdateGroup(int groupId, UpdateGroupDto dto)
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userIdClaim)) return Unauthorized();
            var userId = int.Parse(userIdClaim);

            var group = await _context.Groups.FirstOrDefaultAsync(g => g.groupId == groupId);
            if (group == null) return NotFound();

            if (group.createUserId != userId) return Forbid();

            group.title = dto.title;
            group.description = dto.description;
            group.game = dto.game;
            group.region = dto.region;
            group.platform = dto.platform;
            group.maxMembers = dto.maxMembers;
            group.active = dto.active;
            group.updateDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Ok(group.ToDto());
        }
    }
}
