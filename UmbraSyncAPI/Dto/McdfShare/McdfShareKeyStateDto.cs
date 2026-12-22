using MessagePack;

namespace UmbraSync.API.Dto.McdfShare;

[MessagePackObject]
public class McdfShareKeyStateDto
{
    [Key(0)] public List<McdfShareOwnKeyDto> Shares { get; set; } = [];
    [Key(1)] public List<McdfSharePendingAccessDto> Pending { get; set; } = [];
}

[MessagePackObject]
public class McdfShareOwnKeyDto
{
    [Key(0)] public Guid ShareId { get; set; }
    [Key(1)] public int Format { get; set; }
    [Key(2)] public byte[] Salt { get; set; } = [];
    [Key(3)] public McdfShareEnvelopeDto? Envelope { get; set; }
}

[MessagePackObject]
public class McdfSharePendingAccessDto
{
    [Key(0)] public string Uid { get; set; } = string.Empty;
    [Key(1)] public string Alias { get; set; } = string.Empty;
    [Key(2)] public byte[] PublicKey { get; set; } = [];
    [Key(3)] public List<Guid> ShareIds { get; set; } = [];
    [Key(4)] public List<string> Syncshells { get; set; } = [];
}
