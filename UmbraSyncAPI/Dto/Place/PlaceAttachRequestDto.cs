using MessagePack;

namespace UmbraSync.API.Dto.Place;

[MessagePackObject]
public class PlaceAttachRequestDto
{
    [Key(0)] public Guid PlaceId { get; set; }
    [Key(1)] public List<Guid> HousingShareIds { get; set; } = [];
    [Key(2)] public List<Guid> HousingScenarioIds { get; set; } = [];
    [Key(3)] public List<Guid> StageShareIds { get; set; } = [];
}
