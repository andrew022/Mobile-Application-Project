using GroupFinderApi.DTOs.Users;

namespace GroupFinderApi.Mappings
{
    public static class UserMappings
    {
        public static UserDto ToDto(this Models.User user)
        {
            return new UserDto(
                user.id,
                user.userName,
                user.email,
                user.createDate,
                user.updateDate
             );
        }
    }
}
