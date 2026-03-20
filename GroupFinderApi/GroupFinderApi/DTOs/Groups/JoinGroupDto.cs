namespace GroupFinderApi.DTOs.Groups
{
    public record JoinGroupDto(
        int userId,
        int groupId,
        string userName
     );
}
