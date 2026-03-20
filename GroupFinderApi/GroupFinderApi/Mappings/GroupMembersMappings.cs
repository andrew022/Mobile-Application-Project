using GroupFinderApi.DTOs.Groups;

namespace GroupFinderApi.Mappings
{
    public static class GroupMembersMappings
    {
        public static GroupMembersDto ToDto(this Models.JoinGroup groupM)
        {
            return new GroupMembersDto(
                groupM.groupId,
                groupM.userName
             );
        }
    }
}
