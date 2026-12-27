using MessagePack;
using UmbraSync.API.Dto.CharaData;
using UmbraSync.API.Dto.StageShare;

namespace UmbraSync.API.Dto.Place;

[MessagePackObject]
public class PlaceEntryDto
{
    [Key(0)] public Guid Id { get; set; }
    [Key(1)] public PlaceKind Kind { get; set; }
    [Key(2)] public string Name { get; set; } = string.Empty;
    [Key(3)] public LocationInfo Location { get; set; }
    [Key(4)] public StageLocationDto? StageLocation { get; set; }
    [Key(5)] public bool IsActive { get; set; }
    [Key(6)] public bool FurnitureEnabled { get; set; } = true;
    [Key(7)] public bool NpcEnabled { get; set; } = true;
    [Key(8)] public bool DecorEnabled { get; set; } = true;
    [Key(9)] public PlaceAudience Audience { get; set; } = PlaceAudience.PairsAndSyncshells;
    [Key(10)] public List<string> AllowedIndividuals { get; set; } = [];
    [Key(11)] public List<string> AllowedSyncshells { get; set; } = [];
    [Key(12)] public DateTime CreatedUtc { get; set; }
    [Key(13)] public DateTime? UpdatedUtc { get; set; }
    [Key(14)] public List<string>? AllowedEditors { get; set; }
    [Key(15)] public bool EditorsCanEditNpcs { get; set; }
    [Key(16)] public bool EditorsCanEditDecors { get; set; }
}
