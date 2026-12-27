using MessagePack;

namespace UmbraSync.API.Dto.StageShare;

[MessagePackObject]
public class StageShareEntryDto
{
    [Key(0)] public Guid Id { get; set; }
    [Key(1)] public StageLocationDto Location { get; set; }
    [Key(2)] public string Description { get; set; } = string.Empty;
    [Key(3)] public DateTime CreatedUtc { get; set; }
    [Key(4)] public DateTime? UpdatedUtc { get; set; }
    [Key(5)] public bool IsOwner { get; set; }
    [Key(6)] public string OwnerUid { get; set; } = string.Empty;
    [Key(7)] public string OwnerAlias { get; set; } = string.Empty;
    [Key(8)] public IReadOnlyList<string> AllowedIndividuals { get; set; } = Array.Empty<string>();
    [Key(9)] public IReadOnlyList<string> AllowedSyncshells { get; set; } = Array.Empty<string>();
    [Key(10)] public string StageName { get; set; } = string.Empty;
    [Key(11)] public int StageFormatVersion { get; set; }
    [Key(12)] public Guid? PlaceId { get; set; }
    [Key(13)] public string PlaceName { get; set; } = string.Empty;
    [Key(14)] public bool CanEdit { get; set; }
    [Key(15)] public int? ContentRevision { get; set; }
    [Key(16)] public string LastEditorUid { get; set; } = string.Empty;
}
