using MessagePack;
using UmbraSync.API.Dto.CharaData;

namespace UmbraSync.API.Dto.HousingScenario;

[MessagePackObject]
public class HousingScenarioUploadRequestDto
{
    [Key(0)] public Guid ShareId { get; set; }
    [Key(1)] public LocationInfo Location { get; set; }
    [Key(2)] public string Description { get; set; } = string.Empty;
    [Key(3)] public byte[] CipherData { get; set; } = Array.Empty<byte>();
    [Key(4)] public byte[] Nonce { get; set; } = Array.Empty<byte>();
    [Key(5)] public byte[] Salt { get; set; } = Array.Empty<byte>();
    [Key(6)] public byte[] Tag { get; set; } = Array.Empty<byte>();
    [Key(7)] public List<string> AllowedIndividuals { get; set; } = [];
    [Key(8)] public List<string> AllowedSyncshells { get; set; } = [];
    [Key(9)] public List<string> AllowedEditors { get; set; } = [];
    [Key(10)] public int? BaseContentRevision { get; set; }
    [Key(11)] public Guid? PlaceId { get; set; }
    [Key(12)] public bool IsDelegated { get; set; }
}