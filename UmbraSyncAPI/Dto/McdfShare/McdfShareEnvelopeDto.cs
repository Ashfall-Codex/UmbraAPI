using MessagePack;

namespace UmbraSync.API.Dto.McdfShare;

[MessagePackObject]
public class McdfShareEnvelopeDto
{
    [Key(0)] public string RecipientUid { get; set; } = string.Empty;
    [Key(1)] public byte[] KeyId { get; set; } = [];
    [Key(2)] public byte[] Data { get; set; } = [];
}
