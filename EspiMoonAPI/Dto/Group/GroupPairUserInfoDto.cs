using EspiMoon.API.Data;
using EspiMoon.API.Data.Enum;
using MessagePack;

namespace EspiMoon.API.Dto.Group;

[MessagePackObject(keyAsPropertyName: true)]
public record GroupPairUserInfoDto(GroupData Group, UserData User, GroupPairUserInfo GroupUserInfo) : GroupPairDto(Group, User);