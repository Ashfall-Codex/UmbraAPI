using MessagePack;

namespace UmbraSync.API.Dto.StageShare;

public enum StageSharePublishStatus
{
    Success = 0,
    Forbidden = 1,
    Conflict = 2,
    NotFound = 3,
    Invalid = 4,
}

[MessagePackObject]
public class StageSharePublishResultDto
{
    [Key(0)] public StageSharePublishStatus Status { get; set; }
    [Key(1)] public int ContentRevision { get; set; }
}
