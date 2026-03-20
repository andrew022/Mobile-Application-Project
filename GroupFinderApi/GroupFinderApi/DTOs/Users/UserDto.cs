namespace GroupFinderApi.DTOs.Users
{
    public record UserDto( //
        int id,
        string userName,
        string email,
        DateTime createDate,
        DateTime updateDate
     );
}
