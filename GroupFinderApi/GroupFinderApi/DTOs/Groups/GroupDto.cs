namespace GroupFinderApi.DTOs.Groups
{
    public record GroupDto(
        int groupId,
        int createUserId,
        string createdBy,
        string game,
        string title,
        string description,
        int maxMembers,
        int currentMembers,
        string region,
        string platform,
        bool active,
        DateTime createDate,
        DateTime updateDate
     );
}
