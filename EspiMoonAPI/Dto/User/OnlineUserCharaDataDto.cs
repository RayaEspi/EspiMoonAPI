using EspiMoon.API.Data;
using MessagePack;

namespace EspiMoon.API.Dto.User;

[MessagePackObject(keyAsPropertyName: true)]
public record OnlineUserCharaDataDto(UserData User, CharacterData CharaData) : UserDto(User);