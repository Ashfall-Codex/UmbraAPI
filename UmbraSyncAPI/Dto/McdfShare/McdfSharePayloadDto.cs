using MessagePack;

namespace UmbraSync.API.Dto.McdfShare;

[MessagePackObject]
public class McdfSharePayloadDto
{
    [Key(0)] public Guid ShareId { get; set; }
    [Key(1)] public string Description { get; set; } = string.Empty;
    [Key(2)] public byte[] CipherData { get; set; } = [];
    [Key(3)] public byte[] Nonce { get; set; } = [];
    [Key(4)] public byte[] Salt { get; set; } = [];
    [Key(5)] public byte[] Tag { get; set; } = [];
    [Key(6)] public DateTime CreatedUtc { get; set; }
    [Key(7)] public DateTime? ExpiresAtUtc { get; set; }
    // Taille réelle du chiffré. Si > CipherData.Length, le contenu est à récupérer via McdfShareDownloadStream.
    [Key(8)] public long CipherLength { get; set; }
    [Key(9)] public int Format { get; set; }
    [Key(10)] public string OwnerUid { get; set; } = string.Empty;
    [Key(11)] public McdfShareEnvelopeDto? Envelope { get; set; }
    [Key(12)] public bool DownloadBlocked { get; set; }
}