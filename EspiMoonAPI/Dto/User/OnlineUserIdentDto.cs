using EspiMoon.API.Data;
using MessagePack;

namespace EspiMoon.API.Dto.User;

[MessagePackObject(keyAsPropertyName: true)]
public record OnlineUserIdentDto(UserData User, string Ident) : UserDto(User);