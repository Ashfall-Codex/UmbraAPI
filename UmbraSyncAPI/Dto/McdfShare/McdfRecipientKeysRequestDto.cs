using MessagePack;

namespace UmbraSync.API.Dto.McdfShare;

[MessagePackObject]
public class McdfRecipientKeysRequestDto
{
    [Key(0)] public List<string> Individuals { get; set; } = [];
    [Key(1)] public List<string> Syncshells { get; set; } = [];
}
