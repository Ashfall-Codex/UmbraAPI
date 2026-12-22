using MessagePack;

namespace UmbraSync.API.Dto.McdfShare;

[MessagePackObject]
public class McdfShareEnvelopesRequestDto
{
    [Key(0)] public Guid ShareId { get; set; }
    [Key(1)] public List<McdfShareEnvelopeDto> Envelopes { get; set; } = [];
}
