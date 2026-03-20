using GroupFinderApi.DTOs.Groups;

namespace GroupFinderApi.Mappings
{
    public static class GroupMappings
    {
        public static GroupDto ToDto(this Models.Group group)
        {
            return new GroupDto(
                group.groupId,
                group.createUserId,
                group.createdBy,
                group.game,
                group.title,
                group.description,
                group.maxMembers,
                group.currentMembers,
                group.region,
                group.platform,
                group.active,
                group.createDate,
                group.updateDate
             );
        }
    }
}
