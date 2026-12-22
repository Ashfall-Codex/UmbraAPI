using MessagePack;

namespace UmbraSync.API.Dto.McdfShare;

[MessagePackObject]
public class McdfRecipientKeyDto
{
    [Key(0)] public string Uid { get; set; } = string.Empty;
    [Key(1)] public byte[] PublicKey { get; set; } = [];
}
