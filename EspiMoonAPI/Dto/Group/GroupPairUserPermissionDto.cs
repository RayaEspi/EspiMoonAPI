using EspiMoon.API.Data;
using EspiMoon.API.Data.Enum;
using MessagePack;

namespace EspiMoon.API.Dto.Group;

[MessagePackObject(keyAsPropertyName: true)]
public record GroupPairUserPermissionDto(GroupData Group, UserData User, GroupUserPreferredPermissions GroupPairPermissions) : GroupPairDto(Group, User);