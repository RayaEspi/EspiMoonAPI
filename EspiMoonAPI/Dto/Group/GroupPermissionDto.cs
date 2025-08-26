using EspiMoon.API.Data;
using EspiMoon.API.Data.Enum;
using MessagePack;

namespace EspiMoon.API.Dto.Group;

[MessagePackObject(keyAsPropertyName: true)]
public record GroupPermissionDto(GroupData Group, GroupPermissions Permissions) : GroupDto(Group);