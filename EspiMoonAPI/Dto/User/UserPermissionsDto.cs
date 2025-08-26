using EspiMoon.API.Data;
using EspiMoon.API.Data.Enum;
using MessagePack;

namespace EspiMoon.API.Dto.User;

[MessagePackObject(keyAsPropertyName: true)]
public record UserPermissionsDto(UserData User, UserPermissions Permissions) : UserDto(User);
